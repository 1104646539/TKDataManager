using Newtonsoft.Json;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDataManager.model
{

    
    public class PatientInfo
    {

        public string patient_name { get; set; }
        public string patient_gender { get; set; }
        public string patient_age { get; set; }
        /// <summary>
        /// 条码
        /// </summary>
        public string qrcode { get; set; }
        ///// <summary>
        ///// 编号
        ///// </summary>
        //public string result_detection_num { get; set; }
        ///// <summary>
        ///// 检测医生
        ///// </summary>
        //public string detection_doctor { get; set; }


        public override string ToString()
        {
            return JsonConvert.SerializeObject(this); ; 
        }
    }
}
