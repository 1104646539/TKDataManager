using Newtonsoft.Json;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.config;
using TKDataManager.model;
using TKDataManager.util;
using static TKDataManager.config.UploadConfig;
using TKDataManager.util;
namespace TKDataManager.sql
{
    /// <summary>
    /// 上传方式-数据库
    /// 患者信息匹配数据帮助类
    /// 实现去医院提供的数据库中查找个人信息的功能
    /// 实现插入信息到数据库
    /// </summary>
    internal class UploadSqlHelper
    {
        static UploadSqlHelper instance;
        //一页的最大行数
        public static int pageRows = 20;
        //配置信息
        static UploadConfig config;
        public static string configFilePath = ToolUtils.GetCurrentProjectPath + "/UploadConfig.json";
        static DB db = null;
        static string primaryKey ="";
        private UploadSqlHelper()
        {
            init();
        }
        public static UploadConfig getConfig()
        {
            if (config == null)
            {
                //获取本地配置文件的内容
                getLocalConfig();
            }
            return config;
        }
        public static UploadSqlHelper getInstance()
        {
            if (instance == null)
            {
                instance = new UploadSqlHelper();
            }
            return instance;
        }
        private void init() {
            init((DbType)getConfig().db_type, getConfig().connect_params);
        }

        public static void init(DbType _dbType, string _connectionString)
        {
            db = new DB(_dbType, _connectionString);
            getPatientConfig();
        }
        /// <summary>
        /// 初始化患者信息匹配配置
        /// </summary>
        private static void getPatientConfig()
        {
            ////获取本地配置文件的内容
            getLocalConfig();
            //primaryKey =;
        
            getConfig().choosable_fields.ForEach(field => {
                if (field.is_check)
                {
                    switch ((FieldType)field.field_type)
                    {
                        case FieldType.Barcode:
                            primaryKey = field.field_name;
                            break;
                    }
                }
            });
        }

        private static void getLocalConfig()
        {
            //config = ToolUtils.getJsonFile<UploadConfig>(SystemGlobal.Config_Upload);
            config = SystemGlobal.uploadConfig;
        }

        /// <summary>
        /// 保存配置信息，重新初始化
        /// </summary>
        /// <param name="pic"></param>
        public static void saveConfig(UploadConfig pic)
        {
            ToolUtils.saveJsonFile(pic, SystemGlobal.Config_Upload);
            init((DbType)pic.db_type, pic.connect_params);
        }

        /// <summary>
        /// 未连接数据库
        /// </summary>
        /// <returns></returns>
        public static bool isConnected()
        {
            return instance != null && config != null && db != null && db.Db != null;
        }

        /// <summary>
        /// 插入一条检测结果
        /// </summary>
        /// <returns></returns>
        public int addTestResult(UploadModel um) {
            if (!isConnected())
            {
                Log.info($"!isConnected() addTestResult={um}");
                return -1;
            }
            if (SystemGlobal.uploadConfig.IsSql)
            {
                int row = 0;
                try
                {
                    row = db.Db.Insertable(getFields(um)).AS(config.table_name).ExecuteCommand();
                }
                catch (Exception ex)
                {
                    row = -1;
                    Log.info("addTestResult um=" + um + " ex=" + ex.Message);
                }
                return row;
            }
            else {
                return addTestResultBySP(um);
            }
        }
        /// <summary>
        /// 获取所有要插入的字段和值
        /// </summary>
        /// <param name="um"></param>
        /// <returns></returns>
        private Dictionary<string, object> getFields(UploadModel um)
        {
           
            var dc = new Dictionary<string, object>();

            //判断是使用医院条码还是自带条码
            if (config.BarCodeLis)
            {
                dc.Add(config.barcode_name, nullDefault(um.lisBarcode));
            }
            else
            {
                string patientNum="";
                if (um.patient != null) {
                    patientNum = nullDefault(um.patient.patientNum);
                }
                dc.Add(config.barcode_name, patientNum);
            }
            //其他可选字段
            config.choosable_fields.ForEach(field => {
                if (field.is_check)
                {
                    switch ((FieldType)field.field_type)
                    {
                        //case FieldType.Barcode:
                        //    dc.Add(field.field_name, nullDefault(um.lisBarcode));
                        //    break;
                        case FieldType.PatientName:
                            dc.Add(field.field_name, um.patient == null ? "" : nullDefault(um.patient.patientName));
                            break;
                        case FieldType.PatientGender:
                            dc.Add(field.field_name, um.patient == null ? "" : nullDefault(um.patient.patientSex));
                            break;
                        case FieldType.PatientAge:
                            dc.Add(field.field_name, um.patient == null ? "" : nullDefault(um.patient.patientAge));
                            break;
                        case FieldType.Concentration:
                            dc.Add(field.field_name, nullDefault(um.concentration));
                            break;
                        case FieldType.Concentration2:
                            dc.Add(field.field_name, nullDefault(um.concentration2));
                            break;
                        case FieldType.DetectionResult:
                            dc.Add(field.field_name, nullDefault(um.detectionResult));
                            break;
                        case FieldType.DetectionNum:
                            dc.Add(field.field_name, nullDefault(um.detectionNum));
                            break;
                        case FieldType.DetectionTime:
                            dc.Add(field.field_name, ToolUtils.ConvertLongToDateTime(long.Parse(nullDefault(um.detectionTime))));
                            break;
                        case FieldType.DetectionDoctor:
                            dc.Add(field.field_name, nullDefault(um.doctor));
                            break;
                        case FieldType.ProjectName:
                            dc.Add(field.field_name, um.project == null ? "" : nullDefault(um.project.projectName));
                            break;
                        case FieldType.ProjectCode:
                            dc.Add(field.field_name, um.project == null ? "" : nullDefault(um.project.code));
                            break;
                        case FieldType.ProjectLjz:
                            dc.Add(field.field_name, um.project == null ? "" : nullDefault(um.project.ljz));
                            break;
                        case FieldType.ProjectConUnit:
                            dc.Add(field.field_name, um.project == null ? "" : nullDefault(um.project.concentrateUnit));
                            break;
                        case FieldType.ProjectLjz2:
                            dc.Add(field.field_name, um.project == null ? "" : nullDefault(um.project.ljz2));
                            break;
                        case FieldType.ProjectConUnit2:
                            dc.Add(field.field_name, um.project == null ? "" : nullDefault(um.project.concentrateUnit2));
                            break;
                        case FieldType.ResultTestCardQrcode:
                            dc.Add(field.field_name,  nullDefault(um.testCardNum));
                            break;
                        case FieldType.ResultT:
                            dc.Add(field.field_name, nullDefault(um.t));
                            break;
                        case FieldType.ResultC:
                            dc.Add(field.field_name, nullDefault(um.c));
                            break;
                        case FieldType.ResultTC:
                            dc.Add(field.field_name, nullDefault(um.dr));
                            break;
                        case FieldType.ResultT2:
                            dc.Add(field.field_name, nullDefault(um.t2));
                            break;
                        case FieldType.ResultC2:
                            dc.Add(field.field_name, nullDefault(um.c2));
                            break;
                        case FieldType.ResultTC2:
                            dc.Add(field.field_name, nullDefault(um.dr2));
                            break;
                        case FieldType.ResultPoints:
                            string point="";
                            if (um.pointsId > 0) {
                                if (um.points != null && um.points.Length > 0)
                                {
                                    point = um.points;
                                }
                                else if (um.point != null && um.point.point != null && um.point.point.Length > 0)
                                {
                                    point = um.point.point;
                                }
                                else {
                                    um = SqlHelper.getInstance().queryUploadModelPoint(um);
                                    point = um.point.point;
                                }
                            }
                            dc.Add(field.field_name, nullDefault(point));
                            break;
                    }
                }
            });
            config.fixed_fields.ForEach(field =>
            {
                if (field.is_check)
                {
                    dc.Add(field.field_name, nullDefault(field.default_value));
                }
            });
            return dc;
        }
        /// <summary>
        /// 存储数据，基于存储过程
        /// </summary>
        /// <param name="um"></param>
        /// <returns></returns>
        public int addTestResultBySP(UploadModel um) {
            if (!isConnected())
            {
                Log.info($"!isConnected() addTestResultBySP={um}");
                return -1;
            }
            string fun = SystemGlobal.uploadConfig.sp_name;
            List<SugarParameter> sps = new List<SugarParameter>();
            int rows = 0;

            Dictionary<string, object> ks = getFields(um);
            foreach (KeyValuePair<string, object> kv in ks) {
                SugarParameter par = new SugarParameter($"@{kv.Key}", kv.Value);
                sps.Add(par);
            }
            
            SugarParameter row = new SugarParameter($"@{SystemGlobal.uploadConfig.out_name}", rows);
            row.Direction = System.Data.ParameterDirection.Output;
            sps.Add(row);
            db.Db.Ado.UseStoredProcedure().SqlQuerySingle<int>(fun, sps);
            rows = (int)row.Value;
            Log.info("finish");
            return rows;

        }

        /// <summary>
        /// 覆盖数据
        /// </summary>
        /// <param name="um"></param>
        public int updateTestResult(UploadModel um) {
            if (!isConnected())
            {
                Log.info($"!isConnected() updateTestResult={um}");
                return -1;
            }
            int row = 0;
            try
            {
                row = db.Db.Updateable(getFields(um)).AS(getConfig().table_name).WhereColumns(primaryKey).ExecuteCommand();
            }
            catch (Exception ex)
            {
                row = -1;
                Log.info("updateTestResult um=" + um + " ex=" + ex.Message);
            }
            return row;
        }
        /// <summary>
        /// 根据主键查找记录是否存在
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool isExistTestResultByPrimaryKey(string key)
        {
            if (!isConnected())
            {
                Log.info($"!isConnected() isExistTestResultByPrimaryKey={key}");
                return false;
            }
            int row = 0;
            try
            {
                var conModels = new List<IConditionalModel>();
                conModels.Add(new ConditionalModel { FieldName = primaryKey, ConditionalType = ConditionalType.Equal, FieldValue = key });
                row = db.Db.Queryable(getConfig().table_name, "t").Where(conModels).Count();
            }
            catch (Exception ex)
            {
                row = 0;
                Log.info("getTestResult key=" + key + " ex=" + ex.Message);
            }
            return row > 0;
        }
        public string nullDefault(string value)
        {
            return value == null ? "" : value;
        }
        public string nullDefault(string value,string defaultValue) {
            return value == null ? defaultValue : value;
        }
    }
    
}
