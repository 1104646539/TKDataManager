using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDataManager.config
{
    internal class ReportConfig
    {
        /// <summary>
        /// 是否自动打印
        /// </summary>
        public bool is_auto_print { get; set; } = false;
        /// <summary>
        /// 是否自动保存
        /// </summary>
        public bool is_auto_save { get; set; } = false;
        /// <summary>
        /// 是否打开ftp上传
        /// </summary>
        public bool is_ftp_upload { get; set; } = false;
        /// <summary>
        /// 保存的格式 
        /// 0 pdf
        /// 1 jpg
        /// </summary>
        public int save_type { get; set; } = 0;
        /// <summary>
        /// 驱动的格式
        /// 0 默认  使用自带的第三方软件
        /// 1 通用  使用系统的print
        /// </summary>
        public int drive_type { get; set; } = 0;
        /// <summary>
        /// 保存的文件名的类型
        /// 0  按条码
        /// 1  按编号
        /// </summary>
        public int file_name_type { get; set; } = 0;
        /// <summary>
        /// 医院名
        /// </summary>
        public string hospital_name { get; set; } ="";
        /// <summary>
        /// 打印机名
        /// </summary>
        public string printer_name { get; set; } = "";
        /// <summary>
        /// 文件保存的路径
        /// </summary>
        public string save_path { get; set; } = "";

        /// <summary>
        /// 打印模板的路径
        /// </summary>
        public string template_path { get; set; } = "";
        /// <summary>
        /// 双联卡打印模板的路径
        /// </summary>
        public string double_template_path { get; set; } = "";
        
        //ftp相关
        public string ftp_url { get; set; } = "";
        public string ftp_port { get; set; } = "";
        public string ftp_dir { get; set; } = "";
        public string ftp_name { get; set; } = "";
        public string ftp_psw { get; set; } = "";

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented);
        }

        public ReportConfig copy() { 
            return new ReportConfig()
            {
                is_auto_print = is_auto_print,
                is_auto_save = is_auto_save,
                save_type = save_type,
                drive_type = drive_type,
                file_name_type = file_name_type,
                hospital_name = hospital_name,
                printer_name = printer_name,
                save_path = save_path,
                ftp_url = ftp_url, 
                ftp_port = ftp_port,
                ftp_name = ftp_name,
                ftp_psw = ftp_psw,
                template_path= template_path,
                ftp_dir = ftp_dir,
                is_ftp_upload = is_ftp_upload,
                double_template_path = double_template_path,
            };
        }
        //保存的类型Png
        public bool IsSavePng { get { return save_type == 1; } }
        //保存的类型Pdf
        public bool IsSavePdf { get { return save_type == 0; } }
        //文件命名规则 条码
        public bool FileNameBarCode { get { return file_name_type == 0; } }
        //文件命名规则 编号
        public bool FileNameNumber { get { return file_name_type == 1; } }
    }
}
