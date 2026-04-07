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

namespace TKDataManager.sql
{
    /// <summary>
    /// 患者信息匹配数据帮助类
    /// 实现去医院提供的数据库中查找个人信息的功能
    /// </summary>
    internal class PatientSqlHelper
    {
        static PatientSqlHelper instance;
        //一页的最大行数
        public static int pageRows = 20;
        //配置信息
        static PatientInfoConfig config;
        static List<SelectModel> smsPatientInfo = new List<SelectModel>();
        static DB db = null;
        private PatientSqlHelper()
        {
            init();
        }
        public void init()
        {
            init((DbType)getConfig().db_type, getConfig().connect_params);
        }
        public static PatientInfoConfig getConfig()
        {
            if (config == null)
            {
                //获取本地配置文件的内容
                getLocalConfig();
            }
            return config;
        }
        public static PatientSqlHelper getInstance()
        {
            if (instance == null)
            {
                instance = new PatientSqlHelper();
            }
            return instance;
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
            //初始化信息匹配的查找参数
            List<SelectModel> sms = new List<SelectModel>();
            if (!string.IsNullOrEmpty(config.patient_name))
            {
                sms.Add(new SelectModel() { FiledName = config.patient_name, AsName = "patient_name" });
            }
            if (!string.IsNullOrEmpty(config.patient_gender))
            {
                sms.Add(new SelectModel() { FiledName = config.patient_gender, AsName = "patient_gender" });
            }
            if (!string.IsNullOrEmpty(config.qrcode))
            {
                sms.Add(new SelectModel() { FiledName = config.qrcode, AsName = "patient_num" });
            }
            //if (!string.IsNullOrEmpty(config.detection_doctor))
            //{
            //    sms.Add(new SelectModel() { FiledName = config.detection_doctor, AsName = "detection_doctor" });
            //}
            //if (!string.IsNullOrEmpty(config.result_detection_num))
            //{
            //    sms.Add(new SelectModel() { FiledName = config.result_detection_num, AsName = "result_detection_num" });
            //}
            if (!string.IsNullOrEmpty(config.patient_age))
            {
                sms.Add(new SelectModel() { FiledName = config.patient_age, AsName = "patient_age" });
            }
            smsPatientInfo = sms;

        }

        private static void getLocalConfig()
        {
            config = SystemGlobal.patienInfoConfig;
        }

        /// <summary>
        /// 保存配置信息，重新初始化
        /// </summary>
        /// <param name="pic"></param>
        public static void savePatientConfig(PatientInfoConfig pic)
        {
            ToolUtils.saveJsonFile(pic,SystemGlobal.Config_PatientInfoConfig);
            init((DbType)pic.db_type, pic.connect_params);
        }
        /// <summary>
        /// 按照条码查找信息
        /// </summary>
        /// <param name="patient_num"></param>
        public Task<PatientInfo> getPatientInfoByQRCode(string patient_num)
        {
            if (SystemGlobal.patienInfoConfig.IsSql)
            {
                var conModels = new List<IConditionalModel>();
                conModels.Add(new ConditionalModel { FieldName = config.qrcode, ConditionalType = ConditionalType.Equal, FieldValue = patient_num });

                return getPatientInfo(conModels);
            }
            else {
                return getPatientInfoBySP(patient_num);
            }
        }
        /// <summary>
        /// 按照编号查找信息
        /// </summary>
        /// <param name="result_detection_num"></param>
        public Task<PatientInfo> getPatientInfoByNum(string result_detection_num)
        {
            if (SystemGlobal.patienInfoConfig.IsSql)
            {
                var conModels = new List<IConditionalModel>();
                conModels.Add(new ConditionalModel { FieldName = config.result_detection_num, ConditionalType = ConditionalType.Equal, FieldValue = result_detection_num });
                return getPatientInfo(conModels);
            }
            else
            {
                return getPatientInfoBySP(result_detection_num);
            }
        }
        /// <summary>
        /// 获取信息，直连
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private Task<PatientInfo> getPatientInfo(List<IConditionalModel> conditionals)
        {
            if (!isConnected()) { Log.info("!isConnected "); return null; }
            Task<PatientInfo> pi =null;
            try
            {
                 pi = db.Db.Queryable<PatientInfo>()
                   .Select(smsPatientInfo)
                   .AS(config.table_name, "p")
                   .Where(conditionals)
                   .FirstAsync();
                Log.info("getPatientInfo pi=" + pi);
            }
            catch (Exception ex)
            {
                pi = null;
                Log.info($"getPatientInfo pi = null ex={ex.Message}");
            }
            return pi;
        }
        /// <summary>
        /// 获取信息，基于存储过程
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private Task<PatientInfo> getPatientInfoBySP(string value) {

            string fun = SystemGlobal.patienInfoConfig.sp_name;
            string key = $"@{SystemGlobal.patienInfoConfig.key_name}";
            List<SugarParameter> sps = new List<SugarParameter>();
            SugarParameter par = new SugarParameter(key, value);
            sps.Add(par);
            Task<PatientInfo> pi = null;
            try
            {
                if (!isConnected())
                {
                    Log.info($"getPatientInfoBySP value={value} isNotConnection");
                    return null;
                }
                if (SystemGlobal.patienInfoConfig.IsOracle)
                {
                    SugarParameter par2 = new SugarParameter($"@{SystemGlobal.patienInfoConfig.out_name}", ""); //有的传null报错，这边可以换了试试 null和""
                    par2.IsRefCursor = true;// 游标
                    par2.Direction = System.Data.ParameterDirection.Output;
                    sps.Add(par2);
                }
                pi = db.Db.Ado.UseStoredProcedure().SqlQuerySingleAsync<PatientInfo>(fun, sps);
            }
            catch (Exception ex) {
                Log.info($"getPatientInfoBySP value={value} ex={ex.Message}");
            }
            return pi;
        }

        //private PatientInfo getPatientInfo(List<IConditionalModel> conditionals)
        //{
        //    if (!isConnected()) { Log.info("!isConnected "); return null; }
        //    PatientInfo pi = null;
        //    try
        //    {
        //        pi = db.Db.Queryable<PatientInfo>()
        //          .Select(smsPatientInfo)
        //          .AS(config.table_name, "p")
        //          .Where(conditionals)
        //          .First();
        //        Log.info("getPatientInfo pi=" + pi);
        //    }
        //    catch (Exception ex)
        //    {
        //        pi = null;
        //        Log.info($"getPatientInfo pi = null ex={ex.Message}");
        //    }
        //    return pi;
        //}
        ///// <summary>
        ///// 获取信息，基于存储过程
        ///// </summary>
        ///// <param name="str"></param>
        ///// <returns></returns>
        //private PatientInfo getPatientInfoBySP(string value)
        //{

        //    string fun = SystemGlobal.patienInfoConfig.sp_name;
        //    string key = $"@{SystemGlobal.patienInfoConfig.key_name}";
        //    List<SugarParameter> sps = new List<SugarParameter>();
        //    SugarParameter par = new SugarParameter(key, value);
        //    sps.Add(par);
        //    PatientInfo pi = null;
        //    try
        //    {
        //        if (!isConnected())
        //        {
        //            Log.info($"getPatientInfoBySP value={value} isNotConnection");
        //            return null;
        //        }
        //        if (SystemGlobal.patienInfoConfig.IsOracle)
        //        {
        //            SugarParameter par2 = new SugarParameter($"@{SystemGlobal.patienInfoConfig.out_name}", ""); //有的传null报错，这边可以换了试试 null和""
        //            par2.IsRefCursor = true;// 游标
        //            par2.Direction = System.Data.ParameterDirection.Output;
        //            sps.Add(par2);
        //        }
        //        pi = db.Db.Ado.UseStoredProcedure().SqlQuerySingle<PatientInfo>(fun, sps);
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.info($"getPatientInfoBySP value={value} ex={ex.Message}");
        //    }
        //    return pi;
        //}
        /// <summary>
        /// 未连接数据库
        /// </summary>
        /// <returns></returns>
        public static bool isConnected()
        {
            return instance != null && config != null && db != null && db.Db != null;
        }
    }
  }
