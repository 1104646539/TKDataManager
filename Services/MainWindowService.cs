using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.model;
using TKDataManager.sql;
using TKDataManager.util;

namespace TKDataManager.Services
{
    interface IMainWindowService
    {
        int addRecord(UploadModel model);
        int newRecord(UploadModel model);

        void update(ref List<UploadModel> ums, string patientName, string patientAge, string patientGender, string barCode, string patientLisBarCode, string doctor);

        string[] getSerialPorts();

        string getNetworkIp();

        string getNetworkPort();

        string getCurSerialPort();
        void setCurSerialPort(string name);
        int getConnectMode();
        void setConnectMode(int mode);
        int getMachineType();
        UploadModel queryUploadModelPoint(UploadModel um);

        bool saveNetworkConfig(string ip,string port);

        Task<PatientInfo> GetPatientInfoByQRCode(string qrcode);
        //PatientInfo GetPatientInfoByNumber(string number);

        //void addOrUpdate(UploadModel um);

        UploadModel GetUploadModelByQRCode(string qrcode,bool barcode_match, string detectionTime);
        UploadModel GetUploadModelByNumber(string number, string detectionTime);

        bool UpdateUploadModel(UploadModel um);

        string getDetectionNumInc(string detectionNum="");
        string getDetectionNum();
        List<UploadModel> GetTodayData();
        void setDetectionNum(string detectionNum);

        List<UploadModel> GetUploadModelNotTest();

        bool getAutoConnect();

    }
    public class MainWindowService : IMainWindowService
    {
        /// <summary>
        /// 接收到新数据后的添加
        /// </summary>
        /// <param name="um"></param>
        /// <returns></returns>
        public int addRecord(UploadModel um)
        {
            int row= 0;
            return row;
        }
        /// <summary>
        /// 点击新建数据
        /// </summary>
        /// <param name="um"></param>
        /// <returns></returns>
        public int newRecord(UploadModel um)
        {
            int row = 0;
            return row;
        }
        /// <summary>
        /// 添加数据到数据库
        /// </summary>
        /// <param name="um"></param>
        /// <returns></returns>
        public async Task addNewRecordToSql(UploadModel um) {
           
            int projectId = 0;
            int patientId = 0;
            int pointId = 0;
            
            if (um.project != null)
            {
                projectId =  await SqlHelper.getInstance().AddAsync(um.project);
            }
            if (um.patient != null)
            {
                patientId = await SqlHelper.getInstance().AddAsync(um.patient);
            }
            if (um.points != null && um.points.Length > 0)
            {
                UploadModel.Point up = new UploadModel.Point(um.points);
                pointId = await SqlHelper.getInstance().AddAsync(up);
                Log.info("id=" + pointId);
            }
            if (um.project != null && projectId <= 0)
            {
                Log.info("插入错误 project");
            }
            if (um.patient != null && patientId <= 0)
            {
                Log.info("插入错误 patient");
            }
            if (um.points != null && um.points.Length > 0 && pointId <= 0)
            {
                Log.info("插入错误 points");
                
            }
            um.patientId = patientId;
            um.projectId = projectId;
            um.pointsId = pointId;
            if (um.patient != null)
            {
                um.patient.id = patientId;
            }
            if (um.project != null)
            {
                um.project.id = projectId;
            }
            um.id = 0;
            um.points = "";
            int umId = await SqlHelper.getInstance().AddAsync(um);
            um.id = umId;
            if (umId <= 0)
            {
                Log.info($"插入错误 um={um}");
                
            }
            Log.info($"插入成功 um={um}");
           
        }
        /// <summary>
        /// 添加数据到数据库
        /// </summary>
        /// <param name="um"></param>
        /// <returns></returns>
        //public int addNewRecordToSql(UploadModel um)
        //{

        //    int projectId = 0;
        //    int patientId = 0;
        //    int pointId = 0;

        //    if (um.project != null)
        //    {
        //        projectId = SqlHelper.getInstance().Add(um.project);
        //    }
        //    if (um.patient != null)
        //    {
        //        patientId = SqlHelper.getInstance().Add(um.patient);
        //    }
        //    if (um.points != null && um.points.Length > 0)
        //    {
        //        UploadModel.Point up = new UploadModel.Point(um.points);
        //        pointId = SqlHelper.getInstance().Add(up);
        //        Log.info("id=" + pointId);
        //    }
        //    if (um.project != null && projectId <= 0)
        //    {
        //        Log.info("插入错误 project");
        //        return -1;
        //    }
        //    if (um.patient != null && patientId <= 0)
        //    {
        //        Log.info("插入错误 patient");
        //        return -1;
        //    }
        //    if (um.points != null && um.points.Length > 0 && pointId <= 0)
        //    {
        //        Log.info("插入错误 points");
        //        return -1;
        //    }
        //    um.patientId = patientId;
        //    um.projectId = projectId;
        //    um.pointsId = pointId;
        //    if (um.patient != null)
        //    {
        //        um.patient.id = patientId;
        //    }
        //    if (um.project != null)
        //    {
        //        um.project.id = projectId;
        //    }
        //    um.id = 0;
        //    um.points = "";
        //    int umId = SqlHelper.getInstance().Add(um);
        //    um.id = umId;
        //    if (umId <= 0)
        //    {
        //        Log.info($"插入错误 um={um}");
        //        return -1;
        //    }
        //    Log.info($"插入成功 um={um}");
        //    return umId;
        //}

        /// <summary>
        /// 保存编号
        /// </summary>
        /// <param name="detectionNum"></param>
        public void setDetectionNum(string detectionNum)
        {
            SystemGlobal.commonConfig.detection_num = detectionNum;
            ToolUtils.saveCommonConfig();
        }

        //更新数据
        public void update(ref List<UploadModel> ums, string patientName,  string patientAge, string patientGender, string barCode, string patientLisBarCode,string doctor)
        {
            if (ums == null ) { 
                return;
            }
            foreach (UploadModel uploadModel in ums)
            {
                if (uploadModel != null)
                {
                    UploadModel.PatientModel patient = uploadModel.patient;
                    if (patient == null)
                    {
                        patient = new UploadModel.PatientModel();
                    }
                    patient.patientName = patientName;
                    patient.patientAge = patientAge;
                    patient.patientSex = patientGender;
                    patient.patientNum = barCode;
                    if (uploadModel.patient == null)
                    {
                        SqlHelper.getInstance().Add(patient);
                        uploadModel.patientId = patient.id;
                    }
                    else
                    {
                        SqlHelper.getInstance().Update(patient);
                    }
                    patient.id = uploadModel.patientId;
                    uploadModel.patient = patient;
                    uploadModel.lisBarcode = patientLisBarCode;
                    uploadModel.doctor = doctor;
                }
                SqlHelper.getInstance().Update(uploadModel);
                Log.info("saveInfo 保存成功");
            }

        }
        /// <summary>
        /// 获取仪器类型
        /// </summary>
        /// <returns></returns>
        public int getMachineType()
        {
            return SystemGlobal.commonConfig.machine_type;
        }
        /// <summary>
        /// 获取ip
        /// </summary>
        /// <returns></returns>
        public string getNetworkIp()
        {
            return SystemGlobal.commonConfig.ip;
        }
        /// <summary>
        /// 获取port
        /// </summary>
        /// <returns></returns>
        public string getNetworkPort()
        {
            return SystemGlobal.commonConfig.port;
        }
        /// <summary>
        /// 获取所有串口名
        /// </summary>
        /// <returns></returns>
        public string[] getSerialPorts()
        {
            return SerialPortUtil.getSerialPorts();
        }

     /// <summary>
     /// 获取单个完整的结果
     /// </summary>
     /// <param name="um"></param>
     /// <returns></returns>
        public UploadModel queryUploadModelPoint(UploadModel um)
        {
            return SqlHelper.getInstance().queryUploadModelPoint(um);
        }

        public bool saveNetworkConfig(string ip, string port)
        {

            SystemGlobal.commonConfig.ip = ip;
            SystemGlobal.commonConfig.port = port;
            ToolUtils.saveCommonConfig();
            return true;
        }
        /// <summary>
        /// 根据条码获取患者信息
        /// </summary>
        /// <param name="qrcode"></param>
        /// <returns></returns>
        public Task<PatientInfo> GetPatientInfoByQRCode(string qrcode)
        {
            Task<PatientInfo> pi = PatientSqlHelper.getInstance().getPatientInfoByQRCode(qrcode);
            return pi;
        }
        /// <summary>
        /// 根据条码获取患者信息
        /// </summary>
        /// <param name="qrcode"></param>
        /// <returns></returns>
        public Task<PatientInfo>  getpatientinfobynumber(string number)
        {
            Task<PatientInfo > pi = PatientSqlHelper.getInstance().getPatientInfoByNum(number);
            return pi;
        }

        /// <summary>
        /// 根据条码获取
        /// barcode_match 为true时
        /// 根据 UploadModel 的 patientNum 字段 去匹配数据库的 lis_barcode 字段
        /// barcode_match 为false时
        /// 根据 UploadModel 的 patientNum 字段 去匹配数据库的 patient_num 字段
        /// </summary>
        /// <param name="qrcode"></param>
        /// <param name="barcode_match"></param>
        /// <returns></returns>
        public UploadModel GetUploadModelByQRCode(string qrcode, bool barcodeMatch,string detectionTime)
        {
            if (string.IsNullOrEmpty(qrcode))
            {
                return null;
            }
            UploadModel result;
            long min = getMinTime();
            long max = ToolUtils.DateTimeToTimestamp(DateTime.Now.Date.AddDays(1));
            if (barcodeMatch) {
                if (detectionTime == null)
                {
                    result = SqlHelper.getInstance().GetUploadModel((it) =>
                        it.patient.patientNum == qrcode && long.Parse(it.createTime) >= min && long.Parse(it.createTime) < max
                    );
                }
                else {
                    result = SqlHelper.getInstance().GetUploadModel((it) =>
                      it.patient.patientNum == qrcode && detectionTime.Equals(it.detectionTime) && long.Parse(it.createTime) >= min && long.Parse(it.createTime) < max
                  );
                }
            }
            else
            {
                if (detectionTime == null)
                {
                    result = SqlHelper.getInstance().GetUploadModel((it) => it.lisBarcode == qrcode && long.Parse(it.createTime) >= min && long.Parse(it.createTime) < max);

                }
                else {
                    result = SqlHelper.getInstance().GetUploadModel((it) => it.lisBarcode == qrcode && detectionTime.Equals(it.detectionTime) && long.Parse(it.createTime) >= min && long.Parse(it.createTime) < max);
                }
            }
        

            
            Log.info("GetUploadModelByQRCode" + " qrcode=" + qrcode + " barcodeMatch=" + barcodeMatch + " result=" + result);
            return result;
        }
        /// <summary>
        /// 根据编号获取
        /// 根据 UploadModel 的 detectionNum 字段 去匹配数据库的 result_detection_num 字段
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public UploadModel GetUploadModelByNumber(string number, string detectionTime)
        {
            if (string.IsNullOrEmpty(number)) {
                return null;
            }
            long min = getMinTime();
            long max = ToolUtils.DateTimeToTimestamp(DateTime.Now.Date.AddDays(1));
            UploadModel result = null;
            if (detectionTime == null) {
                result = SqlHelper.getInstance().GetUploadModel((it) => it.detectionNum.Equals(number) && long.Parse(it.createTime) >= min && long.Parse(it.createTime) < max);
            }
            else {
                result = SqlHelper.getInstance().GetUploadModel((it) => it.detectionNum.Equals(number) && detectionTime.Equals(it.detectionTime) && long.Parse(it.createTime) >= min && long.Parse(it.createTime) < max);
            }
                      
            Log.info("GetUploadModelByNumber" + " number=" + number  + " result=" + result);
            return result;
        }
        /// <summary>
        /// 更新UploadModel 
        /// </summary>
        /// <param name="um"></param>
        /// <param name="barcodeMatch"></param>
        /// <returns></returns>
        public bool UpdateUploadModel(UploadModel um)
        {
            if (um == null) {
                return false;
            }
           int row = SqlHelper.getInstance().UpdateUploadModelExceptPatientInfo(um);
          
            //if (barcodeMatch)
            //{
            //    row= SqlHelper.getInstance().UpdateUploadModelExceptPatientInfo(um, (it)=> it.patient.patientNum == um.patient.patientNum);
            //}
            //else {
            //    row = SqlHelper.getInstance().UpdateUploadModelExceptPatientInfo(um, (it) => it.lisBarcode == um.patient.patientNum);
            //}
            
            Log.info("UpdateUploadModel" + " row=" + row );
            if (row > 0) { 
                return true;
            }

            return false;
        }
        /// <summary>
        /// 获取编号
        /// </summary>
        /// <returns></returns>
        public string getDetectionNumInc(string detectionNum = "")
        {
            string oldDetectionNumStr = getDetectionNum();
            if (!string.IsNullOrEmpty(detectionNum))//如果传入detectionNum，则代表是自己输入的，那就用自己输入的
            {
                oldDetectionNumStr = detectionNum;
            }
            string newDetection = oldDetectionNumStr;
            long oldDetectionNumInt = 0;
            long.TryParse(oldDetectionNumStr,out oldDetectionNumInt);
            SystemGlobal.commonConfig.detection_num = (++oldDetectionNumInt).ToString().PadLeft(oldDetectionNumStr.Length, '0');
            ToolUtils.saveCommonConfig();
            Log.info($"getDetectionNumInc newDetection={newDetection} detection_num={SystemGlobal.commonConfig.detection_num}");
            return newDetection;
        }
        /// <summary>
        /// 获取当天数据
        /// </summary>
        /// <returns></returns>
        public List<UploadModel> GetTodayData()
        {
            //return SqlHelper.getInstance().queryAllUploadModel(Expressionable.Create<UploadModel>().ToExpression());

            long min = getMinTime();
            long max = ToolUtils.DateTimeToTimestamp(DateTime.Now.Date.AddDays(1));
            return SqlHelper.getInstance().queryModelByWhere((it) => long.Parse(it.createTime) >= min && long.Parse(it.createTime) < max);
        }
        /// <summary>
        /// 获取需要显示的数据最小时间
        /// 1、显示当天的数据
        /// 2、显示最近三天的数据
        /// </summary>
        /// <returns></returns>
        private long getMinTime()
        {
            long min;
            if (SystemGlobal.commonConfig.show_today)
            {
                min = ToolUtils.DateTimeToTimestamp(DateTime.Now.Date);
            }
            else { 
                min = ToolUtils.DateTimeToTimestamp(DateTime.Now.Date.AddDays(-2));
            }
            return min;
        }

        public string getDetectionNum()
        {
            return SystemGlobal.commonConfig.detection_num;
        }
        public int manualNum() {
            return SystemGlobal.commonConfig.manualNum;
        }
        public long getLastUpdateTime() {
            return SystemGlobal.commonConfig.lastUpdateTime;
        }

        public int manualNumInc()
        {
            var temp = SystemGlobal.commonConfig.manualNum;
            SystemGlobal.commonConfig.manualNum = temp + 1;
            ToolUtils.saveCommonConfig();
            return temp;
        }
        public bool getManualNumAutoReset()
        {
            return SystemGlobal.commonConfig.manualNumAutoReset;
        }
        public string getCurSerialPort()
        {
            return SystemGlobal.commonConfig.cur_serial_port;
        }

        public void setCurSerialPort(string name)
        {
            SystemGlobal.commonConfig.cur_serial_port = name;
            ToolUtils.saveCommonConfig();
        }

        public int getConnectMode()
        {
            return SystemGlobal.commonConfig.connect_mode;
        }

        public void setConnectMode(int mode)
        {
            SystemGlobal.commonConfig.connect_mode = mode;
            ToolUtils.saveCommonConfig();
        }

     
        /// <summary>
        /// 获取未检测的记录
        /// </summary>
        /// <returns></returns>
        public List<UploadModel> GetUploadModelNotTest()
        {
          return  GetTodayData().SkipWhile(it => !string.IsNullOrEmpty(it.detectionResult)).ToList();
        }
        /// <summary>
        /// 打开软件是否自动连接
        /// </summary>
        /// <returns></returns>
        public bool getAutoConnect()
        {
            return SystemGlobal.commonConfig.auto_connect;
        }
    }
    
}
