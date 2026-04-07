using HandyControl.Data;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.model;
using TKDataManager.Services;
using TKDataManager.sql;
using TKDataManager.util;
using MessageBox = HandyControl.Controls.MessageBox;
using w = System.Windows.Forms;
using HandyControl;
using HandyControl.Controls;
using TKDataManager.widget;

namespace TKDataManager.ViewModels
{
    internal class HistoryWindowViewModel:BindableBase
    {
        //当前的数据
        public ObservableCollection<UploadModel> UploadModels { get; set; }
        public DelegateCommand<Collection<Object>> commandUpdateRecord { get; set; }

        public DelegateCommand<Collection<Object>> commandPrint { get; set; }
        public DelegateCommand<Collection<Object>> commandExportPdf { get; set; }
        public DelegateCommand<Collection<Object>> commandUpload { get; set; }
        public DelegateCommand<Collection<Object>> commandExportExcel { get; set; }
        public DelegateCommand<CheckComboBox> commandQueryCondition { get; set; }
        public DelegateCommand commandClearCondition { get; set; }
        public DelegateCommand commandPageUpdate { get; set; }
        public DelegateCommand<UploadModel> commandClickDetails { get; set; }
        private IHistoryWindowService historyWindowService;
        //当前页数
        private int currentPage = 0;
        public int CurrentPage {
            get => currentPage;
            set => SetProperty(ref currentPage, value);
        }
        //最大页数
        private int maxPage = 0;
        public int MaxPage
        {
            get => maxPage;
            set => SetProperty(ref maxPage, value);
        }
        //全部查询到的行数
        private int maxRows = 0;
        /// <summary>
        /// 通知token
        /// </summary>
        public static string NTToken { get; set; } = "NotificationHis";
        //是微型的就不可编辑
        private bool isNotManual;
        public bool IsNotManual
        {
            get => isNotManual; set => SetProperty(ref isNotManual, value);
        }
        /// <summary>
        /// 对话框token
        /// </summary>
        public static string DialogToken { get; set; } = "DialogContainerHis";

        private ConditionModel condition;

        public ConditionModel Condition
        {
            get { return condition; }
            set { SetProperty(ref condition,value); }
        }

        private string[] allDetectionResults;

        public string[] AllDetectionResults
        {
            get { return allDetectionResults; }
            set { SetProperty(ref allDetectionResults,value); }
        }

        //姓名
        private string patientName;

        public string PatientName
        {
            get { return patientName; }
            set { SetProperty(ref patientName, value); }
        }

        //选中的
        private UploadModel selectItem;

        public UploadModel SelectItem
        {
            get { return selectItem; }
            set
            {
                SetProperty(ref selectItem, value);
                selectChange();
            }
        }

        //性别
        private string patientGender;

        public string PatientGender
        {
            get { return patientGender; }
            set { SetProperty(ref patientGender, value); }
        }
        //年龄
        private string patientAge;

        public string PatientAge
        {
            get { return patientAge; }
            set { SetProperty(ref patientAge, value); }
        }

        //条码
        private string patientLisBarCode;

        public string PatientLisBarCode
        {
            get { return patientLisBarCode; }
            set { SetProperty(ref patientLisBarCode, value); }
        }
        //条码
        private string patientBarCode;

        public string PatientBarCode
        {
            get { return patientBarCode; }
            set { SetProperty(ref patientBarCode, value); }
        }
        //编号
        private string detectionNumber;

        public string DetectionNumber
        {
            get { return detectionNumber; }
            set { SetProperty(ref detectionNumber, value); }
        }
   
        //医生
        private string doctor;

        public string Doctor
        {
            get { return doctor; }
            set { SetProperty(ref doctor, value); }
        }
        /// <summary>
        /// 列表
        /// </summary>
        private string[] genderList;

        public string[] GenderList
        {
            get { return genderList; }
            set { SetProperty(ref genderList, value); }
        }
        //标题
        private string title;

        public string Title
        {
            get { return title; }
            set { SetProperty(ref title, value); }
        }
        DialogUtil dialogUtil;
        public HistoryWindowViewModel(HistoryWindowService historyWindowService) {
            dialogUtil = DialogUtil.getInstance(DialogToken);
            this.historyWindowService = historyWindowService;
            commandUpdateRecord = new DelegateCommand<Collection<Object>>(updateRecord);
            UploadModels = new ObservableCollection<UploadModel>();
            commandPrint = new DelegateCommand<Collection<Object>>(print);
            commandExportPdf = new DelegateCommand<Collection<Object>>(exportPdf);
            commandUpload = new DelegateCommand<Collection<Object>>(uploadResult);
            commandExportExcel = new DelegateCommand<Collection<Object>>(exportExcel);
            commandPageUpdate = new DelegateCommand(pageUpdated);
            commandClickDetails = new DelegateCommand<UploadModel>(clickDetails);
            commandQueryCondition = new DelegateCommand<CheckComboBox>(queryCondition);
            commandClearCondition = new DelegateCommand(clearCondition);
            Condition = new ConditionModel();
            AllDetectionResults = ConditionModel.AllDetectionResults;
            GenderList = new string[] { "男", "女", "不详" };
            queryData(true);
            if (!Machine.isManual())
            {
                IsNotManual = true;
            }
            else
            {
                IsNotManual = false;
            }
            getCount(Condition);
        }

     
        /// <summary>
        /// 更新记录
        /// </summary>
        /// <param name="ilists"></param>
        private void updateRecord(Collection<Object> ilists)
        {
            List<UploadModel> ums = getSelectData(ilists);
            if (ums == null || ums.Count <= 0)
            {
                return;
            }
            if (ums.Count > 0)
            {
                historyWindowService.update(ref ums, PatientName, PatientAge, PatientGender, PatientBarCode, PatientLisBarCode, doctor, DetectionNumber);
            }
            Log.info($"updateRecord 点击保存：{ums}");
        }

        /// <summary>
        /// 清空条件
        /// </summary>
        private void clearCondition()
        {
            condition.LisBarcode = null;
            condition.PatientName = null;
            condition.Barcode = null;
            condition.DetectionResultEnable = false;
            condition.DetectionTimeEnable = false;
            condition.DetectionTimeStart = null;
            condition.DetectionTimeEnd = null;
            condition.DetectionResults = null;
        }
        private void selectChange()
        {
            if (SelectItem != null)
            {
                if (SelectItem.patient != null)
                {
                    PatientName = SelectItem.patient.patientName;
                    PatientAge = SelectItem.patient.patientAge;
                    PatientGender = SelectItem.patient.patientSex;
                    PatientBarCode = SelectItem.patient.patientNum;
                }
                else
                {
                    PatientName = "";
                    PatientAge = "";
                    PatientGender = "";
                }
                PatientLisBarCode = SelectItem.lisBarcode;
                DetectionNumber = SelectItem.detectionNum;
            }
            else
            {
                PatientName = "";
                PatientAge = "";
                PatientGender = "";
                PatientBarCode = "";
                PatientLisBarCode = "";
                DetectionNumber = "";
            }
        }
        /// <summary>
        /// 根据条件查找
        /// </summary>
        /// <param name="ccb"></param>
        private void queryCondition(CheckComboBox ccb)
        {
            if (ccb != null) {
                System.Collections.IList selectItems=ccb.SelectedItems;
                if (selectItems != null && selectItems.Count > 0) {
                    Condition.DetectionResults = new string[selectItems.Count];
                    for (int i = 0; i < selectItems.Count; i++)
                    {
                        Condition.DetectionResults[i] = (string)selectItems[i];
                    }
                }
                else {
                    Condition.DetectionResults = null;
                }
            }
           
            queryData(true);
            Log.info($"Condition={Condition}");
        }

        /// <summary>
        /// 手动上传数据
        /// </summary>
        /// <param name="ilists"></param>
        private void uploadResult(Collection<object> ilists)
        {
            if (!UploadSqlHelper.getConfig().is_open)
            {
                showDialog(msg: "未开启结果上传功能");
                return;
            }
            List<UploadModel> ums = getSelectData(ilists);
            if (ums == null || ums.Count <= 0)
            {
                showDialog(msg: "请选择数据上传");
                return;
            }

            ums.ForEach(um =>
            {
                uploadResult(um);
            });
        }
        /// <summary>
        /// 上传数据
        /// 一、upload_type==0 数据库上传
        /// 1、is_cover==true 当条码相同时覆盖上传
        /// 1、is_cover==false 直接添加一条新记录
        /// 
        /// 二、upload_type==1 串口上传
        /// 直接上传到输出的串口
        /// </summary>
        /// <param name="um"></param>
        private void uploadResult(UploadModel um)
        {
            UploadUtil.getInstance().upload(um, () => { showInfo("上传成功"); um.isUpload = true; historyWindowService.UpdateUploadModel(um); }, () => { showWarning("上传失败"); });
        }


        private void showInfo(string str)
        {
            Growl.Info($"{str}", NTToken);
        }

        private void showWarning(string str)
        {
            Growl.Warning($"{str}", NTToken);
        }
        private void clickDetails(UploadModel model)
        {
            Log.info("ClickDetails");
          
            DetailsDialogViewModel ddvv = new DetailsDialogViewModel();
            ddvv.UploadModel = model;
            ddvv.refreshChart();

            if (model != null)
            {
                Dialog detailsDialog = Dialog.Show(new DetailsDialog(), "DialogContainerHis");
                detailsDialog.DataContext = ddvv;
                ddvv.closeAction = new Action(() => { detailsDialog.Close(); });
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
        public void pageUpdated()
        {
            queryData(true);
        }
        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="isDel">是否需要删除掉之前的数据</param>
        private void queryData(bool isDel)
        {
            if (Condition != null)
            {
                if (Condition.DetectionTimeEnable)
                {
                    long timeStart = string.IsNullOrEmpty(condition.DetectionTimeStart) ? 0 : ToolUtils.DateTimeToTimestamp(DateTime.Parse(condition.DetectionTimeStart));
                    long timeEnd = string.IsNullOrEmpty(condition.DetectionTimeEnd) ? 0 : ToolUtils.DateTimeToTimestamp(DateTime.Parse(condition.DetectionTimeEnd))+ 86400000;
                    if (timeEnd < timeStart)
                    {
                        showDialog("开始日期不能小于结束日期");
                        return;
                    }
                }
            }
            if (isDel)
            {
                UploadModels.Clear();
            }
            List<UploadModel> ums = historyWindowService.queryAllUploadModel(Condition, CurrentPage);
            //if (ums != null)
            //{
            //    for (int i = 0; i < ums.Count; i++)
            //    {
            //        UploadModels.Add(ums[i]);
            //    }
            //}
            UploadModels.AddRange(ums);
            getCount(Condition);
        }

        private void updateCount()
        {
            Title = "历史记录 (一共查询到" + maxRows + "条检测记录 )";
            //pagin.MaxPageCount = maxPage;
        }
        /**
        * 获取最大值和页数，并更新
        **/
        private void getCount(ConditionModel condition)
        {
            maxRows = historyWindowService.queryCountUploadModle(condition);
            if (maxRows > 0)
            {
                if (maxRows % SqlHelper.pageRows == 0)
                {
                    maxPage = maxRows / SqlHelper.pageRows;
                }
                else
                {
                    maxPage = (maxRows / SqlHelper.pageRows) + 1;
                }
            }
            else
            {
                maxPage = 1;
            }
            updateCount();
        }
            /// <summary>
            /// 导出pdf报告
            /// </summary>
            /// <param name="ilists"></param>
            private void exportPdf(Collection<Object> ilists)
        {
            //List<UploadModel> ums = getSelectData(ilists);
            //if (ums == null || ums.Count <= 0)
            //{
            //    MessageBox.Show("请选择数据进行导出");

            //    return;
            //}
            //string rootDir = "";
            //w.FolderBrowserDialog dialog = new w.FolderBrowserDialog();
            //dialog.Description = "请选择文件路径";
            //if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            //{
            //    String foldPath = dialog.SelectedPath;
            //    rootDir = foldPath;
            //    for (int i = 0; i < ums.Count; i++)
            //    {
            //        UploadModel temp = historyWindowService.queryUploadModelPoint(ums[i]);
            //        PrintHelper.createPdf(temp, rootDir);
            //        PrintHelper.createPdf(ums[i], rootDir);
            //    }
            //}

            List<UploadModel> ums = getSelectData(ilists);
            if (ums == null || ums.Count <= 0)
            {
                showDialog(msg: "请选择数据进行导出");
                return;
            }
            for (int i = 0; i < ums.Count; i++)
            {
                UploadModel temp = historyWindowService.queryUploadModelPoint(ums[i]);
                ReportUtil.saveReport(temp, () => { showInfo("导出成功"); }, () => { showInfo("导出失败"); });
            }
        }
        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="ilists"></param>
        private void exportExcel(Collection<Object> ilists)
        {
            //List<UploadModel> ums = getSelectData(ilists);
            //if (ums == null || ums.Count <= 0)
            //{
            //    MessageBox.Show("请选择数据导出");
            //    return;
            //}
            System.Windows.Forms.SaveFileDialog dialog = new System.Windows.Forms.SaveFileDialog();  //选择文件夹

            //dialog.Filter = "excel|*.xls|excel|*.xlsx";
            dialog.Filter = "excel|*.xlsx";
            dialog.RestoreDirectory = true;

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string file = dialog.FileName.ToString();

                Log.info("保存的路径" + file);
               
                if (Condition != null)
                {
                    if (Condition.DetectionTimeEnable)
                    {
                        long timeStart = string.IsNullOrEmpty(condition.DetectionTimeStart) ? 0 : ToolUtils.DateTimeToTimestamp(DateTime.Parse(condition.DetectionTimeStart));
                        long timeEnd = string.IsNullOrEmpty(condition.DetectionTimeEnd) ? 0 : ToolUtils.DateTimeToTimestamp(DateTime.Parse(condition.DetectionTimeEnd)) + 86400000;
                        if (timeEnd < timeStart)
                        {
                            showDialog("开始日期不能小于结束日期");
                            return;
                        }
                    }
                }
               
                List<UploadModel> ums = historyWindowService.queryAllUploadModel(Condition, -1);
                if (ums == null || ums.Count <= 0)
                {
                    MessageBox.Show("请选择数据导出");
                    return;
                }
                bool success = ExportExcel.exportExcel(ums.ToArray(), file);
                if (success)
                {
                    showInfo("导出excel成功");
                }
                else {
                    showWarning("导出excel失败");
                }

            }
        }
        /// <summary>
        /// 打印数据
        /// </summary>
        /// <param name="ilists"></param>
        private void print(Collection<Object> ilists)
        {
            List<UploadModel> ums = getSelectData(ilists);
            if (ums == null || ums.Count <= 0)
            {
                showDialog("请选择数据进行打印");
                return;
            }

            foreach (var item in ums)
            {
                UploadModel model = historyWindowService.queryUploadModelPoint(item);
                ReportUtil.printReport(model, () => { showInfo("打印成功"); }, () => { showWarning("打印失败"); });
            }
        }
        private List<UploadModel> getSelectData(Collection<Object> ilists)
        {
            if (ilists == null || ilists.Count <= 0)
            {
                return new List<UploadModel>();
            }
            return ilists.Cast<UploadModel>().ToList();
        }

    }
}
