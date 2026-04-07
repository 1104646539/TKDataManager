using Spire.Pdf;
using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.model;
using TKDataManager.sql;
using static TKDataManager.util.ToolUtils;
namespace TKDataManager.util
{
    internal class ReportUtil
    {
        static ReportUtil reportExport;

        public static ReportUtil getInstance() {
            if (reportExport == null) {
                reportExport = new ReportUtil();
            }
            return reportExport;
        }

        /// <summary>
        /// 导出报告
        /// </summary>
        /// <param name="um"></param>
        public static Workbook createWookbook(UploadModel um) {
            Workbook workbook = null;
            if (um == null || um.project == null) {
                return null;
            }

                try
            {
                int[] points = null;
                if (um.points == null)
                {
                    um = SqlHelper.getInstance().queryUploadModelPoint(um);
                    if (um.points == null)
                    {
                        points = new int[1];
                    }
                    else
                    {
                        points = getPoints(um.points);
                    }
                }
                else
                {
                    points = getPoints(um.points);
                }
                //是否是双联卡
                bool isDoubleCard= ToolUtils.isDoubleCard(um.project.code);
                //point = um.point.point;
                //string point = "290,290,290,291,291,291,291,291,291,291,291,291,291,292,292,292,292,292,293,293,293,293,293,294,294,294,294,294,294,295,295,295,295,296,296,296,297,297,297,297,297,298,298,298,298,299,299,299,299,300,300,301,301,301,302,302,302,303,303,304,304,305,305,305,306,307,307,308,308,309,309,310,311,311,312,312,313,314,315,316,317,318,319,320,322,323,324,326,327,330,331,333,336,338,341,344,348,352,357,362,369,378,389,402,418,437,460,485,514,545,580,616,655,695,737,780,825,871,918,968,1019,1072,1127,1185,1244,1305,1368,1431,1495,1560,1622,1684,1744,1801,1855,1906,1954,1998,2038,2075,2111,2142,2172,2201,2228,2254,2280,2305,2329,2352,2377,2399,2421,2442,2462,2479,2494,2507,2516,2522,2523,2520,2510,2495,2474,2447,2413,2374,2331,2282,2229,2172,2112,2048,1982,1913,1842,1768,1694,1617,1539,1460,1380,1300,1219,1139,1061,985,913,845,782,723,671,624,582,546,514,488,465,446,430,416,405,395,387,380,374,369,364,360,356,353,349,347,344,342,340,338,336,334,332,331,329,328,326,325,324,323,321,320,319,318,318,317,316,315,315,314,313,313,312,312,311,311,311,310,310,310,309,309,309,309,309,308,308,308,308,308,308,308,308,309,309,309,309,309,310,310,311,312,312,312,313,314,314,315,316,317,318,319,320,321,322,324,325,326,328,330,331,333,336,338,340,343,345,348,352,355,359,363,368,373,379,387,395,405,417,432,448,469,492,518,548,582,621,663,710,761,819,882,952,1030,1115,1211,1317,1436,1569,1716,1881,2061,2254,2458,2670,2883,3091,3291,3480,3654,3809,3949,4070,4089,4089,4088,4088,4088,4089,4088,4088,4088,4088,4088,4089,4088,4088,4088,4088,4089,4088,4088,4088,4088,4088,4088,4088,4088,4088,4088,4088,4088,4089,4089,4088,4088,4088,4089,4088,4088,4088,4088,4089,4088,4074,4009,3906,3768,3601,3408,3194,2964,2723,2478,2236,2002,1782,1578,1396,1236,1096,978,878,793,722,664,615,574,540,511,486,465,448,432,418,406,396,387,379,372,365,359,354,349,345,341,337,334,331,329,326,324,322,320,318,317,315,314,313,312,310,309,308,307,306,306,305,304,304,303,302,302,301,301,301,300,300,299,299,299,299,298,298,298,298,298,298,298,298,298,298,298,298,298,298,299,298,299,299,299,299,299,300,300,300,301,301,301,301,302,302,302,302,302,303,303,303,303,303,304,304,304,304,304,305,305,305,305,306,306,306,306,306,307,307,307,307,307,307,307,308,307,307,308,308,308,308,308,308,308,308,308,308,308,308,308,308,308,308,308,308,308,308,308,308,308,308,308,308,309,308,309";
               
                
                string file = SystemGlobal.reportConfig.template_path;
                if (isDoubleCard) {
                    file = SystemGlobal.reportConfig.double_template_path;
                }
                workbook = new Spire.Xls.Workbook();
                workbook.Version = ExcelVersion.Version2016;
                workbook.LoadFromFile(file);
                Spire.Xls.Worksheet sheet = workbook.Worksheets[0];

                string patientName = "";
                string patientGender = "";
                string patientAge = "";
                string doctor = "";
                string qrcode ="";
                string detectionTime = "";
                string hospitalName = "";

                int con = 0;
                int ljz = 100;
                string unit = "";
                int con2 = 0;
                int ljz2 = 40;
                string unit2 = "";
                string result ="";
                string detectionNum = "";

                string projectName = "";
                string projectName2 = "";
                string projectCode = "";

                if (um.patient != null) {
                    patientName = strToStr(um.patient.patientName);
                    patientGender = strToStr(um.patient.patientSex);
                    patientAge= strToStr(um.patient.patientAge);
                }
                if (um.project != null)
                {
                    if (!isDoubleCard)
                    {
                        projectName = strToStr(um.project.projectName);
                        projectCode = strToStr(um.project.code);
                    }
                    else {
                        string[] ps = strToStr(um.project.projectName).Split('/');
                        if (ps.Length == 2) {
                            projectName = ps[0];
                            projectName2 = ps[1];
                        }
                    }
                }
                doctor = strToStr(um.doctor);
                qrcode = strToStr(um.lisBarcode);
                detectionNum = strToStr(um.detectionNum);
                if (um.detectionTime != null)
                {
                    long temp = 0;
                    long.TryParse(um.detectionTime,out temp);

                    detectionTime = strToStr(ConvertLongToDateTime(temp));
                }

                hospitalName = strToStr(SystemGlobal.reportConfig.hospital_name);
                //如果是无效就设为0
                try
                {
                    con = Convert.ToInt32(Convert.ToDouble(strToStr(um.concentration, "0")));
                }
                catch (Exception ex) {
                    con = 0;
                }
                try
                {
                    con2 = Convert.ToInt32(Convert.ToDouble(strToStr(um.concentration2, "0")));
                }
                catch (Exception ex)
                {
                    con2 = 0;
                }
                if (um.project != null) {
                    ljz =  Convert.ToInt32(Convert.ToDouble(strToStr(um.project.ljz, "100")));
                    unit = strToStr(um.project.concentrateUnit);
                    ljz2 =  Convert.ToInt32(Convert.ToDouble(strToStr(um.project.ljz2, "40")));
                    unit2 = strToStr(um.project.concentrateUnit2);
                }
                result = strToStr(um.detectionResult);

                sheet.Range["N1"].Text = patientName;
                sheet.Range["N2"].Text = patientGender;
                sheet.Range["N3"].Text = patientAge;
                sheet.Range["N4"].Text = doctor;
                sheet.Range["N5"].Text = detectionTime;
                sheet.Range["N6"].Text = hospitalName;
                sheet.Range["N7"].Text = projectName;

                sheet.Range["O1"].NumberValue = ljz;
                sheet.Range["O2"].NumberValue = con;
                sheet.Range["O3"].Text = unit;
                sheet.Range["O4"].Text = result;
                sheet.Range["O5"].Text = detectionNum;
                sheet.Range["O6"].Text = projectCode;
                sheet.Range["O7"].Text = qrcode;

                if (isDoubleCard) {
                    sheet.Range["P4"].Text = projectName2;
                    sheet.Range["P1"].NumberValue = ljz2;
                    sheet.Range["P2"].NumberValue = con2;
                    sheet.Range["P3"].Text = unit2;
                }

                for (int i = 0; i < points.Length; i++)
                {
                    sheet.Range["M" + (i + 1)].NumberValue = points[i];
                }
               
                Log.info("生成成功");
            }
            catch (Exception ex)
            {
                workbook = null;
                Log.info("生成失败 " + ex.Message);
            }

            return workbook;
        }
        /// <summary>
        /// 自动打印 保存报告
        /// </summary>
        /// <param name="um"></param>
        public static void autoPrintReport(UploadModel um) {

            Workbook workbook = createWookbook(um);

            if (workbook != null)
            {
                if (SystemGlobal.reportConfig.is_auto_print)
                {
                    Log.info("自动打印中");
                    printReport(workbook, getFileName(um));
                }
                if (SystemGlobal.reportConfig.is_auto_save)
                {
                    string filePath = getFilePath(um);
                    saveReport(filePath,workbook);
                }
                if (SystemGlobal.reportConfig.is_ftp_upload)
                {
                    string filePath = getFilePath(um);
                    uploadFtp(filePath);
                }
            }
            else {
                Log.info($"创建报告失败 um={um}");
            }

        }
        /// <summary>
        /// 打印报告
        /// </summary>
        /// <param name="um"></param>
        public static void printReport(UploadModel um, Action successAction = null, Action failedAction = null)
        {
            Workbook workbook = createWookbook(um);

            if (workbook != null)
            {
                printReport(workbook, getFileName(um), successAction,failedAction);
            }
        } 
        /// <summary>
        /// 打印报告
        /// </summary>
        /// <param name="workbook"></param>
        /// <param name="fileName"></param>
        private static void printReport(Workbook workbook, string fileName, Action successAction = null, Action failedAction = null)
        {
            if (workbook != null)
            {
                workbook.PrintDocument.DocumentName = fileName;
                if (!string.IsNullOrEmpty(SystemGlobal.reportConfig.printer_name))
                {
                    workbook.PrintDocument.PrinterSettings.PrinterName = SystemGlobal.reportConfig.printer_name;
                }
                try
                {
                    workbook.PrintDocument.Print(); 
                    Log.info($"打印报告中");
                    successAction?.Invoke();
                }
                catch (Exception ex)
                {
                    Log.info($"打印报告失败 {ex.Message}");
                    failedAction?.Invoke();
                }

            }
            else {
                failedAction?.Invoke();
            }
        }

        /// <summary>
        /// 保存报告，单独
        /// </summary>
        /// <param name="um"></param>
        public static void saveReport(UploadModel um,Action successAction=null,Action failedAction=null)
        {
            Workbook workbook = createWookbook(um);

            if (workbook != null)
            {
                string filePath = getFilePath(um);

                Log.info($"saveReport filePath={filePath}");

                saveReport(filePath, workbook);

                if (SystemGlobal.reportConfig.is_ftp_upload)
                {
                    uploadFtp(filePath);
                }
                //workbook.SaveToFile(System.Windows.Forms.Application.StartupPath + @"\30.xlsx", FileFormat.Version2016);
                successAction?.Invoke();
                Log.info($"保存报告成功 um={um}");
            }
            else {
                failedAction?.Invoke();
                Log.info($"保存报告失败 um={um}");
            }
        }
        /// <summary>
        /// 生成文件路径
        /// </summary>
        /// <param name="um"></param>
        /// <returns></returns>
        public static string getFilePath(UploadModel um)
        {
            return getSavePath() + @"\" + getFileName(um);
        }

        /// <summary>
        /// 保存报告
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="workbook"></param>
        private static void saveReport(string filePath, Workbook workbook)
        {
            if (SystemGlobal.reportConfig.IsSavePng)
            {
                Log.info($"保存报告 jpg");
                workbook.Worksheets[0].SaveToImage(filePath, System.Drawing.Imaging.ImageFormat.Jpeg);//保存图片
            }
            else
            {
                Log.info($"保存报告 pdf");
                workbook.Worksheets[0].SaveToPdf(filePath);
            }
        }
        /// <summary>
        /// 上传报告到ftp
        /// </summary>
        /// <param name="file"></param>
        private static void uploadFtp(string file) {
            if (SystemGlobal.reportConfig.is_ftp_upload) {
                FtpUtil.getInstance().upload(file);
            }
        }

        /// <summary>
        /// 获取保存的文件的根目录
        /// </summary>
        /// <returns></returns>
        public static string getSavePath() {
            string savePath = System.Windows.Forms.Application.StartupPath;
            if (!string.IsNullOrEmpty(SystemGlobal.reportConfig.save_path))
            {
                savePath = SystemGlobal.reportConfig.save_path;
            }
            return savePath;
        }
        
        /// <summary>
        /// 获取应该保存的文件名
        /// </summary>
        /// <param name="um"></param>
        /// <returns></returns>
        public static string getFileName(UploadModel um) {
            string fileName =null;

            fileName  = ToolUtils.ConvertTodayToShortString();
            if (um != null) {
                fileName+=" ";
                if (SystemGlobal.reportConfig.FileNameNumber) {
                    fileName += um.detectionNum ?? "";
                }   else {
                    fileName += um.lisBarcode??"";
                }
            }
            if (SystemGlobal.reportConfig.IsSavePng)
            {
                fileName += ".jpg";
            }
            else
            {
                fileName += ".pdf";
            }
            return fileName;
        }
        private static int[] getPoints(string point)
        {
            string[] points = point.Replace("[", "").Replace("]", "").Split(',');
            double step = 1;
            step = points.Length / 300d;
            int[] pointsInt = new int[300];
            int tempi, tempj;
            for (double i = 0, j = 0; i < points.Length; i += step, j++)
            {
                tempi = (int)(i < points.Length - 1 - (step * 2) ? i : points.Length - 1 - (step * 2));
                tempj = (int)(j < 299 ? j : 299);
                int.TryParse(points[tempi], out pointsInt[tempj]);
                //pointsInt[tempj]=  int.Parse(points[tempi]);

               // Log.info("tempi=" + tempi + " tempj=" + tempj + " i=" + i + " j=" + j + " point.Length=" + points.Length);

            }
            return pointsInt;
        }
    }
}
