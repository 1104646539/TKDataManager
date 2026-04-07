using HandyControl.Controls;
using HandyControl.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using TKDataManager.model;
using TKDataManager.sql;
using TKDataManager.util;
using TKDataManager.ViewModels;
using mbox = System.Windows.MessageBox;
using MessageBox = HandyControl.Controls.MessageBox;

namespace TKDataManager
{
    /// <summary>
    /// HistoryWindow.xaml 的交互逻辑
    /// </summary>
    public partial class HistoryWindow : HandyControl.Controls.Window
    {
      
        public HistoryWindow()
        {
            InitializeComponent();
            init();
            maxWindow();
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
        private void init()
        {
            this.button_MiniSize.Click += Btn_Min_Click;
            this.button_MaxSize.Click += Btn_Max_Click;
            this.btn_Close.Click += Btn_Close_Click;
        }
        private void Btn_Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void Btn_Max_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Maximized == this.WindowState ? WindowState.Normal : WindowState.Maximized;
        }

        private void Btn_Min_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

    }
}
