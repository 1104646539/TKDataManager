using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using TKDataManager.util;
using TKDataManager.Views;

namespace TKDataManager
{
    /// <summary>
    /// SelectMachineTypeWindow.xaml 的交互逻辑
    /// </summary>
    public partial class SelectMachineTypeWindow 
    {
        public static bool isSettingStart=false;
        public SelectMachineTypeWindow()
        {
            InitializeComponent();
            init();
        }

        private void init()
        {
            ccbMachineName.ItemsSource = Machine.machineNames;
            ccbMachineName.SelectedIndex = 0;

            btnSelect.Click += btnSelect_onClick;
          
        }

        private void startMainWindow()
        {
            MainWindow mw = new MainWindow();
            mw.Show();
            this.Hide();
        }

        private void btnSelect_onClick(object sender, RoutedEventArgs e)
        {
            int type = ccbMachineName.SelectedIndex + 1;
            if (Machine.valid(type))
            {
                SystemGlobal.commonConfig.machine_type = type;
                ToolUtils.saveCommonConfig();
                Properties.Settings.Default.Save();
                if (MainWindow.instance != null)
                {
                    MainWindow.instance.Close();
                }
                isSettingStart = false;
                startMainWindow();
            }
        }
       

    }
}
