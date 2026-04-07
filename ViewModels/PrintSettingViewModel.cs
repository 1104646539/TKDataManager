using Newtonsoft.Json;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using TKDataManager.model;
using TKDataManager.Services;
using TKDataManager.util;
using MessageBox = HandyControl.Controls.MessageBox;
//using w = System.Windows.Forms;
using hc = HandyControl.Controls;
using System.Windows.Controls;
using TKDataManager.Views;
using TKDataManager.config;
using TKDataManager.widget;
using HandyControl.Controls;
using TKDataManager.util;
namespace TKDataManager.ViewModels
{
    class PrintSettingViewModel : BindableBase
    {

        PrintViewService printViewService { get; set; }

        //打印机列表
        private List<string> printerNames;
        public List<string> PrinterNames
        {
            get { return printerNames; }
            set { SetProperty(ref printerNames, value); }
        }
        //打印机
        private string curPrinterName;
        public string CurPrinterName
        {
            get { return curPrinterName; }
            set { SetProperty(ref curPrinterName, value);
               
            }
        }
        /// <summary>
        /// 配置文件
        /// </summary>
        private ReportConfig config;

        public ReportConfig Config
        {
            get { return config; }
            set { SetProperty(ref config,value); }
        }
        ///// <summary>
        ///// 文件命名方式
        ///// 0 条码
        ///// 1 编号
        ///// </summary>
        //public int fileNameType;
        //public int FileNameType
        //{
        //    get { return fileNameType; }
        //    set
        //    {
        //        SetProperty(ref fileNameType, value);
        //    }
        //}
        /// <summary>
        /// 保存的路径
        /// </summary>
        private string saveFilePath;

        public string SaveFilePath
        {
            get { return saveFilePath; }
            set { SetProperty(ref saveFilePath, value); }
        }
        /// <summary>
        /// 模板的路径
        /// </summary>
        private string templateFilePath;

        public string TemplateFilePath
        {
            get { return templateFilePath; }
            set { SetProperty(ref templateFilePath, value); }
        }
        /// <summary>
        /// 双联卡模板的路径
        /// </summary>
        private string doubleTemplateFilePath;

        public string DoubleTemplateFilePath
        {
            get { return doubleTemplateFilePath; }
            set { SetProperty(ref doubleTemplateFilePath, value); }
        }
        private bool isClose;

        public bool IsClose
        {
            get { return isClose; }
            set { SetProperty(ref isClose, value); }
        }
        /// <summary>
        /// 选择保存的路径
        /// </summary>
        public DelegateCommand CommandSelectSavePath{ get; set; }
        /// <summary>
        /// 选择模板
        /// </summary>
        public DelegateCommand CommandSelectTemplatePath { get; set; }
        /// <summary>
        /// 选择模板
        /// </summary>
        public DelegateCommand CommandSelectDoubleTemplatePath { get; set; }
        /// <summary>
        /// 保存
        /// </summary>
        public DelegateCommand CommandSaveConfig { get; set; }
        DialogUtil dialogUtil;
        public PrintSettingViewModel(PrintViewService printViewService)
        {
            dialogUtil = DialogUtil.getInstance(SettingsWindowViewModel.DialogToken);
            this.printViewService = printViewService;
            this.CommandSaveConfig = new DelegateCommand(saveConfig);
            this.CommandSelectSavePath = new DelegateCommand(selectSavePath);
            this.CommandSelectTemplatePath = new DelegateCommand(selectTemplatePath);
            this.CommandSelectDoubleTemplatePath = new DelegateCommand(selectDoubleTemplatePath);
            Config = printViewService.getConfig();
            SaveFilePath = Config.save_path;
            TemplateFilePath = Config.template_path;
            DoubleTemplateFilePath = Config.double_template_path;
            //FileNameType = Config.file_name_type;
            PrinterNames = printViewService.getPrinterNames();
            //设置当前打印机
            if (PrinterNames.Contains(printViewService.getCurPrinterName()))
            {
                CurPrinterName = printViewService.getCurPrinterName();
            }

        }
        /// <summary>
        /// 选择模板
        /// </summary>
        private void selectTemplatePath()
        {
            System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog();  //选择文件夹
            openFileDialog.InitialDirectory = Config.template_path;
            openFileDialog.Filter = "(excel)|*.xlsx;*.xls;";
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string file = openFileDialog.FileName;
                TemplateFilePath = file;
            }
        }
        /// <summary>
        /// 选择双联卡模板
        /// </summary>
        private void selectDoubleTemplatePath()
        {
            System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog();  //选择文件夹
            openFileDialog.InitialDirectory = Config.template_path;
            openFileDialog.Filter = "(excel)|*.xlsx;*.xls;";
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string file = openFileDialog.FileName;
                DoubleTemplateFilePath = file;
            }
        }

        /// <summary>
        /// 选择保存路径
        /// </summary>
        private void selectSavePath()
        {
            System.Windows.Forms.FolderBrowserDialog openFileDialog = new System.Windows.Forms.FolderBrowserDialog();  //选择文件夹
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string file = openFileDialog.SelectedPath;
                SaveFilePath = file;
            }
        }
        public void showDialog(string msg = "", string title = "")
        {
            dialogUtil?.showTextDialog(msg, title);
        }

        public void closeDialog()
        {
            dialogUtil?.closeTextDialog();
        }
        /// <summary>
        /// 保存设置
        /// </summary>
        private void saveConfig()
        {
            config.save_path =SaveFilePath;
            config.template_path = TemplateFilePath;
            config.double_template_path = DoubleTemplateFilePath;
            config.printer_name = CurPrinterName;
            //config.file_name_type = FileNameType;


            if (!ToolUtils.fileIsExist(templateFilePath))
            {
                showDialog("模板路径无效");
                return;
            }
            if (!ToolUtils.fileIsExist(doubleTemplateFilePath))
            {
                showDialog("双联卡模板路径无效");
                return;
            }
            if (!ToolUtils.dirIsExist(SaveFilePath))
            {
                showDialog("保存的路径无效");
                return;
            }
            if (config.is_ftp_upload) {
                if (string.IsNullOrEmpty(config.ftp_url) ||
                    string.IsNullOrEmpty(config.ftp_name) ||
                    string.IsNullOrEmpty(config.ftp_psw)) {
                    showDialog("请输入ftp参数");
                    return;
                }
                FtpUtil.getInstance().init();
            }
            

            Log.info("saveConfig config="+ Config);
            printViewService.setCurPrinterName(CurPrinterName);
            printViewService.setConfig(Config);
            SystemGlobal.reportConfig = Config;

            IsClose = true;
        }
    }
}
