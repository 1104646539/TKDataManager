using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using TKDataManager.model;
using TKDataManager.sql;

namespace TKDataManager.util
{
    class PrintHelper
    {
        public static string pdfExePath = Environment.CurrentDirectory + @"\Dll\SumatraPDF-3.4.6-64.exe";

        //生成pdf的工具类
        static PDFUtil pdfUtil = new PDFUtil();
        //打印pdf
        public static bool print(UploadModel um) {

            //1、生成
            string filePath =createPdf( um,null);
            //2、打印
            printFile(filePath);

            return true;
            
        }


        //生成pdf
        public static string createPdf(UploadModel um,string rootDir) {
            //1、先找到points
            if (um.pointsId > 0 && um.points == null)
            {
                um = SqlHelper.getInstance().queryUploadModelPoint(um);
            }

            string filePath = getFilePath(um, rootDir);
            pdfUtil.createPDF(filePath, um);
            return filePath;
        }
        /**
         *  文件路径默认（isCurrentDir==true时）为 当前软件目录+TK_PDF+当前日期+文件名
         *  （isCurrentDir==false时）为 +TK_PDF+当前日期+文件名
         *  
         *  文件名为 um.patient.patientNum+ ".pdf" 或者 um.detectionNum+ ".pdf"
         *  
         *  
         *  
         **/
        private static string getFilePath(UploadModel um,string rootDir)
        {
            string folder = Directory.GetCurrentDirectory();
            if (rootDir!=null) {
                folder = rootDir;
            }
            string fileName = "";
            if (um.patient != null && um.patient.patientNum != null && !um.patient.patientNum.Equals(""))
            {
                fileName = um.patient.patientNum + ".pdf";
            }
            else if (um.detectionNum != null && !um.detectionNum.Equals(""))
            {
                fileName = um.detectionNum + ".pdf";
            }
            else {
                fileName = DateTime.Now.ToString("yyyy年MM月dd日hh时mm分ss秒")+".pdf";
            }


            folder += "\\TK_PDF";
            string date = DateTime.Now.ToString("yyyy年MM月dd日");
            folder += "\\"+date;

            createDir(folder);
            
            return folder + "\\" + fileName;
        }
        /**
         * 
         * 创建和删除目录
         * 
         **/
        private static void createDir(string folder)
        {
            DirectoryInfo root = new DirectoryInfo(folder);
            if (!root.Exists) {
                root.Create();
                return;
            }

            //DirectoryInfo[] files = root.Parent.GetDirectories();
            //for (int i = 0; i < files.Length;i++) {
            //    if(!files[i].Name.Equals(new DirectoryInfo(folder).Name))
            //    {
            //        //files[i].Delete();
            //    }
            //}
        }

        public static bool print(List<UploadModel> ums) {
            for (int i = 0; i < ums.Count; i++) {
                print(ums[i]);
            }
            return true;
        }
        /// <summary>
        /// 通用的，使用系统print命令行
        /// </summary>
        /// <param name="pathStr"></param>
        /// <returns></returns>
        public static bool printFileCommon(string pathStr)
        {
            try
            {
                if (File.Exists(pathStr) == false)
                {
                    return false;
                }
                //var printer = new CleanupFilesPrinter(new PDFtoPrinterPrinter());
                ////var printTimeout = new TimeSpan(0, 0, 30);
                //MessageBox.Show("printerName=" + new PrintDocument().PrinterSettings.PrinterName + " pathStr=" + pathStr);
                //printer.Print(new PrintingOptions(new PrintDocument().PrinterSettings.PrinterName, pathStr));

                var pr = new System.Diagnostics.Process
                {
                    StartInfo =
                    {
                        FileName = pathStr,
                        CreateNoWindow = true,
                        UseShellExecute = true,
                        WindowStyle = ProcessWindowStyle.Hidden,
                        Verb = "Print"
                    }
                };
                pr.Start();

                return true;
            }
            catch (Exception e)
            {
                MessageBox.Show("e=" + e.ToString());
                return false;
            }
        }
        /// <summary>
        /// 默认的，使用第三方程序
        /// </summary>
        /// <param name="pathStr"></param>
        /// <returns></returns>
             public static bool printFileDefault(string pathStr)
        {
            try
            {
                if (File.Exists(pathStr) == false)
                {
                    return false;
                }

                string commandPrint = $"{pdfExePath}";
                Process.Start(commandPrint, $"-print-to-default {pathStr}");
                return true;
            }
            catch (Exception e)
            {
                MessageBox.Show("e=" + e.ToString());
                return false;
            }
        }
        /// <summary>
        /// 3、打印  
        /// PrintMode 0 使用第三方
        /// PrintMode 1 使用print命令行
        /// </summary>
        /// <param name="filePath"></param>
        private static void printFile(string filePath)
        {
            //if (Properties.Settings.Default.PrintMode == 0)
            //{
                printFileDefault(filePath);
            //}
            //else { 
            //    printFileCommon(filePath);
            //}
        }
    }

}
