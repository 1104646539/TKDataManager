using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.util;

namespace TKDataManager.Services
{
    public interface ICommonViewService
    {
        bool getExportUid();
         bool getAutoExportTxt();
         string getExportFilePath();
        
         List<String> getPrinterNames();

         void setExportUid(bool exportUid);
         void setAutoExportTxt(bool autoExportTxt);

         void setExportFilePath(string exportFilePath);
    
        void setDetectionNum(string detectionNum);
        string getDetectionNum();

        
    }

    public class CommonViewService : ICommonViewService
    {
       
        public bool getAutoExportTxt()
        {
            return Properties.Settings.Default.IsAutoExportTxt;
        }

  

        public string getCurPrinterName()
        {
            return new PrintDocument().PrinterSettings.PrinterName;
        }

        public string getDetectionNum()
        {
            return SystemGlobal.commonConfig.detection_num;
        }
        public int getManualNum()
        {
            return SystemGlobal.commonConfig.manualNum;
        }
        public bool getManualNumAutoReset() {
            return SystemGlobal.commonConfig.manualNumAutoReset;
        }
        public string getExportFilePath()
        {
            return Properties.Settings.Default.ExportFilePath;
        }

        public bool getExportUid()
        {
            return Properties.Settings.Default.IsUid;

        }


        public List<String> getPrinterNames()
        {
            List<String> fPrinters = new List<String>();
            fPrinters.Add(getCurPrinterName()); //默认打印机始终出现在列表的第一项
            foreach (String fPrinterName in PrinterSettings.InstalledPrinters)
            {
                if (!fPrinters.Contains(fPrinterName))
                {
                    fPrinters.Add(fPrinterName);
                }
            }
            return fPrinters;
        }

        /// <summary>
        /// 设置是否自动导出
        /// </summary>
        /// <param name="autoExportTxt"></param>
        public void setAutoExportTxt(bool autoExportTxt)
        {
            Properties.Settings.Default.IsAutoExportTxt = autoExportTxt;
            Properties.Settings.Default.Save();

        }
  
      
        /// <summary>
        /// 保存编号
        /// </summary>
        /// <param name="detectionNum"></param>
        public void setDetectionNum(string detectionNum)
        {
            SystemGlobal.commonConfig.detection_num = detectionNum;
            ToolUtils.saveCommonConfig();
        }

        /// <summary>
        /// 设置导出路径
        /// </summary>
        /// <param name="exportFilePath"></param>
        public void setExportFilePath(string exportFilePath)
        {
            Properties.Settings.Default.ExportFilePath = exportFilePath;
            Properties.Settings.Default.Save();
        }
        /// <summary>
        /// 设置自动导出的格式
        /// </summary>
        /// <param name="exportUid"></param>
        public void setExportUid(bool exportUid)
        {
            Properties.Settings.Default.IsUid = exportUid;
            Properties.Settings.Default.Save();
        }
      
    }
}
