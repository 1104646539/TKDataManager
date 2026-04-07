using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.util;
using TKDataManager.Views;

namespace TKDataManager.ViewModels
{
    internal class SelectMachineTypeWindowViewModel: BindableBase
    {
        //所有仪器型号
        private string[] selectMachineTypes;

        public string[] SelectMachineTypes
        {
            get { return selectMachineTypes; }
            set { SetProperty(ref selectMachineTypes,value); }
        }
        //选中的下标
        private int selectMachineIndex;

        public int SelectMachineIndex
        {
            get { return selectMachineIndex; }
            set { SetProperty(ref selectMachineIndex, value); }
        }

      
        //确定
        private DelegateCommand commandConfirm;


        public SelectMachineTypeWindowViewModel() {
            commandConfirm = new DelegateCommand(confirm);
            if (Machine.valid(SystemGlobal.commonConfig.machine_type) && !SystemGlobal.isSettingStart)
            {
                startMainWindow();
            }
            SelectMachineTypes = Machine.machineNames;
        }

        private void startMainWindow()
        {
            MainWindow mw = new MainWindow();
            mw.Show();
            
        }

        private void confirm()
        {
            int type = SelectMachineIndex + 1;
            if (Machine.valid(type))
            {
                SystemGlobal.commonConfig.machine_type = type;
                ToolUtils.saveCommonConfig();
                //等待保存设置完成再重启
                Task.Delay(300).ContinueWith(task => {
                    Log.info("confirm:" + DateTime.Now.ToLocalTime() + ":" + System.DateTime.Now.Millisecond);
                    if (MainWindow.instance != null)
                    {
                        MainWindow.instance.Close();
                    }
                    SystemGlobal.isSettingStart = false;
                    
                    startMainWindow();
                });
            }
        }
    }
}
