using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SqlSugar;

namespace TKDataManager.config
{
    /// <summary>
    ///// 保存患者信息匹配配置
    /// </summary>
    internal class PatientInfoConfig : INotifyPropertyChanged
    {
        /// <summary>
        /// 是否开启患者信息匹配的功能
        /// </summary>
        /// 
        public bool is_open { get; set; } =false;

        /// <summary>
        /// 数据库连接参数 mysql
        /// </summary>
        public string connect_params { get; set; } = "";
        /// <summary>
        /// 数据库连接类型 
        /// 0 Mysql
        /// 1 SqlServer
        /// 3 Oracle
        /// </summary>
        public int db_type { get; set; } = 0;
        /// <summary>
        /// 匹配类型
        /// 0 医院条码
        /// 1 编号
        /// </summary>
        public int match_type { get; set; } = 0;
        /// <summary>
        /// 是否开启条码匹配功能，开启后结果上传时会根据录入的条码找到对应的医院条码从而匹配患者信息
        /// </summary>
        public bool barcode_match { get; set; } = false;
        /// <summary>
        /// 表名
        /// </summary>
        public string table_name { get; set; } = "user";
        public string patient_name { get; set; } = "patient_name";
        public string patient_gender { get; set; } = "patient_gender";
        public string patient_age { get; set; } = "patient_age";
        /// <summary>
        /// 条码
        /// </summary>
        public string qrcode { get; set; } = "qrcode";
        /// <summary>
        /// 编号
        /// </summary>
        public string result_detection_num { get; set; } = "patient_num";
        /// <summary>
        /// 检测医生
        /// </summary>
        public string detection_doctor { get; set; } = "";
        /// <summary>
        /// 连接方式
        /// 0 直连
        /// 1 存储过程
        /// </summary>
       public int connect_type { get; set; } = 0;
        /// <summary>
        /// 存储过程名
        /// </summary>
        public string sp_name { get; set; } = "";
        /// <summary>
        /// 条码键名
        /// </summary>
        public string key_name { get; set; } = "";
        /// <summary>
        /// 出参  oracle游标
        /// </summary>
        public string out_name { get; set; } = "";
        
        public event PropertyChangedEventHandler PropertyChanged;

        public PatientInfoConfig Copy() {
            return new PatientInfoConfig {
                is_open = is_open,
                connect_params = connect_params,
                db_type = db_type,
                table_name = table_name,
                patient_name = patient_name,
                patient_gender = patient_gender,
                patient_age = patient_age,
                qrcode = qrcode,
                result_detection_num = result_detection_num,
                detection_doctor = detection_doctor,
                match_type = match_type,
                barcode_match = barcode_match,
                key_name = key_name,
                sp_name = sp_name
            };
        }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented);
        }
        /// <summary>
        /// 是否是按编号匹配
        /// </summary>
        public bool IsMatchNum { get { return match_type == 1; } }
        /// <summary>
        /// 是否是按编号匹配
        /// </summary>
        public bool IsMatchQRCode { get { return match_type != 1; } }

        /// <summary>
        /// 是否直接连接
        /// true 直连
        /// false 存储过程
        /// </summary>
        public bool IsSql { get { return connect_type == 0; } }


        public bool IsMysql { get { return db_type == (int)DbType.MySql; } }
        public bool IsSqlServer { get { return db_type == (int)DbType.SqlServer; } }
        public bool IsOracle { get { return db_type == (int)DbType.Oracle; } }
    }
}
