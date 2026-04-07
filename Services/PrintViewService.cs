using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.config;
using TKDataManager.util;

namespace TKDataManager.Services
{
      interface IPrintViewService
    {

         List<String> getPrinterNames();
         ReportConfig getConfig();
         void setConfig(ReportConfig config);
         string getCurPrinterName();
    }

     class PrintViewService : IPrintViewService
    {
       
       
        public string getCurPrinterName()
        {
            return new PrintDocument().PrinterSettings.PrinterName;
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


        public void setConfig(ReportConfig config)
        {
            ToolUtils.saveJsonFile(config,SystemGlobal.Config_Report);
        }

       public ReportConfig getConfig()
        {
            return ToolUtils.getJsonFile<ReportConfig>(SystemGlobal.Config_Report);
        }
        /// <summary>
        /// 设置当前打印机
        /// </summary>
        /// <param name="curPrinterName"></param>
        public void setCurPrinterName(string curPrinterName)
        {
            String name = curPrinterName;
            if (name != null && !name.Equals(""))
            {
                Externs.SetDefaultPrinter(name);
                Log.info("设置默认打印机成功 name=" + name);
            }
        }

    }
}
