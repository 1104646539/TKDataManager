using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using TKDataManager.model;

namespace TKDataManager.util
{
    class ExportTxt
    {
        /**
         *
         * 导出检测信息到指定文件夹。
         * 以时间+编号（条码）的形式为文件名
         * 如果文件名存在，就覆盖旧文件
         * 
         */
        public static  void export(UploadModel um)
        {
            //不需要自动导出
            if (!Properties.Settings.Default.IsAutoExportTxt) {
                return;
            }

            string rootPath = Properties.Settings.Default.ExportFilePath;
            string t = DateTime.Now.ToString("yyyy-MM-dd");//获取当天时间 并以”-“来定义格式
            string bs = "";
            if (Properties.Settings.Default.IsUid) {
                bs = um.detectionNum+"";
            }
            else {
                if (um.patient != null) {
                    bs = um.patient.patientNum;
                }
            }
            string path = rootPath +"\\"+ t +" "+(bs) + ".txt";//用当天时间 定义文件名

            //MessageBox.Show("path = "+path);
            Log.info("path = " + path);
            //if (!File.Exists(path)) {
            //    File.Create(path).Dispose();
            //}
            if (File.Exists(@path))
            {
                //存在 
                File.Delete(@path);
            }
          
            String text = getTxt(um);
            StreamWriter sw = File.AppendText(path); //添加数据
            sw.Write(text);//写入文件
            sw.Flush();
            sw.Close();//关闭
            
        }

        private static string getTxt(UploadModel um)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("result_detection_num:");
            sb.Append("" + um.detectionNum);
            sb.Append(",");
            sb.Append("result_t:");
            sb.Append("" + um.t);
            sb.Append(",");
            sb.Append("result_c:");
            sb.Append("" + um.c);
            sb.Append(",");
            sb.Append("result_tc:");
            sb.Append("" + um.dr);
            sb.Append(",");
            sb.Append("result_concentration:");
            sb.Append("" + um.concentration);
            sb.Append(",");
            sb.Append("result_detection_result:");
            sb.Append("" + um.detectionResult);
            sb.Append(",");
            sb.Append("result_detection_time:");
            sb.Append("" + um.detectionTime);
            sb.Append(",");
            sb.Append("project_concentrate_unit:");
            sb.Append("" + um.project.concentrateUnit);
            sb.Append(",");
            sb.Append("project_ljz:");
            sb.Append("" + um.project.ljz);
            sb.Append(",");
            sb.Append("project_name:");
            sb.Append("" + um.project.projectName);
            sb.Append(",");
            sb.Append("project_code:");
            sb.Append("" + um.project.code);
            sb.Append(",");
            if (um.patient != null) {
                sb.Append("patient_num:");
                sb.Append("" + um.patient.patientNum);
                sb.Append(",");
                sb.Append("patient_name:");
                sb.Append("" + um.patient.patientName);
                sb.Append(",");
                sb.Append("patient_age:");
                sb.Append("" + um.patient.patientAge);
                sb.Append(",");
                sb.Append("patient_gender:");
                sb.Append("" + um.patient.patientSex);
                sb.Append(",");
            }
            sb.Append("points:");
            sb.Append("" + um.points);
            return sb.ToString();
        }
    }
}
