using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.model;
using TKDataManager.sql;

namespace TKDataManager.util
{
     public class UploadSerialPortUtil
    {
        private SerialPort serialPort;
        private static int baudRate = 115200;
        private Encoding WRITEEN_CODING = Encoding.UTF8;
        private Encoding READN_CODING = Encoding.GetEncoding("gbk");
        private static UploadSerialPortUtil instance;
        //private Encoding READN_CODING = Encoding.UTF8;
        //private Encoding READN_CODING = Encoding.GetEncoding("gb2312");
     
        private UploadSerialPortUtil(string portName) : this(portName, baudRate, 8) { }
        public bool isOpen { get; set; }
        private UploadSerialPortUtil(string portName, int baudRate, int databit)
        {
            UploadSerialPortUtil.baudRate = baudRate;
            try
            {
                serialPort = new SerialPort(portName, baudRate, Parity.None, databit, StopBits.One);
                serialPort.Open();
            }
            catch (Exception e)
            {
                Log.info("上传串口打开失败");
                isOpen = false;
                return;
            }
            isOpen = true;
            Log.info("上传串口打开成功");
            instance = this;
        }
        public static void init(string portName) {
            instance = new UploadSerialPortUtil(portName);
        }
        public static UploadSerialPortUtil getInstance() {
            if (instance == null) {
                init(SystemGlobal.uploadConfig.serial_port_name);
            }
            return instance;
        }

        public int write(string str) {
            Log.info($"isOpen = ${isOpen} write str=${str}");
            if (!isOpen) {
                Log.info($"isOpen = ${isOpen} write str=${str}");
                return -1;
            }

            serialPort.Write(str);
            return 1;
        }
        /// <summary>
        /// 上传到串口
        /// 如果没有图谱信息，就去查找出来
        /// </summary>
        /// <param name="um"></param>
        public int uploadTestResult(UploadModel um)
        {
        
            //如果没有point
            if (string.IsNullOrEmpty(um.points)) {
                if (um.point != null)
                {
                    um.points = um.point.point;
                }
                else if (um.pointsId > 0) {
                    um = SqlHelper.getInstance().queryUploadModelPoint(um);
                }
            }
            string str = JsonConvert.SerializeObject(um);
            return write(str);
        }
    }
}
