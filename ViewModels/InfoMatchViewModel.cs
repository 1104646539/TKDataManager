using HandyControl.Controls;
using Microsoft.Data.ConnectionUI;
using Prism.Commands;
using Prism.Mvvm;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using TKDataManager.config;
using TKDataManager.model;
using TKDataManager.Services;
using TKDataManager.sql;
using TKDataManager.util;
using TKDataManager.widget;

namespace TKDataManager.ViewModels
{
    internal class InfoMatchViewModel : BindableBase
    {
        public DelegateCommand CommandSaveConfig { get; set; }
        public DelegateCommand CommandConfigSetting { get; set; }

        private bool isOpen;

        public bool IsOpen
        {
            get { return isOpen; }
            set { SetProperty(ref isOpen,value); ShowBarCodeMatch = (MatchType == 0 && isOpen); }
        }
        /// <summary>
        /// 匹配类型
        /// 0 医院条码
        /// 1 编号
        /// </summary>
        private int matchType;

        public int MatchType
        {
            get { return matchType; }
            set { SetProperty(ref matchType, value); ShowBarCodeMatch = (MatchType == 0&&isOpen); }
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
            set { SetProperty(ref connectType, value); ShowSP =  connectType == 1; }
        }
        /// <summary>
        /// 是否开启条码匹配功能，开启后结果上传时会根据录入的条码找到对应的医院条码从而匹配患者信息
        /// </summary>
        private bool barcodeMatch;

        public bool BarcodeMatch
        {
            get { return barcodeMatch; }
            set { SetProperty(ref barcodeMatch, value); }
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
        /// 是否显示条码匹配功能
        /// </summary>

        private bool showBarCodeMatch;
        public bool ShowBarCodeMatch
        {
            get { return showBarCodeMatch; }
            set { SetProperty(ref showBarCodeMatch, value); }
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
        private bool isClose;

        public bool IsClose
        {
            get { return isClose; }
            set { SetProperty(ref isClose, value); }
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

        private Visibility showParams;

        public Visibility ShowParams
        {
            get { return showParams; }
            set { SetProperty(ref showParams, value); }
        }
        /// <summary>
        /// sqlserver和oracle使用的连接参数
        /// </summary>
        //private string orderConfigParams { get; set; }
        private PatientInfoConfig config;

        public PatientInfoConfig Config
        {
            get { return config; }
            set { config = value; }
        }
        InfoMatchService infoMatchService = null;
        DialogUtil dialogUtil = null;
        public InfoMatchViewModel(InfoMatchService infoMatchService) {
            dialogUtil = DialogUtil.getInstance(SettingsWindowViewModel.DialogToken);
            this.infoMatchService = infoMatchService;
            CommandSaveConfig = new DelegateCommand(saveConfig);
            CommandConfigSetting = new DelegateCommand(configSetting);
            Config = infoMatchService.getLocalConfig();
            DBType = config.db_type;
            IsOpen = config.is_open;
            MatchType = config.match_type;
            ConnectType = config.connect_type;
            BarcodeMatch = config.barcode_match;
            ConenctParams = config.connect_params;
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
            config.db_type = DBType;
            config.match_type = MatchType;
            config.connect_type = ConnectType;
            config.barcode_match = BarcodeMatch;
            if (DBType == (int)DbType.SqlServer) {
                if (string.IsNullOrEmpty(ConenctParams)){
                    showDialog(msg:"请先测试连接成功");
                    return;
                }
            }
            config.connect_params = ConenctParams;
            Log.info("Config=" + config);
            infoMatchService.SaveConfig(config);

            IsClose = true;
            SystemGlobal.patienInfoConfig = Config;

        }
    }
}
