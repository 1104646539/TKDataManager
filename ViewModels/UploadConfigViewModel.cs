using HandyControl.Controls;
using HandyControl.Interactivity;
using Microsoft.Data.ConnectionUI;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using TKDataManager.config;
using TKDataManager.model;
using TKDataManager.Services;
using TKDataManager.sql;
using TKDataManager.util;
using TKDataManager.widget;

namespace TKDataManager.ViewModels
{
    internal class UploadConfigViewModel : BindableBase
    {

        public DelegateCommand CommandSaveConfig { get; set; }
        public DelegateCommand CommandConfigSetting { get; set; }
        /// <summary>
        /// 是否开启上传
        /// </summary>
        private bool isOpen;
        public bool IsOpen
        {
            get { return isOpen; }
            set { SetProperty(ref isOpen,value); }
        }
        /// <summary>
        /// 是否自动上传
        /// </summary>
        private bool isAuto;

        public bool IsAuto
        {
            get { return isAuto; }
            set { SetProperty(ref isAuto, value); }
        }

        /// <summary>
        /// 数据库连接类型 
        /// 0 Mysql
        /// 1 SqlServer
        /// 3 Oracle
        /// </summary>
        private int dbType = 0;

        public int DBType
        {
            get { return dbType; }
            set { 
                SetProperty(ref dbType, value);
                
                ShowParams = (dbType != 1 ? Visibility.Visible : Visibility.Hidden);
                if (dbType == ((int)DbType.MySql))
                {
                    ConenctParams = "Database=test;Data Source=127.0.0.1;User Id=root;Password=wangluo;pooling=false;CharSet=utf8;port=3306";
                }
                else if (dbType == ((int)DbType.Oracle))
                {
                    ConenctParams = "Data Source=localhost/orcl;User ID=sh;Password=wangluo;";
                }
                else {
                    ConenctParams = "";
                }
            }
        }
        /// <summary>
        /// 上传方式
        /// 0 数据库
        /// 1 串口
        /// </summary>
        public int uploadType;
        public int UploadType
        {
            get { return uploadType; }
            set
            {
                SetProperty(ref uploadType, value);

                if (uploadType == 0)
                {
                    ShowDBConfig = Visibility.Visible;
                    ShowTxtConfig = Visibility.Collapsed;
                }
                else
                {
                    ShowDBConfig = Visibility.Collapsed;
                    ShowTxtConfig = Visibility.Visible;
                }
            }
        }
        /// <summary>
        /// 连接参数
        /// </summary>
        private string connectParams;

        public string ConenctParams
        {
            get { return connectParams; }
            set { SetProperty(ref connectParams,value); }
        }
        /// <summary>
        /// 是否显示数据库的连接参数
        /// </summary>
        private Visibility showParams;

        public Visibility ShowParams
        {
            get { return showParams; }
            set { SetProperty(ref showParams, value); }
        }

        /// <summary>
        /// 是否显示数据库设置
        /// </summary>
        private Visibility showDBConfig = Visibility.Visible;

        public Visibility ShowDBConfig
        {
            get { return showDBConfig; }
            set { SetProperty(ref showDBConfig, value); }
        }
    
        /// <summary>
        /// 是否显示txt导出设置
        /// </summary>
        private Visibility showTxtConfig;

        public Visibility ShowTxtConfig
        {
            get { return showTxtConfig; }
            set { SetProperty(ref showTxtConfig, value); }
        }
        /// <summary>
        /// 条码相同时是否覆盖
        /// </summary>
        private bool isCover;

        public bool IsCover
        {
            get { return isCover; }
            set { SetProperty(ref isCover,value); }
        }


        /// <summary>
        /// sqlserver和oracle使用的连接参数
        /// </summary>
        //private string orderConfigParams { get; set; }
        private UploadConfig config;

        public UploadConfig Config
        {
            get { return config; }
            set { config = value; }
        }


        private bool isClose;

        public bool IsClose
        {
            get { return isClose; }
            set { SetProperty(ref isClose, value); }
        }
        /// <summary>
        /// 选择的串口名
        /// </summary>
        private string serialPortName;

        public string SerialPortName
        {
            get { return serialPortName; }
            set { SetProperty(ref serialPortName, value); }
        }

        /// <summary>
        /// 串口列表
        /// </summary>
        private string[] serialPorts;

        public string[] SerialPorts
        {
            get { return serialPorts; }
            set { SetProperty(ref serialPorts,value); }
        }
        /// <summary>
        /// 连接方式
        /// 0 直连
        /// 1 存储过程
        /// </summary>
        private int connectType;

        public int ConnectType
        {
            get { return connectType; }
            set { SetProperty(ref connectType, value); ShowSP = connectType == 1; }
        }
        /// <summary>
        /// 条码
        /// 0 医院
        /// 1 自带
        /// </summary>
        private int barcodeType;

        public int BarcodeType
        {
            get { return barcodeType; }
            set { SetProperty(ref barcodeType, value); }
        }
        /// <summary>
        /// txt导出文件的命名规则
        /// 0 条码
        /// 1 编号
        /// </summary>
        private int exportFileNameType;

        public int ExportFileNameType
        {
            get { return exportFileNameType; }
            set { SetProperty(ref exportFileNameType, value); }
        }
        /// <summary>
        /// 是否显示存储过程配置
        /// </summary>

        private bool showSP;
        public bool ShowSP
        {
            get { return showSP; }
            set { SetProperty(ref showSP, value); }
        }

        /// <summary>
        /// 导出txt路径
        /// </summary>
        private string exportTxtPath;

        public string ExportTxtPath
        {
            get { return exportTxtPath; }
            set { SetProperty(ref exportTxtPath, value); }
        }

        /// <summary>
        /// 选择保存的路径
        /// </summary>
        public DelegateCommand CommandSelectSavePath { get; set; }
        UploadConfigService uploadConfigService = null;

        public ObservableCollection<UploadConfig.Field> choosableFields;
        public ObservableCollection<UploadConfig.Field> ChoosableFields { get { return choosableFields; } set { SetProperty(ref choosableFields, value); } }

        public ObservableCollection<UploadConfig.Field> fixedFields;
        public ObservableCollection<UploadConfig.Field> FixedFields { get { return fixedFields; } set { SetProperty(ref fixedFields, value); } }
        IEventAggregator iea;
        DialogUtil dialogUtil;
        public UploadConfigViewModel(UploadConfigService uploadConfigService, IEventAggregator iea) {
            dialogUtil = DialogUtil.getInstance(SettingsWindowViewModel.DialogToken);

            this.uploadConfigService = uploadConfigService;
            this.iea = iea;
            CommandSaveConfig = new DelegateCommand(saveConfig);
            CommandConfigSetting = new DelegateCommand(configSetting);
            CommandSelectSavePath = new DelegateCommand(selectSavePath);
            Config = uploadConfigService.getLocalConfig();
            ChoosableFields = new ObservableCollection<UploadConfig.Field>(config.choosable_fields);
            FixedFields = new ObservableCollection<UploadConfig.Field>(config.fixed_fields);
            DBType = config.db_type;
            IsOpen = config.is_open;
            IsAuto = config.is_auto;
            UploadType = config.upload_type;
            ConnectType = config.connect_type;
            ExportTxtPath = config.exportTxtPath;
            IsCover = config.is_cover;
            ConenctParams = config.connect_params;
            ExportFileNameType = config.export_file_name_type;
            SerialPortName = config.serial_port_name;
            BarcodeType = config.barcode_type;
            updateSerialPorts();
            iea.GetEvent<MyEvent>().Subscribe(OnEvent);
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
                ExportTxtPath = file;
            }
        }
        private void OnEvent(Event obj)
        {
            switch (obj.what) {
                case (int)EventEnun.RefreshSerialPort:
                    updateSerialPorts();
                    break;
            }
        }
        private string[] getSerialPorts()
        {
            return uploadConfigService.getSerialPorts();
        }

        public void updateSerialPorts()
        {
            SerialPorts = getSerialPorts();
            if (string.IsNullOrEmpty(SerialPortName)) {
                if (SerialPorts.Length > 0) {
                    SerialPortName=SerialPorts[0];
                }
            }
        }

        private bool testConnection(int dbtype,string connectionString) {
            bool result = new SqlSugarClient(new ConnectionConfig()
            {
                //可以在连接字符串中设置连接池pooling=true;表示开启连接池
                //eg:min pool size=2;max poll size=4;表示最小连接池为2，最大连接池是4；默认是100
                DbType = (DbType)dbtype,
                ConnectionString = connectionString,
                IsAutoCloseConnection = true,//自动关闭连接
                InitKeyType = InitKeyType.Attribute,
            }).Ado.IsValidConnection();
            Log.info("testConnection" + " dbtype=" + dbtype + " connectionString=" + connectionString + " result =" + result);
           return result;
        }
        /// <summary>
        /// 参数设置
        /// </summary>
        private void configSetting()
        {
            if (DBType != (int)DbType.SqlServer) {
               bool sucess = testConnection(DBType,ConenctParams);
                showDialog("连接"+(sucess ? "成功":"失败"));
                return;
            }
            using (DataConnectionDialog dlg = new DataConnectionDialog())
            {
                ////添加数据源
                dlg.DataSources.Add(DataSource.SqlDataSource);
                dlg.DataSources.Add(DataSource.SqlFileDataSource);
                //dlg.DataSources.Add(DataSource.OracleDataSource);
                //设置默认数据提供对象
                dlg.SelectedDataSource = DataSource.SqlDataSource;
                dlg.SelectedDataProvider = DataProvider.SqlDataProvider;
                dlg.Text = "连接数据库";
                //只能够通过DataConnectionDialog类的静态方琺Show出对话框
                //不同使用dialog.Show()或dialog.ShowDialog()来呈现对话框
                //orderConfigParams = "";
                bool isSqlServer =false;
                if (DataConnectionDialog.Show(dlg) == System.Windows.Forms.DialogResult.OK)
                {
                    //连接字符串"Data Source=LENOVO-PC\\MYSQLEXPRESS;Initial Catalog=TestDB;Integrated Security=True"
                    ConenctParams = dlg.ConnectionString;
                    isSqlServer = dlg.SelectedDataSource == DataSource.SqlDataSource
                    || dlg.SelectedDataSource == DataSource.SqlFileDataSource;
                }
                //MessageBox.Show("orderConfigParams=" + orderConfigParams + " isSqlServer="+ isSqlServer);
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
            config.is_open = IsOpen;
            config.is_auto = IsAuto;
            config.db_type = DBType;
            config.is_cover = IsCover;
            config.export_file_name_type = ExportFileNameType;
            config.serial_port_name = SerialPortName;
            config.choosable_fields = ChoosableFields.ToList();
            config.fixed_fields = FixedFields.ToList();
            config.connect_type = ConnectType;
            config.upload_type = UploadType;
            config.barcode_type = BarcodeType;
            config.exportTxtPath = ExportTxtPath;
            if (config.IsUploadSerial)
            {
                if (string.IsNullOrEmpty(config.serial_port_name))
                {
                    showDialog(msg: "请先选择串口");
                    return;
                }
            }
            else { 
            if (DBType == (int)DbType.SqlServer) {
                if (string.IsNullOrEmpty(ConenctParams)){
                    showDialog(msg:"请先测试连接成功");
                    return;
                }
                }
            }
            config.connect_params = ConenctParams;
            Log.info("Config=" + config);
            uploadConfigService.SaveConfig(config);
            SystemGlobal.uploadConfig = Config;
            IsClose = true;
        }
    }
}
