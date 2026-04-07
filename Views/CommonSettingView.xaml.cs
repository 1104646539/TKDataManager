using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using TKDataManager.model;
using TKDataManager.sql;
using TKDataManager.util;

using mbox = System.Windows.MessageBox;
using MessageBox = HandyControl.Controls.MessageBox;
namespace TKDataManager.Views
{
    /// <summary>
    /// SettingsWindow.xaml 的交互逻辑
    /// </summary>
    public partial class CommonSettingView
    {


        public CommonSettingView()
        {
            InitializeComponent();
            init();
        }

        private void init()
        {
            //this.Closed += OnWindowClose;
       
        }

        private void btnSetTimeLength_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
