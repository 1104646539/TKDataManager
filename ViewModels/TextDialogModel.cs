using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Prism.Commands;
using Prism.Mvvm;
namespace TKDataManager.ViewModels
{
     class TextDialogModel:BindableBase
    {

        /// <summary>
        /// 标题
        /// </summary>
        private string title;
        public string Title
        {
            get { return title; }
            set { SetProperty(ref title,value); }
        }

        /// <summary>
        /// 标题
        /// </summary>
        private string msg;
        public string Msg
        {
            get { return msg; }
            set { SetProperty(ref msg, value); }
        }

        private string closeMsg;

        public string CloseMsg
        {
            get { return closeMsg; }
            set { SetProperty(ref closeMsg, value); }
        }
        private string confirmMsg;

        public string ConfirmMsg
        {
            get { return confirmMsg; }
            set { SetProperty(ref confirmMsg, value); }
        }

        /// <summary>
        /// 是否显示关闭按钮
        /// </summary>
        private Visibility showClose = Visibility.Visible;
        public Visibility ShowClose
        {
            get { return showClose; }
            set { SetProperty(ref showClose, value); }
        }
        /// <summary>
        /// 是否显示确定按钮
        /// </summary>
        private Visibility showConfirm = Visibility.Visible;
        public Visibility ShowConfirm
        {
            get { return showConfirm; }
            set { SetProperty(ref showConfirm, value); }
        }

        public DelegateCommand CommandConfirm { get; set; }
        public DelegateCommand CommandClose { get; set; }

        public Action ClickConfirm = null;
        public Action ClickClose = null;
        private  void clickConfirm()
        {
            ClickConfirm?.Invoke();
        }

        private  void clickClose()
        {
            ClickClose?.Invoke();
        }
        public TextDialogModel() {
            CommandConfirm = new DelegateCommand(clickConfirm);
            CommandClose = new DelegateCommand(clickClose);
        }
    }
}
