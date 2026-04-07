using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.config;
using TKDataManager.model;

namespace TKDataManager.util
{
     class SystemGlobal
    {
        /// <summary>
        /// 仪器id
        /// </summary>
        public static string machineId;
        /// <summary>
        /// 选择仪器类型的对话框是否是从设置界面点击的
        /// </summary>
        public static bool isSettingStart;
        /// <summary>
        /// 仪器id
        /// </summary>
        public static int MachineId {
            get => SystemGlobal.commonConfig.machine_type;
        }
        /// <summary>
        /// 报告配置文件路径
        /// </summary>
        public static string Config_Report = ToolUtils.GetCurrentProjectPath + "/ReportConfig.json"; 
        /// <summary>
        /// 报告配置文件路径
        /// </summary>
        public static string Config_Common = ToolUtils.GetCurrentProjectPath + "/CommonConfig.json";
        /// <summary>
        /// 上传配置文件路径
        /// </summary>
        public static string Config_Upload = ToolUtils.GetCurrentProjectPath + "/UploadConfig.json";
        /// <summary>
        /// 信息匹配配置文件路径
        /// </summary>
        public static string Config_PatientInfoConfig = ToolUtils.GetCurrentProjectPath + "/PatientInfoConfig.json";
        /// <summary>
        /// 默认的模板文件路径
        /// </summary>
        public static string Template_Path = ToolUtils.GetCurrentProjectPath + @"/template/A4.xlsx";
        /// <summary>
        /// 默认的双联卡模板文件路径
        /// </summary>
        public static string DoubleTemplate_Path = ToolUtils.GetCurrentProjectPath + @"/template/A4-双联卡.xlsx";
        /// <summary>
        /// 默认的文件保存路径
        /// </summary>
        public static string Save_Path = ToolUtils.GetCurrentProjectPath + "/报告";
        public static PatientInfoConfig patienInfoConfig;
        public static UploadConfig uploadConfig;
        public static ReportConfig reportConfig;
        public static CommonConfig _commonConfig;
        public static CommonConfig commonConfig { get { if (_commonConfig == null) {
                    _commonConfig=ToolUtils.getJsonFile<CommonConfig>(SystemGlobal.Config_Common);
                } return _commonConfig; }  set { _commonConfig = value; } }

    }
}
