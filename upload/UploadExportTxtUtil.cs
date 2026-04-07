using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.config;
using TKDataManager.model;
using TKDataManager.sql;
using static TKDataManager.config.UploadConfig;

namespace TKDataManager.util
{
    /// <summary>
    /// 上传方式-导出txt
    /// 每次接收到结果都转存到本地
    /// </summary>
    public class UploadExportTxtUtil
    {
        static UploadExportTxtUtil instance;
        public static UploadExportTxtUtil getInstance()
        {
            if (instance == null)
            {
                instance = new UploadExportTxtUtil();
            }
            return instance;
        }
        private UploadExportTxtUtil() { }

        public int export(UploadModel um)
        {
            string fileName = DateTime.Now.ToString("yyyy-MM-dd ");

            //判断是使用医院条码还是自带条码
            if (SystemGlobal.uploadConfig.ExportFileNameBarCode)
            {
                if (SystemGlobal.uploadConfig.BarCodeLis)
                {
                    fileName += nullDefault(um.lisBarcode);
                }
                else
                {
                    fileName += nullDefault(um.patient.patientNum);
                }
            }
            else
            {
                fileName += nullDefault(um.detectionNum);
            }
            fileName += ".txt";
            string path = SystemGlobal.uploadConfig.exportTxtPath + "/" + fileName;

            string content = getTxtContent(um);
            using (StreamWriter sw = File.CreateText(path))
            {
                sw.Write(content);//写入文件
                sw.Flush();
                sw.Close();//关闭
            }
            return 1;
        }

        private string getTxtContent(UploadModel um)
        {
            Dictionary<string, object> dis = getFields(um);

            StringBuilder sb = new StringBuilder();
            sb.Append("{");
            foreach (string key in dis.Keys)
            {
                dis.TryGetValue(key, out object value);
                sb.Append("\""+key + "\":\"" + value+"\"");
                sb.Append(",");
            }
            sb.Remove(sb.Length - 1, 1);
            sb.Append("}");

            return sb.ToString();
        }

        /// <summary>
        /// 获取所有要插入的字段和值
        /// </summary>
        /// <param name="um"></param>
        /// <returns></returns>
        private Dictionary<string, object> getFields(UploadModel um)
        {

            var dc = new Dictionary<string, object>();
            if (SystemGlobal.uploadConfig.BarCodeLis)
            {
                dc.Add(SystemGlobal.uploadConfig.barcode_name, nullDefault(um.lisBarcode));
            }
            else
            {
                string patientNum = "";
                if (um.patient != null)
                {
                    patientNum = nullDefault(um.patient.patientNum);
                }
                dc.Add(SystemGlobal.uploadConfig.barcode_name, patientNum);
            }

            //其他可选字段
            SystemGlobal.uploadConfig.choosable_fields.ForEach(field =>
            {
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
                            dc.Add(field.field_name, nullDefault(um.testCardNum));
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
                            string point = "";
                            if (um.pointsId > 0)
                            {
                                if (um.points != null && um.points.Length > 0)
                                {
                                    point = um.points;
                                }
                                else if (um.point != null && um.point.point != null && um.point.point.Length > 0)
                                {
                                    point = um.point.point;
                                }
                                else
                                {
                                    um = SqlHelper.getInstance().queryUploadModelPoint(um);
                                    point = um.point.point;
                                }
                            }
                            dc.Add(field.field_name, nullDefault(point));
                            break;
                    }
                }
            });
            SystemGlobal.uploadConfig.fixed_fields.ForEach(field =>
            {
                if (field.is_check)
                {
                    dc.Add(field.field_name, nullDefault(field.default_value));
                }
            });
            return dc;
        }
        public string nullDefault(string value)
        {
            return value == null ? "" : value;
        }
        public string nullDefault(string value, string defaultValue)
        {
            return value == null ? defaultValue : value;
        }
    }
}
