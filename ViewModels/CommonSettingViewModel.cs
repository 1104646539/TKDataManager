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
using Prism.Events;
using TKDataManager.widget;
using HandyControl.Controls;
using TKDataManager.sql;
using System.Threading;

namespace TKDataManager.ViewModels
{
    class CommonSettingViewModel : BindableBase, SerialPortUtil.OnSerialPortNewData2
    {
        public DelegateCommand commandSaveConfig { get; set; }

        public DelegateCommand<ContentControl> commandSelectMachine { get; set; }
        public DelegateCommand commandClearTestData { get; set; }
        public DelegateCommand commandClearConfigData { get; set; }

        public DelegateCommand commandSelectExportDir { get; set; }
        public DelegateCommand commandSetTimeLength { get; set; }
        public DelegateCommand commandSetGetTEMP { get; set; }
        public DelegateCommand commandSetTime { get; set; }
        public DelegateCommand commandEmptyRecord { get; set; }
        public DelegateCommand commandExportCheckedChange { get; set; }

        private CommonConfig config;

        public CommonConfig Config
        {
            get { return config; }
            set { SetProperty(ref config,value); }
        }

        private bool isClose;

        public bool IsClose
        {
            get { return isClose; }
            set { SetProperty(ref isClose, value); }
        }
        //自动导出txt
        private bool autoExportTxt = false;
        public bool AutoExportTxt
        {
            get { return autoExportTxt; }
            set { SetProperty(ref autoExportTxt, value);
                commonViewService.setAutoExportTxt(autoExportTxt);
            }
        }
        //导出txt文件以编号为名
        private bool exportUid = false;
        public bool ExportUid
        {
            get { return exportUid; }
            set { SetProperty(ref exportUid, value);
            }
        }
        //起始编号
        private string detectionNum;
        public string DetectionNum
        {
            get { return detectionNum; }
            set { SetProperty(ref detectionNum,value);  }
        }

        //微型仪器专属编号
        private string manualNum;
        public string ManualNum
        {
            get { return manualNum; }
            set { SetProperty(ref manualNum, value); }
        }

        //导出txt文件以条码为名
        private bool exportBarCode = false;
        public bool ExportBarCode
        {
            get { return exportBarCode; }
            set { SetProperty(ref exportBarCode, value);
               
            }
        }
        //是微型的就不可编辑
        private bool isNotManual;
        public bool IsNotManual
        {
            get => isNotManual; set => SetProperty(ref isNotManual, value);
        }
        //导出的文件夹地址
        private string exportFilePath = "";
        public string ExportFilePath
        {
            get { return exportFilePath; }
            set { SetProperty(ref exportFilePath, value);
                commonViewService.setExportFilePath(exportFilePath);
            }
        }
    
        //孵育时长
        private string setTimeLengthText = "";
        public string SetTimeLengthText
        {
            get { return setTimeLengthText; }
            set { SetProperty(ref setTimeLengthText, value); }
        }
        //孵育温度
        private string setGetTEMPText = "";
        public string SetGetTEMPText
        {
            get { return setGetTEMPText; }
            set { SetProperty(ref setGetTEMPText, value); }
        }
        //MCU版本
        private string mcuVersionText = "";
        public string McuVersionText
        {
            get { return mcuVersionText; }
            set { SetProperty(ref mcuVersionText, value); }
        }
        //是否是手动（微型）仪器
        private Visibility isManual = Visibility.Collapsed;
        public Visibility IsManual
        {
            get { return isManual; }
            set { SetProperty(ref isManual, value); }
        }
        //手动（微型）仪器时间
        private DateTime curDateTime;
        public DateTime CurDateTime
        {
            get { return curDateTime; }
            set { SetProperty(ref curDateTime, value); }
        }
        /// <summary>
        /// 焦点模式
        /// </summary>
        private int focMode;
        public int FocMode
        {
            get { return focMode; }
            set { SetProperty(ref focMode, value); }
        }
        /// <summary>
        /// 是否只显示当天数据
        /// </summary>
        private bool showToday;
        public bool ShowToday
        {
            get { return showToday; }
            set { SetProperty(ref showToday, value); }
        }
        /// <summary>
        /// 是否自动连接设备
        /// </summary>
        private bool autoConnect;
        public bool AutoConnect
        {
            get { return autoConnect; }
            set { SetProperty(ref autoConnect, value); }
        }
        /// <summary>
        /// 微型编号每天自动清零
        /// </summary>
        private bool manualNumAutoReset;
        public bool ManualNumAutoReset
        {
            get { return manualNumAutoReset; }
            set { SetProperty(ref manualNumAutoReset, value); }
        }
        IEventAggregator iea;
        private CommonViewService commonViewService;

        DialogUtil dialogUtil;
        public CommonSettingViewModel(CommonViewService commonViewService, IEventAggregator iea)
        {
            dialogUtil = DialogUtil.getInstance(SettingsWindowViewModel.DialogToken);
            this.iea = iea;
            this.commonViewService = commonViewService;
            commandClearTestData = new DelegateCommand(showClearTestData);
            commandClearConfigData = new DelegateCommand(showClearConfigData);

            commandSaveConfig = new DelegateCommand(saveConfig);
            commandSelectMachine = new DelegateCommand<ContentControl>(selectMachine);
            commandEmptyRecord = new DelegateCommand(showEmptyRecordDialog);
            commandSelectExportDir = new DelegateCommand(selectExportDir);
            commandSetTime = new DelegateCommand(setTime);
            commandSetGetTEMP = new DelegateCommand(setGetTEMP);
            commandSetTimeLength = new DelegateCommand(setTimeLength);
            commandExportCheckedChange = new DelegateCommand(exportCheckedChange);
            
            AutoExportTxt = commonViewService.getAutoExportTxt();
            ExportUid = commonViewService.getExportUid();
            ExportBarCode = !ExportUid;
            Config = SystemGlobal.commonConfig;
            ExportFilePath = commonViewService.getExportFilePath();
            CurDateTime = DateTime.Now;
            FocMode = Config.foc_mode;
            ShowToday = Config.show_today;
            AutoConnect = Config.auto_connect;
            DetectionNum = commonViewService.getDetectionNum();
            ManualNum = commonViewService.getManualNum()+"";
            ManualNumAutoReset = commonViewService.getManualNumAutoReset();
            IsNotManual = !Machine.isManual();
            if (!IsNotManual)
            {
                IsManual = Visibility.Visible;
                //获取版本号
                if (serialPortIsOpen())
                {
                    SerialPortUtil.getInstance().addOnSerialPortNewData2(this);
                    getVersion();
                }
            }
        }
        private void showClearTestData()
        {
            dialogUtil.showTextDialog("确定要清空所有记录吗？清空后将不能恢复！", "提示", "确定", () => {
                clearData();
            }, "取消", () => { closeDialog(); });
        }
        /// <summary>
        /// 清空数据库记录
        /// </summary>
        private void clearData()
        {
            SqlHelper.getInstance().clearData();
            showDialog("正在清除，清除完成后将关闭软件！");
            Task.Factory.StartNew(new Action(delegate {
                Thread.Sleep(5000);
                showDialog("清空完成，请重启软件！");
                App.Current.Dispatcher.Invoke(()=> {
                    iea.GetEvent<MyEvent>().Publish(Event.Simple((int)EventEnun.ExitApp));
                });
            }));
           
            
        }
        private void showClearConfigData()
        {
            dialogUtil.showTextDialog("确定要清空配置记录吗？清空后将不能恢复！", "提示", "确定", () => {
                clearConfigData();
            }, "取消", () => { closeDialog(); });
        }
        /// <summary>
        /// 清空配置信息
        /// </summary>
        private void clearConfigData()
        {
            
            showDialog("正在清除，清除完成后将关闭软件！");
            Task.Factory.StartNew(new Action(delegate {
                Thread.Sleep(5000);
                showDialog("清空完成，请重启软件！");
                App.Current.Dispatcher.Invoke(() => {
                    iea.GetEvent<MyEvent>().Publish(Event.Simple((int)EventEnun.ExitApp));
                });
            }));


        }
        private void showEmptyRecordDialog()
        {
            dialogUtil.showTextDialog("确定要清空记录吗？清空后将不能恢复！", "提示", "确定", () => {
                closeDialog();
                emptyRecord();
            }, "取消", () => { closeDialog(); });
        }

        private void exportCheckedChange()
        {
            Log.info($"ExportBarCode={ExportBarCode} exportUid={exportUid}");
            commonViewService.setExportUid(ExportUid);
        }
        
   
        /// <summary>
        /// 设置孵育时长
        /// </summary>
        private void setTimeLength()
        {
            if (!serialPortIsOpen()) {
                showDialog("串口未连接");
                return;
            }
            if (SetTimeLengthText.Length <= 1 || SetTimeLengthText.Length > 4)
            {
                showDialog("时长格式错误");
                return;
            }

            int timeLength = int.Parse(SetTimeLengthText);

            if (timeLength < 10 || timeLength > 5000)
            {
                showDialog("温度格式错误");
                return;
            }
            SerialPortUtil.SetTimeLength(timeLength);
        }

        private bool serialPortIsOpen()
        {
            if (SerialPortUtil.getInstance() != null && SerialPortUtil.getInstance().isOpen) {
                return true;
            }
            return false;
        }
        /// <summary>
        /// 获取设置孵育温度
        /// </summary>
        private void setGetTEMP()
        {
            if (!serialPortIsOpen())
            {
                showDialog("串口未连接");
                return;
            }
            if (SetGetTEMPText.Length <= 0 || SetGetTEMPText.Length > 5)
            {
                showDialog("温度格式错误");
                return;
            }

            double temp = double.Parse(SetGetTEMPText);

            if (temp < 20 || temp > 40)
            {
                showDialog("温度格式错误");
                return;
            }
            SerialPortUtil.SetGetTEMP(temp);
        }
        /// <summary>
        /// 设置微型仪器时间
        /// </summary>
        private void setTime()
        {
            if (!serialPortIsOpen())
            {
                showDialog("串口未连接");
                return;
            }
            //string sTime = CurDateTime.ToString("yyyy-MM-dd HH:mm:ss");
            string sTime = CurDateTime.ToString("yyyy-MM-dd HH:mm:ss");
            if (sTime.Length <= 0 || sTime.Length > 20)
            {
                showDialog("时间格式错误");
                return;
            }

            SerialPortUtil.SetTime(sTime);
        }
        /// <summary>
        /// 选择导出的文件夹地址
        /// </summary>
        private void selectExportDir()
        {
            System.Windows.Forms.FolderBrowserDialog openFileDialog = new System.Windows.Forms.FolderBrowserDialog();  //选择文件夹

            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string file = openFileDialog.SelectedPath;
                ExportFilePath = file;
            }
        }
        private void emptyRecord()
        {
            if (!serialPortIsOpen())
            {
                showDialog("串口未连接");
                return;
            }
            SerialPortUtil.EmptyRecord();

            showDialog(msg:"正在清空，请稍后……");
        }
        
        public void showDialog(string msg = "", string title = "")
        {
            dialogUtil?.showTextDialog(msg,title);       
        }

        public void closeDialog() {
            dialogUtil?.closeTextDialog();
        }
        private void getVersion()
        {
            if (!serialPortIsOpen())
            {
                //showDialog("串口未连接");
                return;
            }
            SerialPortUtil.GetVersion();

        }

        private void selectMachine(ContentControl w)
        {
            
            SelectMachineTypeWindow.isSettingStart = true;
            SelectMachineTypeWindow selectMachineTypeWindow = new SelectMachineTypeWindow();
            selectMachineTypeWindow.Show();
            SettingsWindow.settingsWindow.Close();
        }

        public void onNewDataForSerialPort2<T>(BaseModel<T> model, string code, string data)
        {
            App.Current.Dispatcher.BeginInvoke(new Action(delegate () {
                switch (code)
                {
                    case SerialGlobal.SetGetTEMP:
                        BaseModel<SetGetTEMPModel> setGetTEMPModel = JsonConvert.DeserializeObject<BaseModel<SetGetTEMPModel>>(data);
                        readdataSetGetTEMPModel(setGetTEMPModel);
                        break;
                    case SerialGlobal.GetID:
                        BaseModel<GetIDModel> getIDModel = JsonConvert.DeserializeObject<BaseModel<GetIDModel>>(data);
                        readdataGetIDModel(getIDModel);
                        break;
                    case SerialGlobal.EmptyRecord:
                        BaseModel<EmptyRecordModel> emptyRecordModel = JsonConvert.DeserializeObject<BaseModel<EmptyRecordModel>>(data);
                        readdataEmptyRecordModel(emptyRecordModel);
                        break;
                    case SerialGlobal.GetVersion:
                        BaseModel<GetVersionModel> getVersionModel = JsonConvert.DeserializeObject<BaseModel<GetVersionModel>>(data);
                        readdataGetVersionModel(getVersionModel);
                        break;
                    case SerialGlobal.SetTime:
                        BaseModel<SetTimeModel> setTimeModel = JsonConvert.DeserializeObject<BaseModel<SetTimeModel>>(data);
                        readdataSetTimeModel(setTimeModel);
                        break;
                    case SerialGlobal.SetTimeLength:
                        BaseModel<SetTimeLengthModel> setTimeLengthModel = JsonConvert.DeserializeObject<BaseModel<SetTimeLengthModel>>(data);
                        readdataSetTimeLengthModel(setTimeLengthModel);
                        break;
                    //case SerialGlobal.GetNO:
                    //    BaseModel<GetNOModel> getNOModel = JsonConvert.DeserializeObject<BaseModel<GetNOModel>>(data);
                    //    readdataGetNOModel(getNOModel);
                    //    break;
                    default:
                        break;
                }
            }));
        }
        /// <summary>
        /// 接收到获取流水号
        /// </summary>
        /// <param name="getNOModel"></param>
        private void readdataGetNOModel(BaseModel<GetNOModel> getNOModel)
        {
            if (getNOModel.data.no.Length > 0)
            {
                long num = long.Parse(getNOModel.data.no);
                if (num > 0)
                {
                    iea.GetEvent<MyEvent>().Publish(Event.Simple((int)EventEnun.RefreshDetectionNum));
                }
                else
                {
                   
                }
            }
            else
            {
               
            }
            
        }

        /// <summary>
        /// 接收到设置软件版本
        /// </summary>
        /// <param name="getVersionModel"></param>
        private void readdataGetVersionModel(BaseModel<GetVersionModel> getVersionModel)
        {
            McuVersionText = $"MCU当前版本:{getVersionModel.data.versionName}" ;
        }

        /// <summary>
        /// 接收到设置孵育时长
        /// </summary>
        /// <param name="setTimeLengthModel"></param>
        private void readdataSetTimeLengthModel(BaseModel<SetTimeLengthModel> setTimeLengthModel)
        {
            showDialog("设置孵育时长成功");
        }
        /// <summary>
        /// 接收到设置仪器时间
        /// </summary>
        /// <param name="setTimeModel"></param>
        private void readdataSetTimeModel(BaseModel<SetTimeModel> setTimeModel)
        {
            showDialog("设置仪器时间成功");
        }
        /// <summary>
        /// 接收到清空记录
        /// </summary>
        /// <param name="emptyRecordModel"></param>
        private void readdataEmptyRecordModel(BaseModel<EmptyRecordModel> emptyRecordModel)
        {
            showDialog("清空仪器记录成功");
            SerialPortUtil.GetNO();
        }
        /// <summary>
        /// 接收到获取仪器id
        /// </summary>
        /// <param name="getIDModel"></param>c
        private void readdataGetIDModel(BaseModel<GetIDModel> getIDModel)
        {
            //lbMcuVersion.Content = getIDModel.data.id;
        }
        /// <summary>
        /// 接收到设置孵育温度
        /// </summary>
        /// <param name="setGetTEMPModel"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void readdataSetGetTEMPModel(BaseModel<SetGetTEMPModel> setGetTEMPModel)
        {
            showDialog("设置孵育温度成功");
        }
        /// <summary>
        /// 保存配置
        /// </summary>
        private void saveConfig()
        {
            //commonViewService.setDetectionNum(detectionNum);
            Config.detection_num = DetectionNum;
            Config.foc_mode = FocMode;
            Config.show_today = ShowToday;
            Config.auto_connect = autoConnect;
            Config.manualNum = int.Parse(ManualNum);
            Config.manualNumAutoReset = ManualNumAutoReset;
            SystemGlobal.commonConfig = Config;
            ToolUtils.saveCommonConfig();

            iea.GetEvent<MyEvent>().Publish(Event.Simple((int)EventEnun.RefreshDetectionNum));

            IsClose = true;
        }
    }
}
