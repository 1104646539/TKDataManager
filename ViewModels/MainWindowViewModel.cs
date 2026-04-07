using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using HandyControl.Controls;
using Newtonsoft.Json;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using TKDataManager.model;
using TKDataManager.Services;
using TKDataManager.sql;
using TKDataManager.util;
using TKDataManager.Views;
using TKDataManager.widget;
using WebSocketSharp;
using MessageBox = HandyControl.Controls.MessageBox;
using w = System.Windows.Forms;

namespace TKDataManager.ViewModels
{
    internal class MainWindowViewModel : BindableBase, SerialPortUtil.OnSerialPortListener, SerialPortUtil.OnSerialPortNewData, SerialPortUtil.OnSerialPortNewData2,
        NetworkClientUtil.OnNetWorkPortNewData
    {
        MainWindowService mainWindowService;

        public DelegateCommand<Collection<Object>> commandUpdateRecord { get; set; }
        public DelegateCommand<Object[]> commandNewRecord { get; set; }
        public DelegateCommand commandGetPatientInfo { get; set; }
        public DelegateCommand commandConnectSerialPort { get; set; }

        public DelegateCommand commandConnectNetwork { get; set; }

        public DelegateCommand commandShowHis { get; set; }

        public DelegateCommand<Collection<Object>> commandPrint { get; set; }
        public DelegateCommand<Collection<Object>> commandExportPdf { get; set; }
        public DelegateCommand<Collection<Object>> commandExportExcel { get; set; }
        public DelegateCommand<Collection<Object>> commandUpload { get; set; }

        public DelegateCommand commandShowSettings { get; set; }

        public DelegateCommand commandDataSync { get; set; }

        public DelegateCommand commandClearText { get; set; }

        public DelegateCommand<UploadModel> commandClickDetails { get; set; }

        public DelegateCommand commandPreviewKeyDown { get; set; }

        public DelegateCommand commandOnloaded { get; set; }

        public DelegateCommand<Collection<Object>> commandSkip { get; set; }
        //标题
        private string title;

        public string Title
        {
            get { return title; }
            set { SetProperty(ref title, value); }
        }

        //姓名
        private string patientName;

        public string PatientName
        {
            get { return patientName; }
            set { SetProperty(ref patientName, value); }
        }

        //选中的
        private UploadModel selectItem;

        public UploadModel SelectItem
        {
            get { return selectItem; }
            set
            {
                SetProperty(ref selectItem, value);
                selectChange();
            }
        }

        /// <summary>
        /// 所有选中的数据
        /// </summary>
        private List<UploadModel> selectItems;

        public List<UploadModel> SelectItems
        {
            get { return selectItems; }
            set { SetProperty(ref selectItems, value); }
        }


        //性别
        private string patientGender;

        public string PatientGender
        {
            get { return patientGender; }
            set { SetProperty(ref patientGender, value); }
        }
        //年龄
        private string patientAge;

        public string PatientAge
        {
            get { return patientAge; }
            set { SetProperty(ref patientAge, value); }
        }

        //条码
        private string patientLisBarCode;

        public string PatientLisBarCode
        {
            get { return patientLisBarCode; }
            set { SetProperty(ref patientLisBarCode, value); }
        }
        //条码
        private string patientBarCode;

        public string PatientBarCode
        {
            get { return patientBarCode; }
            set { SetProperty(ref patientBarCode, value); }
        }
        //编号
        private string detectionNumber;

        public string DetectionNumber
        {
            get { return detectionNumber; }
            set { SetProperty(ref detectionNumber, value); }
        }
        //出生日期
        private string patientBirthday;

        public string PatientBirthday
        {
            get { return patientBirthday; }
            set { SetProperty(ref patientBirthday, value); }
        }
        //医生
        private string doctor;

        public string Doctor
        {
            get { return doctor; }
            set { SetProperty(ref doctor, value); }
        }
        //送检日期
        private string inspectDate;

        public string InspectDate
        {
            get { return inspectDate; }
            set { SetProperty(ref inspectDate, value); }
        }
        //串口名
        private string[] serialPorts;

        public string[] SerialPorts
        {
            get { return serialPorts; }
            set { SetProperty(ref serialPorts, value); }
        }
        //连接是否打开
        private bool isOpen;

        public bool IsOpen
        {
            get { return isOpen; }
            set { SetProperty(ref isOpen, value); }
        }
        //所有连接模式
        private List<ConnectMode> connectModes;
        public List<ConnectMode> ConnectModes
        {
            get { return connectModes; }
            set { SetProperty(ref connectModes, value); }
        }
        //当前连接模式
        private int selectConnectIndex = 0;
        public int SelectConnectIndex
        {
            get { return selectConnectIndex; }
            set
            {
                SetProperty(ref selectConnectIndex, value);
                ShowSerialPort = value == 0 ? Visibility.Visible : Visibility.Collapsed;
                ShowNetwork = value == 0 ? Visibility.Collapsed : Visibility.Visible;
            }
        }

        private Visibility showSerialPort;
        public Visibility ShowSerialPort
        {
            get { return showSerialPort; }
            set { SetProperty(ref showSerialPort, value); }
        }
        private Visibility showNetwork;
        public Visibility ShowNetwork
        {
            get { return showNetwork; }
            set { SetProperty(ref showNetwork, value); }
        }
        //串口连接 按钮文字
        private string serialPortBtnText;

        public string SerialPortBtnText
        {
            get { return serialPortBtnText; }
            set { SetProperty(ref serialPortBtnText, value); }
        }
        //网络连接 按钮文字
        private string networkBtnText;

        public string NetworkBtnText
        {
            get { return networkBtnText; }
            set { SetProperty(ref networkBtnText, value); }
        }
        //当前选择的串口
        private int selectSerialPortIndex;
        public int SelectSerialPortIndex
        {
            get { return selectSerialPortIndex; }
            set { SetProperty(ref selectSerialPortIndex, value); }
        }
        //当前的IP
        private string curIP;
        public string CurIP
        {
            get { return curIP; }
            set { SetProperty(ref curIP, value); }
        }
        //当前的Port
        private string curPort;
        public string CurPort
        {
            get { return curPort; }
            set { SetProperty(ref curPort, value); }
        }
        //选择框是否可用
        private bool selectEnable;

        public bool SelectEnable
        {
            get { return selectEnable; }
            set { SetProperty(ref selectEnable, value); }
        }
        //当前的连接状态提示
        private string connectHint;
        public string ConnectHint
        {
            get { return connectHint; }
            set { SetProperty(ref connectHint, value); }
        }

        //当前的数量
        private string uploadCount;
        public string UploadCount
        {
            get { return uploadCount; }
            set { SetProperty(ref uploadCount, value); }
        }

        /// <summary>
        /// 列表
        /// </summary>
        private string[] genderList;

        public string[] GenderList
        {
            get { return genderList; }
            set { SetProperty(ref genderList, value); }
        }
        /// <summary>
        /// 连接状态的字体颜色
        /// </summary>
        private System.Windows.Media.Brush conenctHinColor;
        public System.Windows.Media.Brush ConenctHinColor { get => conenctHinColor; set => SetProperty(ref conenctHinColor, value); }
        ////当前的数据
        //public ObservableCollection<UploadModel> UploadModels { get; set; }

        public ObservableCollection<UploadModel> uploadModels;
        public ObservableCollection<UploadModel> UploadModels { get { return uploadModels; } set { SetProperty(ref uploadModels, value); } }

        //是否是微型手动
        private Visibility isManual;
        public Visibility IsManual
        {
            get => isManual; set => SetProperty(ref isManual, value);
        }
        //是微型的就不可编辑
        private bool isNotManual;
        public bool IsNotManual
        {
            get => isNotManual; set => SetProperty(ref isNotManual, value);
        }
        //是否是在数据同步
        bool isDataSync = false;
        //超时取消
        CancellationTokenSource cancelTokenSource;
        private Dialog hintDialog;
        //网络连接工具类
        NetworkClientUtil networkUtil;

        IEventAggregator iea;
        public DataGrid dg;
        /// <summary>
        /// 对话框token
        /// </summary>
        public static string DialogToken { get; set; } = "DialogContainerMain";
        /// <summary>
        /// 通知token
        /// </summary>
        public static string NTToken { get; set; } = "NotificationMain";

        public Brush MySuccessBrush;
        public Brush MyNoneBrush;
        /// <summary>
        /// 微型仪器模式下，是否得到回应
        /// </summary>
        private bool manualConnect = false;
        /// <summary>
        /// 是否需要恢复新建记录动作
        /// 
        /// 在微型仪器模式下，点击新建记录时，还有未检测的记录，导致上下位机编号不一致，需要先跳过未检测的记录，再跳过后再同步编号，然后再恢复新建记录的动作
        /// </summary>
        bool recoverNewRecord = false;

        DialogUtil dialogUtil;
        public MainWindowViewModel(MainWindowService mainWindowService, IEventAggregator iea)
        {
            dialogUtil = DialogUtil.getInstance(DialogToken);
            this.mainWindowService = mainWindowService;
            this.iea = iea;
            commandUpdateRecord = new DelegateCommand<Collection<Object>>(updateRecord);
            commandNewRecord = new DelegateCommand<Object[]>(newRecord2);
            commandConnectSerialPort = new DelegateCommand(connectSerialPort);
            commandGetPatientInfo = new DelegateCommand(getPatientInfo);
            commandConnectNetwork = new DelegateCommand(connectNetwork);
            commandShowSettings = new DelegateCommand(showSettings);
            commandOnloaded = new DelegateCommand(onLoaded);
            commandShowHis = new DelegateCommand(showHis);
            commandPrint = new DelegateCommand<Collection<Object>>(print);
            commandExportPdf = new DelegateCommand<Collection<Object>>(exportPdf);
            commandUpload = new DelegateCommand<Collection<Object>>(uploadResult);
            commandExportExcel = new DelegateCommand<Collection<Object>>(exportExcel);
            commandDataSync = new DelegateCommand(dataSync);
            commandClearText = new DelegateCommand(clearText);
            commandClickDetails = new DelegateCommand<UploadModel>(clickDetails);
            commandSkip = new DelegateCommand<Collection<Object>>(showSkipDialog);
            //commandPreviewKeyDown = new DelegateCommand(previewKeyDown);
            UploadModels = new ObservableCollection<UploadModel>();
            ConnectModes = new List<ConnectMode>();
            GenderList = new string[] { "男", "女", "不详" };
            ConnectModes.Add(new ConnectMode() { Name = "串口连接", Value = 0 });
            if (!Machine.isManual())
            {
                ConnectModes.Add(new ConnectMode() { Name = "网络连接", Value = 1 });
                IsManual = Visibility.Collapsed;
                IsNotManual = true;
            }
            else
            {
                IsNotManual = false;
                IsManual = Visibility.Visible;
            }
            iea.GetEvent<MyEvent>().Subscribe(OnEvent);

            ResourceDictionary dic = new ResourceDictionary();
            dic.Source = new Uri("/BrushDictionary.xaml", UriKind.Relative);
            MySuccessBrush = (Brush)dic["MySuccessBrush"];
            MyNoneBrush = (Brush)dic["MyTextHintBrush"];

            ConenctHinColor = MyNoneBrush;
        }

        
        /// <summary>
        /// 只能跳过最近一个数据
        /// </summary>
        /// <param name="ilists"></param>
        private void showSkipDialog(Collection<Object> ilists)
        {
            if (ilists.Count > 1)
            {
                showDialog("一次只能跳过一条记录");
                return;
            }
            List<UploadModel> ums = getSelectData(ilists);
            int index = -1;
            for (int i = 0; i < UploadModels.Count; i++)
            {
                if (index == -1)
                {
                    if (UploadModels[i].id == ums[0].id)
                    {
                        index = i;
                        break;
                    }
                }
            }
            for (int i = index+1; i< UploadModels.Count; i++)
            {
                if (UploadModels[i].detectionResult == null || UploadModels[i].detectionResult == "") {
                    showDialog("更早之前还有未跳过的记录");
                    return;
                }
            }
                dialogUtil.showTextDialog("确定要跳过吗？跳过后将不可检测这条记录！", "提示", "确定", () =>
            {
                closeDialog();
                skipNum(ilists);
            }, "取消", () => { closeDialog(); });
        }
        /// <summary>
        /// 微型仪器模式下
        /// 跳过
        /// </summary>
        private void skipNum(Collection<Object> ilists)
        {
            if (!Machine.isManual())
            {
                showDialog(msg: "非微型仪器");
                return;
            }
            if (!isManualConnect())
            {
                showDialog(msg: "请连接微型仪器后再操作！");
                return;
            }

            List<UploadModel> ums = getSelectData(ilists);
            if (ums == null || ums.Count <= 0)
            {
                showDialog(msg: "请选择数据");
                return;
            }
            int count = 0;
            for (int i = 0; i < ums.Count; i++)
            {
                UploadModel um = ums[i];
                if (um.detectionResult == null || um.detectionResult.Length <= 0)
                {
                    um.detectionResult = "跳过";
                    count++;

                    mainWindowService.UpdateUploadModel(um);
                }
                else if (um.detectionResult.Equals("跳过"))
                {
                    continue;
                }
            }
            SerialPortUtil.SkipNum(count);
        }

        private void OnEvent(Event ev)
        {
            switch (ev.what)
            {
                case (int)EventEnun.RefreshDetectionNum://编号更新
                    DetectionNumber = mainWindowService.getDetectionNum();
                    //SerialPortUtil.GetNO()
                    break;
                case (int)EventEnun.ExitApp://清空记录，需要重启
                    close();
                    App.Current.Shutdown();
                    break;

            }
        }

        /// <summary>
        /// 恢复连接
        /// </summary>
        private void recoverConnect()
        {
            int localMode = mainWindowService.getConnectMode();
            if (ConnectModes.Count == 1)
            {
                SelectConnectIndex = 0;
            }
            else
            {
                SelectConnectIndex = mainWindowService.getConnectMode();
            }
            if (localMode == 0)
            {
                //恢复串口连接
                string cur = mainWindowService.getCurSerialPort();
                for (int i = 0; i < SerialPorts.Length; i++)
                {
                    if (SerialPorts[i].Contains(cur))
                    {
                        SelectSerialPortIndex = i;
                        startConnectSerialPort();
                        return;
                    }
                }
            }
            else
            {
                startNetworkConnect();
            }
        }

        /// <summary>
        /// 手动上传数据
        /// </summary>
        /// <param name="ilists"></param>
        private void uploadResult(Collection<object> ilists)
        {
            if (!UploadSqlHelper.getConfig().is_open)
            {
                showDialog(msg: "未开启结果上传功能");
                return;
            }
            List<UploadModel> ums = getSelectData(ilists);
            if (ums == null || ums.Count <= 0)
            {
                showDialog(msg: "请选择数据上传");
                return;
            }

            ums.ForEach(um =>
            {
                uploadResult(um);
            });
        }
        /// <summary>
        /// 上传数据
        /// 一、upload_type==0 数据库上传
        /// 1、is_cover==true 当条码相同时覆盖上传
        /// 1、is_cover==false 直接添加一条新记录
        /// 
        /// 二、upload_type==1 串口上传
        /// 直接上传到输出的串口
        /// </summary>
        /// <param name="um"></param>
        private void uploadResult(UploadModel um)
        {
            UploadUtil.getInstance().upload(um, () => { showInfo("上传成功"); um.isUpload = true; mainWindowService.UpdateUploadModel(um); }, () => { showWarning("上传失败"); });
        }


        private void showInfo(string str)
        {
            Growl.Info($"{str}", NTToken);
        }

        private void showWarning(string str)
        {
            Growl.Warning($"{str}", NTToken);
        }
        
        /// <summary>
        /// 当窗口加载完毕
        /// </summary>
        public void onLoaded()
        {
          
            initData();
            
        }
        /// <summary>
        /// 初始化数据
        /// </summary>
        private void initData()
        {
            updateManualNum();
            SelectEnable = true;
            updateCount();
            NetworkBtnText = "建立连接";
            SerialPortBtnText = "打开串口";
            ConnectHint = "等待连接";
            SelectConnectIndex = 0;
            CurIP = mainWindowService.getNetworkIp();
            CurPort = mainWindowService.getNetworkPort();
            DetectionNumber = mainWindowService.getDetectionNum();
            updateSerialPorts();
            if (SerialPorts != null && SerialPorts.Length > 0)
            {
                SelectSerialPortIndex = 0;
            }
            Title = $"{Machine.getCurName()}数据管理系统 (V{System.Windows.Application.ResourceAssembly.GetName().Version.ToString()})";

             Task.Run(() => {
                 List<UploadModel> temps = mainWindowService.GetTodayData();
                 App.Current.Dispatcher.BeginInvoke(new Action(() => {
                     UploadModels.AddRange(temps);
                     updateCount();
                 }));
             });
                    
            PatientSqlHelper.getInstance();
            //初始化上传
            UploadUtil.getInstance().init();
            if (mainWindowService.getAutoConnect())
            {
                //恢复串口|网口连接
                recoverConnect();
            }
            //test();
        }

        private void test()
        {
            for (int i = 0; i < 5; i++) { 
               UploadModel model = new UploadModel();
                model.concentration = "23";
                model.t = "111.2";
                model.c = "11.12";
                model.dr = "1";
                model.detectionNum = $"{i}";
                model.detectionResult = "阴性";
                model.createTime = ToolUtils.DateTimeToTimestamp(DateTime.Now).ToString();
                model.detectionTime = ToolUtils.DateTimeToTimestamp(DateTime.Now).ToString();
                UploadModel.ProjectModel pm = new UploadModel.ProjectModel();
                pm.id = i;
                pm.ljz = "100";
                pm.projectName = "血红蛋白";
                pm.code = "FOB2";
                pm.concentrateUnit = "fd";
                model.project = pm;

                addRecord(model,false);
            }
        }

        /// <summary>
        /// 微型仪器编号每天自动清零
        /// </summary>
        private void updateManualNum()
        {
            var lastTime = mainWindowService.getLastUpdateTime();
            
            var curTime = ToolUtils.DateTimeToTimestamp(DateTime.Today);
            var oneDay = (60L * 1000 * 60 * 24);
            if (curTime >= lastTime + oneDay) {//过了一天
                SystemGlobal.commonConfig.lastUpdateTime = curTime;
                ToolUtils.saveCommonConfig();
                Console.WriteLine($"更新了编号");
            }
            Console.WriteLine($"lastTime={lastTime} curTime={curTime} oneDay={oneDay}");

        }

        /// <summary>
        /// 获取患者信息
        /// </summary>
        private void getPatientInfo()
        {

            if (SystemGlobal.patienInfoConfig.is_open)
            { //开启了信息匹配
                PatientInfo pi = null;
                //if (ExternalSqlHelper.getConfig().isMatchNum)//按编号获取
                //{
                //    if (string.IsNullOrEmpty(DetectionNumber))
                //    {
                //        return;
                //    }
                //    pi = mainWindowService.GetPatientInfoByNumber(DetectionNumber);
                //}
                //else
                //{
                //按条码获取
                if (string.IsNullOrEmpty(PatientLisBarCode))
                {
                    showDialog(msg: "请输入条码");
                    return;
                }
                Task<PatientInfo> taskPi = mainWindowService.GetPatientInfoByQRCode(PatientLisBarCode);
                if (taskPi == null)
                {
                    showDialog(msg: "未查找到信息");
                    return;
                }
                else
                {
                    var awaiter = taskPi.ConfigureAwait(false).GetAwaiter();
                    awaiter.OnCompleted(() =>
                    {
                        try
                        {
                            //如果task发生异常，这里会抛出
                            pi = awaiter.GetResult();
                            Log.info($"pi={pi}");
                            if (pi == null)
                            {
                                showDialog(msg: "未查找到信息");
                                return;
                            }
                            PatientName = pi.patient_name;
                            PatientGender = pi.patient_gender;
                            PatientAge = pi.patient_age;
                        }
                        catch (Exception ex)
                        {
                            showDialog(msg: $"{ex.Message}");
                        }
                    });
                }
            }

        }

        private void selectChange()
        {
            if (SelectItem != null)
            {
                if (SelectItem.patient != null)
                {
                    PatientName = SelectItem.patient.patientName;
                    PatientAge = SelectItem.patient.patientAge;
                    PatientGender = SelectItem.patient.patientSex;
                    PatientBarCode = SelectItem.patient.patientNum;
                }
                else
                {
                    PatientName = "";
                    PatientAge = "";
                    PatientGender = "";
                }
                PatientBirthday = SelectItem.patienBirthday;
                PatientLisBarCode = SelectItem.lisBarcode;
                //DetectionNumber = SelectItem.detectionNum;
            }
            else
            {
                PatientName = "";
                PatientAge = "";
                PatientGender = "";
                PatientBirthday = "";
                PatientBarCode = "";
                PatientLisBarCode = "";
                //DetectionNumber = "";
            }
        }
        /// <summary>
        /// 点击 连接网络或者断开网络
        /// </summary>
        private void connectNetwork()
        {
            if (isOpen)
            {
                closeNetworkConnect();
            }
            else
            {
                startNetworkConnect();
            }
        }

        /// <summary>
        /// 开始网络连接
        /// </summary>
        private void startNetworkConnect()
        {
            if (!NetworkClientUtil.isIp(CurIP))
            {
                showDialog(msg: "请输入正确的ip地址，如192.168.0.100");
                return;
            }
            if (!NetworkClientUtil.isPort(CurPort))
            {
                showDialog(msg: "请输入正确的Port，详见仪器端设置");
                return;
            }
            if (networkUtil == null)
            {
                networkUtil = new NetworkClientUtil();
            }
            networkUtil.connect(CurIP, CurPort, this);
            SelectEnable = false;
            NetworkBtnText = "正在连接";
            mainWindowService.setConnectMode(1);
        }
        /// <summary>
        /// 断开网络连接
        /// </summary>
        private void closeNetworkConnect()
        {
            NetworkBtnText = "正在断开连接";

            if (networkUtil != null)
            {
                networkUtil.close();
            }
        }
        /// <summary>
        /// 当窗口关闭时调用
        /// </summary>
        public void close()
        {

            if (SerialPortUtil.getInstance() != null)
            {
                SerialPortUtil.getInstance().close();
            }
            if (networkUtil != null)
            {
                networkUtil.close();
            }
        }

        /// <summary>
        /// 查看详情
        /// </summary>
        /// <param name="model"></param>
        private void clickDetails(UploadModel model)
        {
            Log.info("ClickDetails model=" + model);
            //没有图像先获取一下
            if (model.points == null || model.points.Length <= 1)
            {
                model = mainWindowService.queryUploadModelPoint(model);
            }

            if (model != null)
            {
                DetailsDialogViewModel ddvv = new DetailsDialogViewModel();

                DetailsDialog dd = new DetailsDialog();
                dd.DataContext = ddvv;

                Dialog detailsDialog = Dialog.Show(dd, DialogToken);
                ddvv.closeAction = new Action(() => { detailsDialog.Close(); });

                ddvv.UploadModel = model;
                ddvv.refreshChart();
            }
        }

        private string[] getSerialPorts()
        {
            return mainWindowService.getSerialPorts();
        }

        public void updateSerialPorts()
        {
            iea.GetEvent<MyEvent>().Publish(Event.Simple((int)EventEnun.RefreshSerialPort));

            SerialPorts = getSerialPorts();
        }

        private void clearText()
        {
            PatientBirthday = "";
            PatientName = "";
            PatientGender = "";
            PatientAge = "";
            PatientBarCode = "";
            PatientLisBarCode = "";
        }
        /// <summary>
        /// 数据同步
        /// </summary>
        private void dataSync()
        {
            if (!isConnectOpen())
            {
                showDialog(msg: "请先打开串口");
                return;
            }
            if (!isManualConnect())
            {
                showDialog(msg: "请连接微型仪器后再操作！");
                return;
            }
            ShowDataSyncEditDialog();
        }

        bool isConnectOpen()
        {
            if (!isOpen && SerialPortUtil.getInstance() == null || !SerialPortUtil.getInstance().isOpen)
            {
                return false;
            }
            return true;
        }
        string dataSyncNumber = "";
        private void ShowDataSyncEditDialog()
        {
            DataSyncDialog dataSyncDialog = new DataSyncDialog();
            hintDialog = dialogUtil.showDialog(dataSyncDialog, DialogToken);
            hintDialog.DataContext = new DataSyncEditDialogViewModel(delegate (String number)
            {
                dataSyncNumber = number;
                closeHintDialog();
                DataSync();
                showDialog(msg: "正在同步，请稍后……");
            });
        }
        private void DataSync()
        {

            //先获取仪器id
            isDataSync = true;
            //          ShowHintDialog();
            SerialPortUtil.GetRecord(dataSyncNumber);

            //Task.Factory.StartNew(new Action(delegate ()
            //{ 
            //    Thread.Sleep(6000);
            //    if (!cancelTokenSource.IsCancellationRequested)
            //    {
            //        closeHintDialog();
            //        isDataSync = false;
            //        MessageBox.Show("同步失败");
            //    }
            //}), cancelTokenSource.Token);

        }
        /// <summary>
        /// 导出pdf报告
        /// </summary>
        /// <param name="ilists"></param>
        private void exportPdf(Collection<Object> ilists)
        {
            List<UploadModel> ums = getSelectData(ilists);
            if (ums == null || ums.Count <= 0)
            {
                showDialog(msg: "请选择数据进行导出");
                return;
            }
            //App.Current.Dispatcher.BeginInvoke(new Action(() => { 
            for (int i = 0; i < ums.Count; i++)
            {
                UploadModel temp = mainWindowService.queryUploadModelPoint(ums[i]);
                ReportUtil.saveReport(temp, () => { showInfo("导出成功"); }, () => { showWarning("导出失败"); });
            }
            //}));

        }
        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="ilists"></param>
        private void exportExcel(Collection<Object> ilists)
        {
            List<UploadModel> ums = UploadModels.ToList();
            if (ums == null || ums.Count <= 0)
            {
                showDialog(msg: "请选择数据导出");
                return;
            }
            System.Windows.Forms.SaveFileDialog dialog = new System.Windows.Forms.SaveFileDialog();  //选择文件夹

            dialog.Filter = "excel|*.xls|excel|*.xlsx";
            //dialog.Filter = "excel|*.xlsx";
            dialog.RestoreDirectory = true;

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string file = dialog.FileName.ToString();

                Log.info("保存的路径" + file);
                //MessageBox.Show(file);
                bool success = ExportExcel.exportExcel(ums.ToArray(), file);
                if (success)
                {
                    showInfo("导出成功");
                }
                else
                {
                    showWarning("导出失败");
                }
            }
        }
        /// <summary>
        /// 打印数据
        /// </summary>
        /// <param name="ilists"></param>
        private void print(Collection<Object> ilists)
        {

            List<UploadModel> ums = getSelectData(ilists);
            if (ums == null || ums.Count <= 0)
            {
                showDialog(msg: "请选择数据进行打印");
                return;
            }

            foreach (var item in ums)
            {
                UploadModel model = mainWindowService.queryUploadModelPoint(item);
                ReportUtil.printReport(model, () => { showInfo("打印成功"); }, () => { showWarning("打印失败"); });
            }

        }
        /// <summary>
        /// 显示历史数据
        /// </summary>
        private void showHis()
        {
            HistoryWindow his = new HistoryWindow();
            his.Show();
        }
        /// <summary>
        /// 显示设置
        /// </summary>
        private void showSettings()
        {
            SettingsWindow settings = new SettingsWindow();
            settings.Show();
        }

        //点击开始连接或断开连接
        private void connectSerialPort()
        {
            SelectEnable = false;
            if (!IsOpen)
            {
                startConnectSerialPort();
            }
            else
            {
                closeConnectSerialPort();
            }
        }
        public void closeConnectSerialPort()
        {
            if (SerialPortUtil.getInstance() != null)
            {
                SerialPortUtil.getInstance().close();
            }
        }

        private void startConnectSerialPort()
        {
            if (SerialPorts == null || SerialPorts.Length <= 0 || SelectSerialPortIndex < 0 || SelectSerialPortIndex >= SerialPorts.Length)
            {
                SelectEnable = true;
                showDialog(msg: "没有选择串口");
               return;
            }
            
            SerialPortUtil.init(SerialPorts[SelectSerialPortIndex], this);
           
            SerialPortUtil.getInstance().onSerialPortNewData = this;

            if (Machine.isManual())
            {
                SerialPortUtil.getInstance().addOnSerialPortNewData2(this);
            }
          
        }

        public bool isManualConnect()
        {
            if (!Machine.isManual())
            {
                return false;
            }
            return (manualConnect && isConnectOpen());
        }

        private void newRecord2(object[] obj)
        {
            if (Machine.isManual())
            {
                if (string.IsNullOrEmpty(PatientLisBarCode) && string.IsNullOrEmpty(PatientBarCode)
                  && string.IsNullOrEmpty(PatientAge) && string.IsNullOrEmpty(PatientGender)
                  && string.IsNullOrEmpty(PatientName) && string.IsNullOrEmpty(Doctor))
                {
                    showDialog(msg: "未填写检测信息，确认新建空白记录？", title: "提示", "确定新建", 
                        () => {
                            newRecord(obj); }, 
                        "取消", () => { closeDialog(); });
                    return;
                }
            }
            newRecord(obj);
        }
        /// <summary>
        /// 新建记录
        /// </summary>
        /// <param name="obj"></param>
        private void newRecord(object[] widgets)
        {
            if (Machine.isManual())
            {
                if (!isManualConnect())
                {
                    showDialog(msg: "请连接微型仪器后再操作！");
                    return;
                }
            }
            if (string.IsNullOrEmpty(PatientLisBarCode) && string.IsNullOrEmpty(DetectionNumber))
            {
                showDialog(msg: "请输入条码或编号");
                return;
            }

            UploadModel.PatientModel pmp = new UploadModel.PatientModel()
            {
                patientName = PatientName,
                patientAge = PatientAge,
                patientSex = PatientGender,
                patientNum = PatientBarCode,
            };
            UploadModel um = new UploadModel()
            {
                patient = pmp,
                doctor = Doctor,
                lisBarcode = PatientLisBarCode,
                detectionNum = DetectionNumber,
                createTime = ToolUtils.DateTimeToTimestamp(DateTime.Now).ToString(),
            };


            if (Machine.isManual())
            {
                UploadModel temp = mainWindowService.GetUploadModelByNumber(DetectionNumber,null);
                if (temp != null)
                {
                    dialogUtil.showTextDialog("该编号已经存在记录，是否跳过所有未检测的记录？", "提示", "确定", () =>
                    {
                        closeDialog();
                        List<UploadModel> temps = UploadModels.TakeWhile(it => string.IsNullOrEmpty(it.detectionResult)).ToList();
                        App.Current.Dispatcher.Invoke(() =>
                        {
                            Collection<object> collection = new Collection<object>();
                            temps.ForEach(ti => collection.Add(ti));
                            string oldNum;
                            if (temps != null && temps.Count > 0)
                            {
                                //微型仪器模式下，如下操作，会走这里
                                //打开串口-》新建记录-》新建记录-》关闭串口-》打开串口-》新建记录
                                //此时，需要先跳过未检测的记录，然后根据最新一条未检测记录的编号+1新建一条记录
                                recoverNewRecord = true;
                                skipNum(collection);
                                oldNum = temps.First().detectionNum;
                                DetectionNumber = (long.Parse(oldNum) + 1) + "";
                                mainWindowService.getDetectionNumInc(DetectionNumber);
                                showDialog("请等待！");
                            }
                            else
                            {
                                //微型仪器模式下，如下操作，会走这里
                                //打开串口-》新建记录-》新建记录-》关闭串口-》打开串口-》在仪器上检测两条记录-》新建记录
                                //此时，需要根据编号最大的检测记录的编号+1新建一条记录
                                oldNum = UploadModels.Max((it) => long.Parse(it.detectionNum)).ToString();
                                DetectionNumber = (long.Parse(oldNum) + 1) + "";
                                mainWindowService.getDetectionNumInc(DetectionNumber);
                                newRecord(null);
                            }
                        });
                    }, "返回", () => { closeDialog(); });
                    return;
                }
            }
            DetectionNumber = mainWindowService.getDetectionNumInc(DetectionNumber);
            DetectionNumber = mainWindowService.getDetectionNum();
            this.addRecord(um, false);
            clearText();
            Log.info($"updateRecord 点击新建：{um}");
            if (widgets != null)
            {
                if (widgets.Length == 2)
                {
                    System.Windows.Controls.TextBox tbLis = widgets[0] as System.Windows.Controls.TextBox;
                    System.Windows.Controls.TextBox tbBarCode = widgets[1] as System.Windows.Controls.TextBox;
                    //Log.info($"tbLis={tbLis} tbBarCode={tbBarCode}");
                    if (SystemGlobal.commonConfig.FocLis)
                    {
                        tbLis.Focus();
                    }
                    else
                    {
                        tbBarCode.Focus();
                    }
                }
            }
            closeDialog();
        }

        private void scrollLast()
        {
            if (dg != null)
            {
                if (dg.Items.Count > 0)
                {
                    dg.ScrollIntoView(dg.Items[0]);
                }
            }
        }

        /// <summary>
        /// 添加或更新记录
        /// 一、开启了信息匹配功能，更新信息
        /// 
        ///
        /// 二、未开启信息匹配功能，添加信息
        /// </summary>
        /// <param name="um"></param>
        private void addOrUpdateRecord(UploadModel um)
        {
            updateRecord(um);
        }
        /// <summary>
        /// 更新记录
        /// 
        /// 1、先通过条件找到记录，查看是否有记录。
        /// 2、
        /// ①如果有，先更新记录，如果失败，再添加记录
        /// ②如果没有，直接添加记录
        /// </summary>
        /// <param name="um">从仪器接收的记录</param>
        private void updateRecord(UploadModel um)
        {
            UploadModel oldUm = null;

            bool barcodeMatch = SystemGlobal.patienInfoConfig.barcode_match;
            //根据条件查找记录
            string number, qrcode;

            oldUm = getAddedUploadModel(um, out number, out qrcode,null);



            if (oldUm == null)//如果没有，直接添加记录
            {
                if (Machine.isManual()) { //微型仪器使用自己的编号，不管下位机传来的，因为下位机传来的不能关机
                    um.lisBarcode = mainWindowService.manualNumInc()+"";
                }
                addRecord(um, true);
                if (Machine.isManual())
                {//微型仪器需要流水号+1

                    DetectionNumber = (long.Parse(DetectionNumber) + 1) + "";
                    mainWindowService.setDetectionNum(DetectionNumber);
                }
            }
            else
            {//如果有，先更新，更新失败再添加记录
                if (oldUm.detectionTime!=null && !oldUm.detectionTime.IsNullOrEmpty())
                {//如果查找的记录没有检测时间说明是新建的空记录直接覆盖
                        UploadModel um2 =getAddedUploadModel(um, out number, out qrcode, um.detectionTime);
                        if (um2==null)
                    { //其他条件一样，但检测时间不一样,说明是不同记录，添加记录
                        addRecord(um, true);
                        return;
                    
                    }
                }
                //检测时间和其他条件都一样,说明是相同记录，更新记录
                if (um.points != null && um.points.Length > 0)
                {
                    UploadModel.Point up = new UploadModel.Point(um.points);
                    int pointId = SqlHelper.getInstance().Add(up);
                    um.pointsId = pointId;
                }
                if (um.project != null)
                {
                    int projectId = SqlHelper.getInstance().Add(um.project);
                    um.projectId = projectId;
                }
                if (Machine.isManual())
                { //微型仪器使用自己的编号，不管下位机传来的，因为下位机传来的不能关机
                    um.lisBarcode = mainWindowService.manualNumInc() + "";
                }
                um.id = oldUm.id;
                um.patient = oldUm.patient;
                um.patientId = oldUm.patientId;
                um.doctor = oldUm.doctor;
                //um.lisBarcode = oldUm.lisBarcode;
                um.createTime = oldUm.createTime;
                bool success = mainWindowService.UpdateUploadModel(um);
                Log.info("updateRecord success=" + success);
                if (!success)
                {
                    addRecord(um, true);
                    Log.info($"updateRecord 更新失败，添加记录 success={success}  oldUm={oldUm} um={um}");
                }
                else
                {
                    UploadModel newUm = null;
                    if (SystemGlobal.patienInfoConfig.IsMatchNum | Machine.isManual())
                    {
                        newUm = mainWindowService.GetUploadModelByNumber(number, null);
                    }
                    else
                    {
                        newUm = mainWindowService.GetUploadModelByQRCode(qrcode, barcodeMatch, null);
                    }
                    //更新后的自动打印，上传，保存等
                    addOrUpdateRecordAfter(newUm);
                    foreach (var item in UploadModels)
                    {
                        if (item.id == newUm.id)
                        {
                            item.t = newUm.t;
                            item.c = newUm.c;
                            item.dr = newUm.dr;
                            item.t2 = newUm.t2;
                            item.c2 = newUm.c2;
                            item.dr2 = newUm.dr2;
                            item.concentration = newUm.concentration;
                            item.concentration2 = newUm.concentration2;
                            item.detectionResult = newUm.detectionResult;
                            item.detectionTime = newUm.detectionTime;
                            item.createTime = newUm.createTime;
                            //item.lisBarcode = newUm.lisBarcode;
                            item.pointsId = newUm.pointsId;
                            item.projectId = newUm.projectId;
                            item.project = newUm.project;
                            Log.info("updateRecord 更新成功" + " oldUm=" + oldUm + " newUm=" + newUm);
                        }
                    }
                }
            }
        }


        /// <summary>
        /// 根据条件去本地数据库查找已经添加的个人信息
        /// </summary>
        /// <param name="um"></param>
        /// <param name="number"></param>
        /// <param name="qrcode"></param>
        /// <param name="detectionTime"></param>
        /// <returns></returns>
        private UploadModel getAddedUploadModel(UploadModel um, out string number, out string qrcode,string detectionTime)
        {
            bool barcodeMatch = SystemGlobal.patienInfoConfig.barcode_match;
            UploadModel oldUm = null;
            number = "";
            qrcode = "";
            if (SystemGlobal.patienInfoConfig.IsMatchNum || Machine.isManual())
            {
                if (!string.IsNullOrEmpty(um.detectionNum))
                {
                    number = um.detectionNum;
                }
                oldUm = mainWindowService.GetUploadModelByNumber(number,detectionTime);
            }
            else
            {
                qrcode = "";
                if (um.patient != null && !string.IsNullOrEmpty(um.patient.patientNum))
                {
                    qrcode = um.patient.patientNum;
                }
                oldUm = mainWindowService.GetUploadModelByQRCode(qrcode, barcodeMatch, detectionTime);
            }

            return oldUm;
        }

        /// <summary>
        /// 更新记录
        /// </summary>
        /// <param name="ilists"></param>
        private void updateRecord(Collection<Object> ilists)
        {
            List<UploadModel> ums = getSelectData(ilists);
            if (ums == null || ums.Count <= 0)
            {
                return;
            }
            if (ums.Count > 0)
            {
                mainWindowService.update(ref ums, PatientName, PatientAge, PatientGender, PatientBarCode, PatientLisBarCode, doctor);
            }
            ums.ForEach((um) =>
            {
                addOrUpdateRecordAfter(um);
            });
            Log.info($"updateRecord 点击保存：{ums}");
        }

        private List<UploadModel> getSelectData(Collection<Object> ilists)
        {
            if (ilists == null || ilists.Count <= 0)
            {
                return new List<UploadModel>();
            }
            return ilists.Cast<UploadModel>().ToList();
        }

        /// <summary>
        /// 添加记录
        /// afterExec == true
        /// 添加记录之后，还需要处理后续的上传，打印，导出等
        /// afterExec == false
        /// 不处理
        /// </summary>
        /// <param name="um"></param>
        /// <param name="afterExec">添加记录之后，还需要处理后续的上传，打印，导出等</param>
        private void addRecord(UploadModel um, bool afterExec = true)
        {
            //Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action<UploadModel>((x) => { UploadModels.Insert(0, x); }), um);

            UploadModels.Insert(0, um);
            //List<UploadModel> temps = UploadModels.OrderByDescending((it) => long.Parse(it.detectionNum)).ToList<UploadModel>();
            //UploadModels.Clear();
            //UploadModels.AddRange(temps);
            updateCount();
            um.createTime = ToolUtils.DateTimeToTimestamp(DateTime.Now).ToString();
            mainWindowService.addNewRecordToSql(um);
           
            if (afterExec)
            {
                addOrUpdateRecordAfter(um);
            }
            scrollLast();
        }
        private void updateCount()
        {
            //UploadCount = $"当前数量:{UploadModels.Count}";
            UploadCount = $"{UploadModels.Count}";
            Log.info($"updateCount={UploadModels.Count}");
        }
        /// <summary>
        /// 添加或更新结果后的打印，导出，上传之类
        /// </summary>
        /// <param name="um"></param>
        private void addOrUpdateRecordAfter(UploadModel um)
        {
            //上传
            if (SystemGlobal.uploadConfig.is_open && SystemGlobal.uploadConfig.is_auto)
            {
                uploadResult(um);
            }

            //打印 导出
            ReportUtil.autoPrintReport(um);
        }

        //串口连接状态改变
        public void onSerialPortStateChange(bool isOpen)
        {
            Log.info($"onSerialPortStateChange isOpen={isOpen}");
            if (isOpen)
            {
               
                if (Machine.isManual())
                {
                    //如果是手动仪器，需要同步编号后才能进行操作
                    this.IsOpen = isOpen;
                    getMachineNO();
                    showDialog(msg: "正在同步编号，请稍后……");
                    SelectEnable = false;
                    SerialPortBtnText = "关闭串口";
                    ConnectHint = "串口已打开";
                    ConenctHinColor = MySuccessBrush;
                }
                else
                {
                    //保存连接的串口，下次打开应用自动连接
                    if (SelectSerialPortIndex < SerialPorts.Length)
                    {
                        mainWindowService.setConnectMode(0);
                        mainWindowService.setCurSerialPort(SerialPorts[SelectSerialPortIndex]);
                    }
                    this.IsOpen = isOpen;
                    SelectEnable = false;
                    SerialPortBtnText = "关闭串口";
                    ConnectHint = "串口已打开";
                    ConenctHinColor = MySuccessBrush;
                }
            }
            else
            {
                manualConnect = false;
                this.IsOpen = isOpen;
                SelectEnable = true;
                SerialPortBtnText = "打开串口";
                ConnectHint = "串口已断开";
                ConenctHinColor = MyNoneBrush;
              
            }

        }

        private void getMachineNO()
        {
            manualConnect = false;
            SerialPortUtil.GetNO();
            cancelTokenSource = new CancellationTokenSource();

            Task.Factory.StartNew(new Action(delegate ()
            {
                Thread.Sleep(3000);
                if (!cancelTokenSource.IsCancellationRequested)
                {
                    closeConnectSerialPort();
                    showDialog(msg: "连接失败，未检测到微型仪器，请重新插拔串口线或选择正确的串口后重试");
                }
            }), cancelTokenSource.Token);

        }

        //全，半自动使用，只接收一种数据
        public void onNewDataForSerialPort(string data)
        {
            long id = 0;
            onNewData(data, ref id);
        }
        public bool onNewData(string data, ref long id)
        {
            Log.info("onNewData=" + data);

            UploadModel um = null;
            try
            {
                um = JsonConvert.DeserializeObject<UploadModel>(data);
                id = 0;
                if (um != null)
                {
                    id = um.id;
                }
                App.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    addOrUpdateRecord(um);
                }));
                return true;
            }
            catch (Exception e)
            {
                Log.info("msg=" + e.Message);
            }
            return false;
        }
        //微型仪器使用，接收多种数据
        public void onNewDataForSerialPort2<T>(BaseModel<T> model, string code, string data)
        {
            App.Current.Dispatcher.BeginInvoke(new Action(delegate ()
            {
                switch (code)
                {
                    case SerialGlobal.SetGetTEMP:
                        break;
                    case SerialGlobal.GetID:
                        BaseModel<GetIDModel> getIDModel = JsonConvert.DeserializeObject<BaseModel<GetIDModel>>(data);
                        readdataGetIDModel(getIDModel);
                        break;
                    case SerialGlobal.EmptyRecord:
                        break;
                    case SerialGlobal.GetRecord:
                        BaseModel<UploadModel> getRecordModel = JsonConvert.DeserializeObject<BaseModel<UploadModel>>(data);
                        readdataGetRecordModel(getRecordModel);
                        break;
                    case SerialGlobal.SetTime:
                        break;
                    case SerialGlobal.SetTimeLength:
                        break;
                    case SerialGlobal.GetNO:
                        BaseModel<GetNOModel> getNOModel = JsonConvert.DeserializeObject<BaseModel<GetNOModel>>(data);
                        readdataGetNOModel(getNOModel);
                        break;
                    case SerialGlobal.SkipNum:
                        BaseModel<SkipNumModel> skipNumModel = JsonConvert.DeserializeObject<BaseModel<SkipNumModel>>(data);
                        readdataSkipNumModel(skipNumModel);
                        break;
                    default:
                        break;
                }
            }));
        }
        /// <summary>
        /// 接收跳过成功
        /// </summary>
        /// <param name="skipNumModel"></param>
        private void readdataSkipNumModel(BaseModel<SkipNumModel> skipNumModel)
        {
            SerialPortUtil.GetNO();
        }

        /// <summary>
        /// 收到获取流水号成功
        /// </summary>
        /// <param name="getNOModel"></param>
        private void readdataGetNOModel(BaseModel<GetNOModel> getNOModel)
        {
            //保存连接的串口，下次打开应用自动连接
            if (SelectSerialPortIndex < SerialPorts.Length)
            {
                mainWindowService.setConnectMode(0);
                mainWindowService.setCurSerialPort(SerialPorts[SelectSerialPortIndex]);
            }
            cancelTokenSource?.Cancel();
            if (getNOModel.data.no.Length > 0)
            {
                long num = long.Parse(getNOModel.data.no);
                if (num > 0)
                {
                    manualConnect = true;
                    DetectionNumber = getNOModel.data.no;
                    mainWindowService.setDetectionNum(DetectionNumber);
                    closeDialog();
                }
                else
                {
                    showDialog(msg: "检测到孵育器");
                }
            }
            else
            {
                showDialog(msg: "检测到孵育器");
            }
            App.Current.Dispatcher.Invoke(() =>
            {
                if (recoverNewRecord)
                {
                    recoverNewRecord = false;
                    newRecord(null);
                }
            });
        }

        //收到获取ID成功
        private void readdataGetIDModel(BaseModel<GetIDModel> getIDModel)
        {
            SystemGlobal.machineId = getIDModel.data.id;
            //if (isDataSync)
            //{
            //    int lastId = SqlHelper.getInstance().GetMachineId(SystemGlobal.machineId);
            //    SerialPortUtil.GetRecord(--lastId, 0);
            //}
        }

        //收到检测数据
        private void readdataGetRecordModel(BaseModel<UploadModel> getRecordModel)
        {
            if (getRecordModel == null)
            {
                return;
            }

            Log.info($"readdataGetRecordModel getRecordModel={getRecordModel.state} {isDataSync}");
            if (isDataSync)
            {
                cancelTokenSource?.Cancel(true);
                if (getRecordModel.state == 5)//同步结束
                {
                    isDataSync = false;
                    //closeHintDialog();
                    showDialog(msg: "数据同步完成");
                    SerialPortUtil.GetNO();
                    addOrUpdateRecord(getRecordModel.data);
                }
                else if (getRecordModel.state == 2 || getRecordModel.state == 3)
                {
                    isDataSync = false;
                    //closeHintDialog();
                    showDialog(msg: "数据同步结束，没有需要同步的数据");
                    SerialPortUtil.GetNO();
                    return;
                }
                else
                {
                    addOrUpdateRecord(getRecordModel.data);
                }
            }
            else
            {
                addOrUpdateRecord(getRecordModel.data);
            }

        }

        public void showDialog(string msg = "")
        {
            dialogUtil.showTextDialog(msg: msg, title: "提示");
        }
        public void showDialog(string msg = "", string title = "", string confirmMsg = "确定", Action confirmAction = null
        , string closeMsg = null, Action closeAction=null)
        {
            dialogUtil.showTextDialog(msg: msg, title: title,confirmMsg:confirmMsg, confirmAction: confirmAction,closeMsg:closeMsg,closeAction:closeAction);
        }
        private void closeHintDialog()
        {
            App.Current.Dispatcher.BeginInvoke(new Action(() => dialogUtil.closeDialog(hintDialog)));
        }
        void closeDialog()
        {
            App.Current.Dispatcher.BeginInvoke(new Action(() => dialogUtil.closeTextDialog()));
        }
        /// <summary>
        /// 当网络连接时，收到数据调用
        /// </summary>
        /// <param name="data"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        bool NetworkClientUtil.OnNetWorkPortNewData.onNewDataForNetwork(string data, ref long id)
        {
            return onNewData(data, ref id);
        }
        /// <summary>
        /// 当网络连接打开时调用
        /// </summary>
        /// <param name="str"></param>
        void NetworkClientUtil.OnNetWorkPortNewData.onOpen(string str)
        {
            IsOpen = true;
            SelectEnable = false;
            NetworkBtnText = "断开连接";
            ConnectHint = "网络上传已连接";
            ConenctHinColor = MySuccessBrush;
            SaveNetworkConfig();
        }
        /// <summary>
        /// 保存网络连接配置信息 IP PORT
        /// </summary>
        private void SaveNetworkConfig()
        {
            mainWindowService.saveNetworkConfig(CurIP, CurPort);
        }
        /// <summary>
        /// 当网络连接关闭时调用
        /// </summary>
        /// <param name="str"></param>
        void NetworkClientUtil.OnNetWorkPortNewData.onClose(string str)
        {
            SelectEnable = true;
            IsOpen = false;
            NetworkBtnText = "建立连接";
            ConnectHint = "网络上传已断开";
            ConenctHinColor = MyNoneBrush;
        }
        /// <summary>
        /// 当网络连接连接错误时调用
        /// </summary>
        /// <param name="str"></param>
        void NetworkClientUtil.OnNetWorkPortNewData.onError(string str)
        {
            SelectEnable = true;
            IsOpen = false;
            NetworkBtnText = "建立连接";
            ConnectHint = "网络上传已断开";
            ConenctHinColor = MyNoneBrush;
        }

        public class ConnectMode
        {
            public string Name { get; set; }
            public int Value { get; set; }
        }

    }
}
