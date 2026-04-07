using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using TKDataManager.util;
using Prism.Mvvm;
using Prism.Ioc;
using Prism.Unity;
using TKDataManager.ViewModels;
using TKDataManager.Views;
using TKDataManager.widget;
using System.Diagnostics;
using System.Runtime.InteropServices;


namespace TKDataManager
{

    public partial class App : PrismApplication
    {
        public struct COPYDATASTRUCT

        {

            public IntPtr dwData; // 任意值

            public int cbData;    // 指定lpData内存区域的字节数

            [MarshalAs(UnmanagedType.LPStr)]

            public string lpData; // 发送给目标窗口所在进程的数据

        }
        /// <summary>
        /// 发送消息到指定窗口
        /// </summary>
        /// <param name="hWnd">其窗口程序将接收消息的窗口的句柄。如果此参数为HWND_BROADCAST，则消息将被发送到系统中所有顶层窗口，
        /// 包括无效或不可见的非自身拥有的窗口、被覆盖的窗口和弹出式窗口，但消息不被发送到子窗口</param>
        /// <param name="msg">指定被发送的消息</param>
        /// <param name="wParam">指定附加的消息指定信息</param>
        /// <param name="lParam">指定附加的消息指定信息</param>
        /// <returns></returns>
        [DllImport("User32.dll", EntryPoint = "SendMessage")]
        private static extern IntPtr SendMessage(int hWnd, int msg, IntPtr wParam, IntPtr param);//窗口句柄、、

        /// <summary>
        /// 获取窗体句柄
        /// </summary>
        /// <param name="lpClassName">指向一个指定了类名的空结束字符串，或一个标识类名字符串的成员的指针。假设该參数为一个成员，
        /// 则它必须为前次调用theGlobafAddAtom函数产生的全局成员。该成员为16位，必须位于IpClassName的低 16位，高位必须为 0</param>
        /// <param name="lpWindowName">指向一个指定了窗体名（窗体标题）的空结束字符串。假设该參数为空，则为全部窗体全匹配</param>
        /// <returns></returns>
        [DllImport("User32.dll", EntryPoint = "FindWindow")]
        private static extern int FindWindow(string lpClassName, string lpWindowName);
        public const int LOGINFORM_MSG = 0x400;
        protected override void Initialize()
        {
            //string procName = Process.GetCurrentProcess().ProcessName;
            //Process[] processes = Process.GetProcessesByName(procName);
            //if (processes.Length > 1)
            //{
            //    int WINDOW_HANDLER = processes[0].MainWindowHandle.ToInt32();
            //    if (WINDOW_HANDLER == 0)
            //    {
            //        MessageBox.Show(procName + "请勿重复打开！");
            //    }
            //    // 发送消息
            //    SendMessage(WINDOW_HANDLER, LOGINFORM_MSG, IntPtr.Zero, IntPtr.Zero);
            //    App.Current.Shutdown();
            //    return;
            //}

            base.Initialize();
            Application.Current.DispatcherUnhandledException += Current_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }
        void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            //MessageBox.Show("UI系统出现异常，请联系管理员.", "UI意外的操作", MessageBoxButton.OK, MessageBoxImage.Information);
            Log.info("系统报错:" + e.ToString());
        }


        void Current_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            Log.info("系统报错:"+ e.Exception.Message+" 具体错误信息"+e.Exception.StackTrace);
            //MessageBox.Show(e.Exception.Message);
            e.Handled = true;//使用这一行代码告诉运行时，该异常被处理了，不再作为UnhandledException抛出了。
        }
        protected override Window CreateShell()
        {
            //Machine.clearMachineType();
            if (Machine.valid(SystemGlobal.MachineId))
            {
                var w = Container.Resolve<MainWindow>();
                return w;
            }
            else
            {
                var w = Container.Resolve<SelectMachineTypeWindow>();
                return w;
            }
            //return (Window)Container.Resolve<TestWindow>();
        }


        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            //注册服务
            containerRegistry.Register<Services.IMainWindowService, Services.MainWindowService>();
            containerRegistry.Register<Services.IHistoryWindowService, Services.HistoryWindowService>();
            containerRegistry.Register<Services.ICommonViewService, Services.CommonViewService>();
            containerRegistry.Register<Services.IInfoMatchService, Services.InfoMatchService>();
            containerRegistry.Register<Services.IUploadConfigService, Services.UploadConfigService>();
            containerRegistry.Register<Services.IPrintViewService, Services.PrintViewService>();
            //注册导航

        }
        protected override void ConfigureViewModelLocator()
        {
            base.ConfigureViewModelLocator();
            //注册viewmodel
            ViewModelLocationProvider.Register<MainWindow, MainWindowViewModel>();
            ViewModelLocationProvider.Register<CommonSettingView, CommonSettingViewModel>();
            ViewModelLocationProvider.Register<HistoryWindow, HistoryWindowViewModel>();
            ViewModelLocationProvider.Register<SettingsWindow, SettingsWindowViewModel>();
            ViewModelLocationProvider.Register<InfoMatchView, InfoMatchViewModel>();
            ViewModelLocationProvider.Register<TextDialog, TextDialogModel>();
            ViewModelLocationProvider.Register<UploadConfigView, UploadConfigViewModel>();
            ViewModelLocationProvider.Register<PrintSettingView, PrintSettingViewModel>();
        }

    }
}
