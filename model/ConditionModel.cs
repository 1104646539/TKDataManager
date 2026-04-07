using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDataManager.model
{
    public class ConditionModel : BindableBase
    {
        /// <summary>
        /// 姓名
        /// </summary>
        private string patientName;

        public string PatientName
        {
            get { return patientName; }
            set { SetProperty(ref patientName,value); }
        }
        /// <summary>
        /// 医院条码
        /// </summary>
        private string lisBarcode;

        public string LisBarcode
        {
            get { return lisBarcode; }
            set { SetProperty(ref lisBarcode, value); }
        }
        /// <summary>
        /// 自带条码
        /// </summary>
        private string barcode;

        public string Barcode
        {
            get { return barcode; }
            set { SetProperty(ref barcode, value); }
        }
        /// <summary>
        /// 判定结果
        /// </summary>
        private string[] detectionResults;

        public string[] DetectionResults 
        {
            get { return detectionResults; }
            set { SetProperty(ref detectionResults, value); }
        }
      
        /// <summary>
        /// 是否使用 检测时间 检索
        /// </summary>
        private bool detectionTimeEnable;

        public bool DetectionTimeEnable
        {
            get { return detectionTimeEnable; }
            set { SetProperty(ref detectionTimeEnable, value); }
        }
        /// <summary>
        /// 是否使用 检测结果 检索
        /// </summary>
        private bool detectionResultEnable;

        public bool DetectionResultEnable
        {
            get { return detectionResultEnable; }
            set { SetProperty(ref detectionResultEnable, value); }
        }
      
        /// <summary>
        /// 检测时间开始
        /// </summary>
        private string detectionTimeStart;

        public string DetectionTimeStart
        {
            get { return detectionTimeStart; }
            set { SetProperty(ref detectionTimeStart, value); }
        }
        /// <summary>
        /// 检测时间结束
        /// </summary>
        private string detectionTimeEnd;

        public string DetectionTimeEnd
        {
            get { return detectionTimeEnd; }
            set { SetProperty(ref detectionTimeEnd, value); }
        }


        /// <summary>
        /// 所有的判定结果类型
        /// </summary>
        public static string[] AllDetectionResults = new string[] {"阴性","阳性","样本异常","无效" };
        /// <summary>
        /// 所有的判定结果类型
        /// </summary>
        public static string[] AllDetectionResults2 = new string[] { "阴性", "阳性", "样本异常", "无效" };
    }
}
