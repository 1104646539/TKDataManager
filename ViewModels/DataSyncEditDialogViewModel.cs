using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDataManager.ViewModels
{
    internal class DataSyncEditDialogViewModel
    {
        public String SyncNumber { get; set; }

        private DelegateCommand<String> confirmCommand;

        public DelegateCommand<String> ConfirmCommand
        {
            get { return confirmCommand; }
            set { confirmCommand = value; }
        }


        //private Action confirmAction;

        //public Action ConfirmAction
        //{
        //    get { return confirmAction; }
        //    set
        //    {
        //        confirmAction = value;

        //    }
        //}

        public DataSyncEditDialogViewModel(Action<String> confirmAction)
        {
            SyncNumber = "";
            ConfirmCommand = new DelegateCommand<String>(confirmAction);
        }
    }
}
