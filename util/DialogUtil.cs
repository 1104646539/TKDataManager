
using HandyControl.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.ViewModels;
using TKDataManager.widget;

namespace TKDataManager.util
{
    public class DialogUtil
    {
        private string token;

        public string Token
        {
            get { return token; }
            set { token = value; }
        }

        private static DialogUtil instance;

        public static DialogUtil getInstance(string token)
        {
            if (!dialogMap.TryGetValue(token, out instance))
            {
                instance = new DialogUtil(token);
                dialogMap.Add(token, instance);
            }
            return instance;
        }

        private DialogUtil(string token)
        {
            this.Token = token;
        }
        private static Dictionary<string, DialogUtil> dialogMap = new Dictionary<string, DialogUtil>();


        TextDialogModel textDialogModel;
        TextDialog textDialog = null;
        Dialog dialog = null;
        public void showTextDialog(string msg = "", string title = "")
        {
            showTextDialog(msg, title, "确定", () => { closeTextDialog(); });
        }

        public void showTextDialog(string msg = "", string title = "", string confirmMsg = "", Action confirmAction = null, string closeMsg = "", Action closeAction = null)
        {
            if (textDialogModel == null)
            {
                textDialogModel = new TextDialogModel();
            }

            App.Current.Dispatcher.BeginInvoke(new Action(() => {
                if (textDialog == null)
                {
                    textDialog = new TextDialog();
                    textDialog.DataContext = textDialogModel;
                }
                dialog?.Close();
                textDialogModel.Title = title;
                textDialogModel.Msg = msg;
                textDialogModel.CloseMsg = closeMsg;
                textDialogModel.ConfirmMsg = confirmMsg;
                textDialogModel.ClickClose = closeAction;
                textDialogModel.ClickConfirm = confirmAction;

                textDialogModel.ShowConfirm = confirmAction == null ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible;
                textDialogModel.ShowClose = closeAction == null ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible;
                dialog = showDialog(textDialog, token);
            }));
        }

        public Dialog showDialog(object content,string token) {
            return Dialog.Show(content, token);
        }
        public void closeTextDialog()
        {
            App.Current.Dispatcher.BeginInvoke(new Action(() => dialog?.Close()));
        }
        public void closeDialog(Dialog d)
        {
            App.Current.Dispatcher.BeginInvoke(new Action(() => d?.Close()));
        }


    }
}
