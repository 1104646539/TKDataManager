using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
using System.Threading;
using System.Net.Sockets;
using TKDataManager.model;
using Newtonsoft.Json;

namespace TKDataManager.util
{
    class SerialPortUtil
    {
        private SerialPort serialPort;
        private static int baudRate = 115200;
        private Encoding WRITEEN_CODING = Encoding.UTF8;
        private Encoding READN_CODING = Encoding.GetEncoding("gbk");
        private static SerialPortUtil instance;
        //private Encoding READN_CODING = Encoding.UTF8;
        //private Encoding READN_CODING = Encoding.GetEncoding("gb2312");
        public OnSerialPortListener onSerialPortListener;
        private SerialPortUtil(string portName, OnSerialPortListener onSerialPortListener) : this(portName, baudRate, 8, onSerialPortListener) { }
        public bool isOpen { get; set; }
        private SerialPortUtil(string portName, int baudRate, int databit, OnSerialPortListener onSerialPortListener) {
            SerialPortUtil.baudRate = baudRate;
            this.onSerialPortListener = onSerialPortListener;
            new Thread(new ThreadStart(delegate () {
                try
                {
                    serialPort = new SerialPort(portName, baudRate, Parity.None, databit, StopBits.One);
                    serialPort.DtrEnable = false;
                    serialPort.RtsEnable = false;
                    serialPort.Open();
                }
                catch (Exception e)
                {
                    Log.info($"打开失败{e.ToString()}");
                    isOpen = false;
                    onSerialPortListener?.onSerialPortStateChange(false);
                    //onSerialPortListener?.onSerialPortStateChange(false);
                    return;
                }
                isOpen = true;
                openThreadReadData();
                onSerialPortListener?.onSerialPortStateChange(true);
                //onSerialPortListener?.onSerialPortStateChange(true);
                Log.info("打开成功");
            })).Start();
        }
        public static void init(string portName, OnSerialPortListener onSerialPortListener) {
            instance = new SerialPortUtil(portName, onSerialPortListener);
        }
        public static SerialPortUtil getInstance() { return instance; }

        public static string[] getSerialPorts() {
            return SerialPort.GetPortNames();
        }
        private void openThreadReadData()
        {
            Thread thread = new Thread(new ThreadStart(getData));
            thread.Start();
        }
        byte[] byte2 = new byte[1024];
        byte[] sk = null;

        List<byte> f = new List<byte>();
        StringBuilder sb = new StringBuilder();

        public void getData() {
            Log.info("串口已开启监听");
            while (isOpen) {
                string str;
                int size = -1;
                try 
                {
                    size = serialPort.Read(byte2, 0, byte2.Length);
                    //Log.info("size=" + size);
                }
                catch (Exception e) {
                    isOpen = false;
                    Log.info("Exception=" + e.ToString());
                    onSerialPortListener?.onSerialPortStateChange(false);
                    return;
                }
                if (size > 0)
                {
                    sk = new byte[size];
                    Array.Copy(byte2, sk, sk.Length);

                    f.AddRange(sk);

                    if (f.Contains(0x0a)) {
                        int index = f.IndexOf(0x0a);
                        List<byte> bdata = f.GetRange(0, index);
                        f.RemoveRange(0, index + 1);
                        //如果第一个是乱码，就删掉，在全半自动上，第一次插入串口线时
                        //(每次拔掉插入的第一次，而且是关机后的插入，热插拔不会)，会出现首字节不同乱码
                        if (bdata.Count>1&&bdata[0] != 0x7B && bdata[1] == 0x7B) {
                            bdata.Remove(0);
                        }
                        str = READN_CODING.GetString(bdata.ToArray());
                        Log.info("str=" + str + " lenth=" + bdata.Count);
                        int firstStart = bdata.FindIndex(0, (f) => f == 0x7B);
                        if (firstStart != 0)
                        {//如果有乱码导致第一个不是{就跳过乱码
                            bdata = bdata.GetRange(firstStart, bdata.Count - firstStart);
                            str = READN_CODING.GetString(bdata.ToArray());
                            Log.info("str2=" + str + " lenth2=" + bdata.Count);
                        }

                        if (Machine.isManual()) {
                            parseJson(str);
                        } else {
                            if (onSerialPortNewData != null)
                            {
                                onSerialPortNewData.onNewDataForSerialPort(str);
                            }
                        }
                    }
                }
            }
            Log.info("串口已关闭，放弃监听");
        }


        /// <summary>
        /// 解析json信息
        /// </summary>
        private void parseJson(string str)
        {
            Log.debug($"parseJson={str}");
            try
            {
                BaseModel<Object> bm = JsonConvert.DeserializeObject<BaseModel<Object>>(str);
                if (bm != null) {
                    onNewDataForSerialPort(bm, bm.code, str);
                    //switch (bm.code)
                    //{
                    //    case SerialGloba.SetGetTEMP:
                    //        //BaseModel<SetGetTEMPModel> setGetTEMPModel = JsonConvert.DeserializeObject<BaseModel<SetGetTEMPModel>>(str);
                    //        onNewDataForSerialPort(setGetTEMPModel, setGetTEMPModel.code,str);
                    //        break; 
                    //    case SerialGloba.GetID:
                    //        BaseModel<GetIDModel> getID = JsonConvert.DeserializeObject<BaseModel<GetIDModel>>(str);
                    //        onNewDataForSerialPort(getID, getID.code, str);
                    //        break;
                    //    case SerialGloba.EmptyRecord:
                    //        BaseModel<EmptyRecordModel> emptyRecordModel = JsonConvert.DeserializeObject<BaseModel<EmptyRecordModel>>(str);
                    //        onNewDataForSerialPort(emptyRecordModel, emptyRecordModel.code, str);
                    //        break;
                    //    case SerialGloba.GetRecord:
                    //        BaseModel<GetRecordModel> getRecordModel = JsonConvert.DeserializeObject<BaseModel<GetRecordModel>>(str);
                    //        onNewDataForSerialPort(getRecordModel, getRecordModel.code, str);
                    //        break;
                    //    case SerialGloba.SetTime:
                    //        BaseModel<SetTimeModel> setTimeModel = JsonConvert.DeserializeObject<BaseModel<SetTimeModel>>(str);
                    //        onNewDataForSerialPort(setTimeModel, setTimeModel.code, str);
                    //        break;
                    //    case SerialGloba.SetTimeLength:
                    //        BaseModel<SetTimeLengthModel> setTimeLength = JsonConvert.DeserializeObject<BaseModel<SetTimeLengthModel>>(str);
                    //        onNewDataForSerialPort(setTimeLength, setTimeLength.code, str);
                    //        break;
                    //        break;
                    //    default:
                    //        break;
                    //}

                }
            }
            catch (Exception e) {
                Log.info($"parseJson str={str} Exception={e.Message}");
            }
        }

        private void onNewDataForSerialPort(BaseModel<Object> model, string code, string str)
        {
            if (onSerialPortNewDatas != null) {
                for (int i = 0; i < onSerialPortNewDatas.Count; i++)
                {
                    onSerialPortNewDatas[i].onNewDataForSerialPort2(model, code, str);
                }
            }
        }

        public void close() {
            if (serialPort != null && isOpen) {
                isOpen = false;
                if (serialPort.IsOpen) { 
                    serialPort.Close();
                    onSerialPortListener?.onSerialPortStateChange(false);
                }
            }
        }
        public void write(byte[] b) {
            serialPort.Write(b, 0, b.Length);
        }
        public void write(string text) {
            Log.info("text=" + text);
            byte[] asciiBytes = Encoding.Convert(Encoding.Unicode, Encoding.UTF8, Encoding.Unicode.GetBytes(text));
            //byte[] btext = WRITEEN_CODING.GetBytes(text);
            serialPort.Write(asciiBytes, 0, asciiBytes.Length);
            //Log.info("text2=" + WRITEEN_CODING.GetString(asciiBytes));

        }
        public OnSerialPortNewData onSerialPortNewData { get; set; }

        public List<OnSerialPortNewData2> onSerialPortNewDatas = new List<OnSerialPortNewData2>() { };

        public void addOnSerialPortNewData2(OnSerialPortNewData2 onSerialPortNewData2) {
            if (instance!=null&& onSerialPortNewData2 != null) {
                onSerialPortNewDatas.Add(onSerialPortNewData2);
            }
        }
        public void removeOnSerialPortNewData2(OnSerialPortNewData2 onSerialPortNewData2)
        {
            if (instance != null && onSerialPortNewData2 != null)
            {
                onSerialPortNewDatas.Remove(onSerialPortNewData2);

            }
        }

        public interface OnSerialPortNewData {
            void onNewDataForSerialPort(string data);
        }
        public interface OnSerialPortNewData2
        {
            void onNewDataForSerialPort2<T>(BaseModel<T> model, string code, string data);
        }
        public interface OnSerialPortListener { 
            void onSerialPortStateChange(bool isOpen);
        }

        /**
         * 发送数据到下位机
         * 
         **/
         /// <summary>
        /// 获取记录
        /// </summary>
        /// <param name="number">要同步最近的几条数据</param> 
        /// <returns></returns>
        //public static bool GetRecord(int startId,int endId){
        //  return  writeStr($"{SerialGlobal.GetRecord}{SerialGlobal.Space}{startId}{SerialGlobal.Space}{endId}{SerialGlobal.Enter}");
        //}
        public static bool GetRecord(string number)
        {
            return writeStr($"{SerialGlobal.GetRecord}{SerialGlobal.Space}{number}{SerialGlobal.Enter}");
        }
        /// <summary>
        /// 设置孵育时长
        /// </summary>
        /// <param name="second">单位秒</param>
        /// <returns></returns>
        public static bool SetTimeLength(int second)
        {

            return writeStr($"{SerialGlobal.SetTimeLength}{SerialGlobal.Space}{second}{SerialGlobal.Enter}");
        }
        /// <summary>
        /// 设置仪器时间
        /// </summary>
        /// <param name="date">时间 0000:00:00</param>
        /// <returns></returns>
        public static bool SetTime(string date)
        {

            return writeStr($"{SerialGlobal.SetTime}{SerialGlobal.Space}{date}{SerialGlobal.Enter}");
        }
        /// <summary>
        /// 设置孵育温度
        /// </summary>
        /// <param name="second">单位秒</param>
        /// <returns></returns>
        public static bool SetGetTEMP(double temp)
        {
            return writeStr($"{SerialGlobal.SetGetTEMP}{SerialGlobal.Space}{temp}{SerialGlobal.Enter}");
        }
        /// <summary>
        /// 获取仪器id
        /// </summary>
        /// <returns></returns>
        public static bool GetID()
        {
            return writeStr($"{SerialGlobal.GetID}{SerialGlobal.Enter}");
        }
        /// <summary>
        /// 获取版本号
        /// </summary>
        /// <returns></returns>
        public static bool GetVersion()
        {
            return writeStr($"{SerialGlobal.GetVersion}{SerialGlobal.Enter}");
        }
        /// <summary>
        /// 获取版本号
        /// </summary>
        /// <returns></returns>
        public static bool GetNO()
        {
            return writeStr($"{SerialGlobal.GetNO}{SerialGlobal.Enter}");
        }
        /// <summary>
        /// 清空记录
        /// </summary>
        /// <returns></returns>
        public static bool EmptyRecord()
        {
            return writeStr($"{SerialGlobal.EmptyRecord}{SerialGlobal.Enter}");
        }
        /// <summary>
        /// 跳过
        /// </summary>
        /// <returns></returns>
        public static bool SkipNum(int num)
        {
            return writeStr($"{SerialGlobal.SkipNum}{SerialGlobal.Space}{num}{SerialGlobal.Enter}");
        }
        /// <summary>
        /// 发送
        /// </summary>
        /// <returns></returns>
        private  static bool writeStr(string str)
        {
            if (instance == null || !instance.isOpen) {
                return false;
            }
            Log.debug($"writeStr={str}");
            instance.write(str);
            return true;
        }
    }
}
