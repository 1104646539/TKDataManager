using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TKDataManager.util;
using System.IO.Ports;
using Newtonsoft.Json;
using TKDataManager.model;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing.Printing;
using System.Windows.Interop;
using TKDataManager.sql;
using SqlSugar;
using System.IO;
using System.Diagnostics;
using PdfSharp.Fonts;
using hc = HandyControl.Controls ;
using mbox = System.Windows.MessageBox;
using MessageBox = HandyControl.Controls.MessageBox;
using w = System.Windows.Forms;
using TKDataManager.widget;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Controls.Primitives;
using TKDataManager.ViewModels;
using static TKDataManager.util.SerialPortUtil;
using TKDataManager.config;
using ContextMenu = System.Windows.Forms.ContextMenu;
using MenuItem = System.Windows.Forms.MenuItem;
using NotifyIcon = System.Windows.Forms.NotifyIcon;
using System.Runtime.InteropServices;
using static TKDataManager.App;

namespace TKDataManager.Views
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow 
    {
        public static MainWindow instance;
        private  NotifyIcon trayIcon;

        public MainWindow()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            GlobalFontSettings.FontResolver = new MyFontResolverInfo();
            InitializeComponent();
            init();
            maxWindow();
          
            this.button_MiniSize.Click += Btn_Min_Click;
            this.button_MaxSize.Click += Btn_Max_Click;
            this.btn_Close.Click += Btn_Close_Click;
            instance = this;

            AddTrayIcon();
        }

        /// <summary>
        /// 全屏，但不遮挡任务栏
        /// </summary>
        private void maxWindow()
        {
            this.WindowState = System.Windows.WindowState.Normal;
            this.WindowStyle = System.Windows.WindowStyle.None;
            this.ResizeMode = System.Windows.ResizeMode.NoResize;
            this.Left = 0.0;
            this.Top = 0.0;
            this.Height = System.Windows.SystemParameters.MaximizedPrimaryScreenHeight - 20;
            this.Width = System.Windows.SystemParameters.MaximizedPrimaryScreenWidth;

        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            HwndSource hwndSource = PresentationSource.FromVisual(this) as HwndSource;
            if (hwndSource != null)
            {
                IntPtr handle = hwndSource.Handle;
                hwndSource.AddHook(new HwndSourceHook(WndProc));
            }
        }

        IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == LOGINFORM_MSG)
            {
                //MessageBox.Show("收到的消息:" + hwnd + " " + msg + " " + wParam + " " + lParam);
                //COPYDATASTRUCT cds = (COPYDATASTRUCT)Marshal.PtrToStructure(lParam, typeof(COPYDATASTRUCT)); // 接收封装的消息
                //string rece = cds.lpData; // 获取消息内容
                //MessageBox.Show("收到的消息:"+ lParam);
                Show();
            }
            return hwnd;
        }
        private void AddTrayIcon()
        {
            if (trayIcon != null)
            {
                return;
            }
            trayIcon = new NotifyIcon
            {
                Icon = new System.Drawing.Icon("favicon.ico"),
                Text = "",
            };
            trayIcon.Visible = true;

            ContextMenu menu = new ContextMenu();
            MenuItem closeItem = new MenuItem();
            closeItem.Text = "退出";
            closeItem.Click += new EventHandler(delegate {
                viewModel.close();
                Close();
                App.Current.Shutdown();
            });
            menu.MenuItems.Add(closeItem);
            trayIcon.Click+= new EventHandler(delegate {
                this.WindowState = WindowState.Maximized;
            });
            trayIcon.ContextMenu = menu;    //设置NotifyIcon的右键弹出菜单
        }

        private void RemoveTrayIcon()
        {
            if (trayIcon != null)
            {
                trayIcon.Visible = false;
                trayIcon.Dispose();
                trayIcon = null;
            }
        }
        
        
        private void Btn_Close_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;


        }
        private void Btn_Max_Click(object sender, RoutedEventArgs e)
        {
            //this.WindowState = WindowState.Maximized == this.WindowState ? WindowState.Normal : WindowState.Maximized;
            maxWindow();

        }

        private void Btn_Min_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }


        MainWindowViewModel viewModel;
        private void init()
        {
            Log.init();
            viewModel = DataContext as MainWindowViewModel;
            viewModel.dg = dgData;
            //updateSerialPort();
            this.Closed += OnWindowClose;
            this.Loaded += OnWindowLoaded;

            //this.tbPatientName.PreviewKeyDown += PreviewKeyDown;
            //this.tbPatientGender.PreviewKeyDown += PreviewKeyDown;
            //this.tbPatientAge.PreviewKeyDown += PreviewKeyDown;
            //this.tbPatienBirthday.PreviewKeyDown += PreviewKeyDown;
            //this.tbInspectDate.PreviewKeyDown += PreviewKeyDown;
            //this.tbDoctor.PreviewKeyDown += PreviewKeyDown;
            this.tbLisBarCode.PreviewKeyDown += PreviewKeyDown;
            //this.tbBarCode.PreviewKeyDown += PreviewKeyDown;
            //this.tbResultNumber.PreviewKeyDown += PreviewKeyDown;

            SystemGlobal.patienInfoConfig = ToolUtils.getJsonFile<PatientInfoConfig>(SystemGlobal.Config_PatientInfoConfig);
            SystemGlobal.uploadConfig = ToolUtils.getJsonFile<UploadConfig>(SystemGlobal.Config_Upload);
            SystemGlobal.reportConfig = ToolUtils.getJsonFile<ReportConfig>(SystemGlobal.Config_Report);
            SystemGlobal.commonConfig = ToolUtils.getJsonFile<CommonConfig>(SystemGlobal.Config_Common);
            if (!ToolUtils.fileIsExist(SystemGlobal.reportConfig.template_path))
            {
                //如果报告保存路径是空，就使用默认的模板路径
                SystemGlobal.reportConfig.template_path = SystemGlobal.Template_Path;
                ToolUtils.saveJsonFile<ReportConfig>(SystemGlobal.reportConfig, SystemGlobal.Config_Report);
            }
            if (!ToolUtils.fileIsExist(SystemGlobal.reportConfig.double_template_path))
            {
                //如果报告保存路径是空，就使用默认的模板路径
                SystemGlobal.reportConfig.double_template_path = SystemGlobal.DoubleTemplate_Path;
                ToolUtils.saveJsonFile<ReportConfig>(SystemGlobal.reportConfig, SystemGlobal.Config_Report);
            }
            if (!ToolUtils.dirIsExist(SystemGlobal.reportConfig.save_path))
            {
                //如果报告模板路径是空，就使用默认的路径
                SystemGlobal.reportConfig.save_path = SystemGlobal.Save_Path;
                ToolUtils.saveJsonFile<ReportConfig>(SystemGlobal.reportConfig, SystemGlobal.Config_Report);
            }
            if (!ToolUtils.dirIsExist(SystemGlobal.uploadConfig.exportTxtPath))
            {
                //如果导出Txt路径是空，就使用桌面路径
                SystemGlobal.uploadConfig.exportTxtPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop);
                UploadSqlHelper.saveConfig(SystemGlobal.uploadConfig);
                return;
            }

        }

   

        private void OnWindowClose(object sender, EventArgs e)
        {
            viewModel.close();
            RemoveTrayIcon();
            
        }

        /// <summary>
        /// 按下按键 如果按下就回车键就去获取患者信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PreviewKeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter)
                {
                    e.Handled = true;
                    //saveInfo();
                    if (viewModel != null)
                    {
                        if (sender is TextBox)
                        {
                            TextBox tb = sender as TextBox;
                            if (tb.Name == "tbLisBarCode" || tb.Name == "tbBarCode" || tb.Name == "tbResultNumber")
                            {
                                viewModel.commandGetPatientInfo.Execute();//获取患者信息
                                return;
                            }
                        }
                        List<Object> ums = dgData.SelectedItems.Cast<Object>().ToList();
                        Collection<Object> cls = new Collection<Object>(ums);
                        viewModel.commandUpdateRecord.Execute(cls);
                    }
                    //nextFoc();
                    //if (sender is  TextBox) {
                    //    TextBox tb = sender as TextBox;
                    //    tb.SelectAll();
                    //}
                }
            }
            catch (Exception ex)
            {
                Log.info(ex.Message+" "+ex.StackTrace);
            }
        }

        private void nextFoc()
        {
            if (dgData.SelectedIndex >= 0)
            {
                if (dgData.SelectedIndex < dgData.Items.Count - 1)
                {
                    dgData.SelectedIndex = dgData.SelectedIndex + 1;
                }
                dgData.ScrollIntoView(dgData.SelectedItem);
            }
        }


        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            viewModel.commandOnloaded.Execute();
            //用于监听Windows消息 
            //注意获取窗口句柄一定要写在窗口loaded事件里，才能获取到窗口句柄，否则为空
            HwndSource hwndSource = PresentationSource.FromVisual(this) as HwndSource;//窗口过程
            if (hwndSource != null)
                hwndSource.AddHook(new HwndSourceHook(DeveiceChanged));  //挂钩

            Matrix m = PresentationSource.FromVisual(Application.Current.MainWindow).CompositionTarget.TransformToDevice;
            double dx = m.M11;
            double dy = m.M22;
            Console.WriteLine("dx=" + dx + " dy=" + dy);
        }
        public const int WM_DEVICECHANGE = 0x219;          //Windows消息编号
        public const int DBT_DEVICEARRIVAL = 0x8000;
        public const int DBT_DEVICEREMOVECOMPLETE = 0x8004;

        //设备插拔改变函数
        private IntPtr DeveiceChanged(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            string[] PortNames;
            if (msg == WM_DEVICECHANGE)
            {
                switch (wParam.ToInt32())
                {
                    case DBT_DEVICEARRIVAL://设备插入  
                        updateSerialPort();
                        break;
                    case DBT_DEVICEREMOVECOMPLETE: //设备卸载
                        updateSerialPort();
                        if (viewModel.SerialPorts != null && viewModel.SerialPorts.Length > 0)
                        {
                            string curSerialPortName = viewModel.SerialPorts[viewModel.SelectConnectIndex];
                            if (curSerialPortName != null && SerialPortUtil.getInstance() != null && SerialPortUtil.getInstance().isOpen)
                            {
                                foreach (var sname in viewModel.SerialPorts)
                                {
                                    if (sname.Equals(curSerialPortName))
                                    {
                                        return IntPtr.Zero;
                                    }
                                }
                                MessageBox.Show("串口异常关闭");
                                viewModel?.closeConnectSerialPort();
                                //closeSerialPort();
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
            return IntPtr.Zero;
        }
        private void updateSerialPort()
        {
            if (viewModel != null)
            {
                viewModel.updateSerialPorts();
            }

        }

    }
}
