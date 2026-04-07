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
    internal class UploadConfig : INotifyPropertyChanged
    {
        /// <summary>
        /// 是否开启患者信息匹配的功能
        /// </summary>
        /// 
        public bool is_open { get; set; } =false;
        /// <summary>
        /// 是否自动上传
        /// </summary>
        /// 
        public bool is_auto { get; set; } = false;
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
        /// 串口口 
        /// </summary>
        public string serial_port_name { get; set; } = "";
        
        /// <summary>
        /// 上传方式
        /// 0 数据库
        /// 1 txt导出
        /// </summary>
        public int upload_type { get; set; } = 0;

        /// <summary>
        /// 串口波特率
        /// </summary>
        public int baud_rate { get; set; } = 115200;
        /// <summary>
        /// 条码相同时是否覆盖
        /// </summary>
        public bool is_cover { get; set; } = true;

        /// <summary>
        /// 表名
        /// </summary>
        public string table_name { get; set; } = "detection_result";
        /// <summary>
        /// 可选字段
        /// </summary>
        public List<Field> choosable_fields;
        /// <summary>
        /// 固定字段
        /// </summary>
        public List<Field> fixed_fields;
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>
        /// 导出txt的目录
        /// </summary>
        public string exportTxtPath { get; set; } = "";
        /// <summary>
        /// 表名
        /// </summary>
        public string sp_name { get; set; } = "";
        /// <summary>
        /// 表名
        /// </summary>
        public string out_name { get; set; } = "";

        /// <summary>
        /// 连接方式
        /// 0 直连
        /// 1 存储过程
        /// </summary>
        public int connect_type { get; set; } = 0;
        /// <summary>
        /// 上传的条码 
        /// 0 医院条码
        /// 1 自带条码
        /// </summary>
        public int barcode_type { get; set; } = 0;
        /// <summary>
        /// txt导出文件名命名规则 
        /// 0 条码
        /// 1 编号
        /// </summary>
        public int export_file_name_type { get; set; } = 0;

        /// <summary>
        /// 条码的字段名
        /// </summary>
        public string barcode_name { get; set; } = "";
        public UploadConfig Copy() {
            return new UploadConfig
            {
                is_open = is_open,
                connect_params = connect_params,
                db_type = db_type,
                table_name = table_name,
                upload_type = upload_type,
                baud_rate= baud_rate,
                is_cover = is_cover,
                choosable_fields = choosable_fields,
                fixed_fields = fixed_fields,
                connect_type = connect_type,
                export_file_name_type = export_file_name_type,
                sp_name = sp_name,
                out_name = out_name,
                barcode_type = barcode_type,
                exportTxtPath = exportTxtPath,
                barcode_name = barcode_name,
            };
        }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented);
        }
        /// <summary>
        /// 字段
        /// </summary>
        public class Field {
            public string field_name { get; set; }
            public string show_text { get; set; }
            public int field_type { get; set; }
            public bool is_check { get; set; }
            public string default_value { get; set; }
        }
        /// <summary>
        /// 字段的定位
        /// </summary>
        public enum FieldType {
            Barcode,
            PatientName,
            PatientGender,
            PatientAge,
            DetectionNum,
            DetectionTime,
            DetectionDoctor,
            Concentration,
            Concentration2,
            DetectionResult,
            ProjectName,
            ProjectCode,
            ProjectLjz,
            ProjectConUnit,
            ProjectLjz2,
            ProjectConUnit2,
            ResultTestCardQrcode,
            ResultT,
            ResultC,
            ResultTC,
            ResultT2,
            ResultC2,
            ResultTC2,
            ResultPoints
        }
        /// <summary>
        /// 上传方式，是否是数据库
        /// </summary>
        public bool IsUploadDB
        {
            get { return upload_type == 0; }
        }
        /// <summary>
        /// 上传方式，是否是串口
        /// </summary>
        public bool IsUploadSerial
        {
            get { return upload_type == 1; }
        }
        public bool IsMysql { get { return db_type == (int)DbType.MySql; } }
        public bool IsSqlServer { get { return db_type == (int)DbType.SqlServer; } }
        public bool IsOracle { get { return db_type == (int)DbType.Oracle; } }

        /// <summary>
        /// 是否直接连接
        /// true 直连
        /// false 存储过程
        /// </summary>
        public bool IsSql { get { return connect_type == 0; } }
        /// <summary>
        /// 上传时 条码是否是医院条码
        /// </summary>
        public bool BarCodeLis { get { return barcode_type == 0; } }
        /// <summary>
        /// 导出文件名 是否使用条码
        /// </summary>
        public bool ExportFileNameBarCode { get { return export_file_name_type == 0; } }

    }
}
