using Newtonsoft.Json;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace TKDataManager.model
{
    [SugarTable("test_result")]
    public class UploadModel : INotifyPropertyChanged
    {

        [SugarColumn(IsPrimaryKey = true, IsIdentity = true), JsonIgnore]
        public int id { get; set; }
        [JsonIgnore]
        public int uid { get; set; }
        /**
         * t
         */
        [JsonIgnore]
        public string _t;
        [SugarColumn(ColumnName = "result_t"), JsonProperty("result_t")]
        public string t
        {
            get
            {
                return _t;
            }
            set
            {
                _t = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("t"));
                }
            }
        }
        /**
         * c
         */
        [JsonIgnore]
        public string _c;
        [SugarColumn(ColumnName = "result_c"), JsonProperty("result_c")]
        public string c
        {
            get
            {
                return _c;
            }
            set
            {
                _c = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("c"));
                }
            }
        }

        /**
         * t/c
         */
        [JsonIgnore]
        public string _dr;
        [SugarColumn(ColumnName = "result_tc"), JsonProperty("result_tc")]
        public string dr
        {
            get
            {
                return _dr;
            }
            set
            {
                _dr = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("dr"));
                }
            }
        }
        /**
    * t2
    */
        [JsonIgnore]
        public string _t2;
        [SugarColumn(ColumnName = "result_t2"), JsonProperty("result_t2")]
        public string t2
        {
            get
            {
                return _t2;
            }
            set
            {
                _t2 = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("t2"));
                }
            }
        }
        /**
         * c2
         */
        [JsonIgnore]
        public string _c2;
        [SugarColumn(ColumnName = "result_c2"), JsonProperty("result_c2")]
        public string c2
        {
            get
            {
                return _c2;
            }
            set
            {
                _c2 = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("c2"));
                }
            }
        }

        /**
         * t2/c2
         */
        [JsonIgnore]
        public string _dr2;
        [SugarColumn(ColumnName = "result_tc2"), JsonProperty("result_tc2")]
        public string dr2
        {
            get
            {
                return _dr2;
            }
            set
            {
                _dr2 = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("dr2"));
                }
            }
        }

        /**
         * 浓度
         */
        [JsonIgnore]
        public string _concentration;
        [SugarColumn(ColumnName = "result_concentration"), JsonProperty("result_concentration")]
        public string concentration
        {
            get
            {
                return _concentration;
            }
            set
            {
                _concentration = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("concentration"));
                }
            }
        }
        /**
        * 浓度
        */
        [JsonIgnore]
        public string _concentration2;
        [SugarColumn(ColumnName = "result_concentration2"), JsonProperty("result_concentration2")]
        public string concentration2
        {
            get
            {
                return _concentration2;
            }
            set
            {
                _concentration2 = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("concentration2"));
                }
            }
        }

        [JsonIgnore]
        public bool _isSelect;
        [SugarColumn(IsIgnore = true), JsonIgnore]
        public bool isSelect
        {
            get
            {
                return _isSelect;
            }
            set
            {
                _isSelect = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("isSelect"));
                }
            }
        }
        /**
         * 检测卡卡号
         */
        [SugarColumn(IsIgnore = true), JsonIgnore]
        public String testCardNum { get; set; }
        /**
         * 当前检测卡的状态
         */
        [SugarColumn(IsIgnore = true), JsonIgnore]
        public int testCardStatus { get; set; }
        /**
         * 检测结果判定
         */
        [JsonIgnore]
        public string _detectionResult;

        [SugarColumn(ColumnName = "result_detection_result"), JsonProperty("result_detection_result")]
        public string detectionResult
        {
            get
            {
                return _detectionResult;
            }
            set
            {
                _detectionResult = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("detectionResult"));
                }
            }
        }
        /**
         * 检测时间
         */
        //[SugarColumn(IsIgnore = true)]
        [JsonIgnore]
        public string _detectionTime;
        [SugarColumn(ColumnName = "result_detection_time"), JsonProperty("result_detection_time")]
        public string detectionTime
        {
            get
            {
                return _detectionTime;
            }
            set
            {
                _detectionTime = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("detectionTime"));
                }
            }
        }
        /**
         * 检测时间
         */
        //[SugarColumn(IsIgnore = true)]
        [JsonIgnore]
        public string _createTime;
        [SugarColumn(ColumnName = "result_create_time"), JsonProperty("result_create_time")]
        public string createTime
        {
            get
            {
                return _createTime;
            }
            set
            {
                _createTime = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("createTime"));
                }
            }
        }
        /**
         *编号 
         */
        [JsonIgnore]
        public string _detectionNum;
        [SugarColumn(ColumnName = "result_detection_num"), JsonProperty("result_detection_num")]
        public string detectionNum
        {
            get
            {
                return _detectionNum;
            }
            set
            {
                _detectionNum = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("detectionNum"));
                }
            }
        }
        [JsonIgnore]
        public ProjectModel _project;
        [SugarColumn(IsIgnore = true)]
        public ProjectModel project
        {
            get
            {
                return _project;
            }
            set
            {
                _project = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("project"));
                }
            }
        }
        [JsonIgnore]
        public PatientModel _patient;
        public event PropertyChangedEventHandler PropertyChanged;
        [SugarColumn(IsIgnore = true)]
        public PatientModel patient
        {
            get
            {
                return _patient;
            }
            set
            {
                _patient = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("patient"));
                }
            }
        }
        [SugarColumn(ColumnName = "points_id"), JsonIgnore]
        public int pointsId { get; set; }
        [SugarColumn(IsIgnore = true), JsonProperty("result_points")]
        public string points { get; set; }
        [SugarColumn(IsIgnore = true), JsonIgnore]
        public Point point { get; set; }


        [SugarColumn(ColumnName = "project_id"), JsonIgnore]
        public int projectId { get; set; }
        [SugarColumn(ColumnName = "patient_id"), JsonIgnore]
        public int patientId { get; set; }
        [JsonIgnore]
        public string inspectDate { get; set; }
        [JsonIgnore, SugarColumn(IsIgnore = true)]
        public string _doctor { get; set; }
        [SugarColumn(ColumnName = "doctor"), JsonIgnore]
        public string doctor
        {
            get
            {
                return _doctor;
            }
            set
            {
                _doctor = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("doctor"));
                }
            }
        }
        [JsonIgnore]
        public string patienBirthday { get; set; }
        /// <summary>
        /// 医院条码
        /// </summary>

        [JsonIgnore]
        public string _lisBarcode;
        [SugarColumn(ColumnName = "lis_barcode")]
        public string lisBarcode
        {
            get { return _lisBarcode; }
            set
            {
                _lisBarcode = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("lisBarcode"));
                }
            }
        }
        /// <summary>
        /// 是否上传
        /// </summary>
        [JsonIgnore]
        public bool _isUpload;
        [JsonIgnore, SugarColumn(ColumnName = "is_upload")]
        public bool isUpload
        {
            get { return _isUpload; }
            set
            {
                _isUpload = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("isUpload"));
                }
            }
        }
        [SugarTable("test_project")]
        public class ProjectModel
        {
            public ProjectModel() { }
            [SugarColumn(IsPrimaryKey = true, IsIdentity = true), JsonIgnore]
            public int id { get; set; }
            /**
             * 项目名
             */
            [JsonProperty("project_name"), SugarColumn(ColumnName = "project_name")]
            public String projectName { get; set; }
            /**
             * 项目缩写
             */
            [JsonProperty("project_code"), SugarColumn(ColumnName = "project_code")]

            public String code { get; set; }
            /**
             * 临界值
             */
            [SugarColumn(ColumnName = "project_ljz"), JsonProperty("project_ljz")]
            public string ljz { get; set; }
      
            /**
             * 浓度单位
             */
            [JsonProperty("project_concentrate_unit"), SugarColumn(ColumnName = "project_concentrate_unit")]
            public String concentrateUnit { get; set; }
            /**
             * 临界值
             */
            [SugarColumn(ColumnName = "project_ljz2"), JsonProperty("project_ljz2")]
            public string ljz2 { get; set; }

            /**
             * 浓度单位
             */
            [JsonProperty("project_concentrate_unit2"), SugarColumn(ColumnName = "project_concentrate_unit2")]
            public String concentrateUnit2 { get; set; }
            ///**
            // * 批号
            // */
            // [ SugarColumn(ColumnName = "batch_number")]
            //public String batchNumber{get;set;}
            /**
             * 识别码
             */
            //[SugarColumn(IsIgnore = true)]
            //public String identifierCode{get;set;}

            ///**
            // * A1
            // */
            //[SugarColumn(ColumnName = "A1", ColumnDataType = "varchar")]
            //public string A1 {get;set;}

            ///**
            // * A2
            // */
            //[SugarColumn(ColumnName = "A2", ColumnDataType = "varchar")]
            //public string A2 {get;set;}

            ///**
            // * X0
            // */
            //[SugarColumn(ColumnName = "X0", ColumnDataType = "varchar")]
            //public string X0 {get;set;}

            ///**
            // * P
            // */
            //[SugarColumn(ColumnName = "P", ColumnDataType = "varchar")]
            //public string P {get;set; }

            ///**
            // * 峰宽
            // */
            // [ SugarColumn(ColumnName = "project_name")]
            //public int peakWidth{get;set;}

            ///**
            // * 间距
            // */
            //[SugarColumn(ColumnName = "project_name")]
            //public int peakDistance{get;set;}
            /**
             * 扫描起点
             */
            //[SugarColumn(ColumnName = "project_name")]
            //public int scanStart{get;set;}
            ///**
            // * 扫描终点
            // */
            //[SugarColumn(ColumnName = "project_name")]
            //public int scanEnd{get;set;}

            /**
             * 可见性   1，可见 带批号的检测用的
             * 0，不可见 不带批号的默认参数
             */
            [SugarColumn(IsIgnore = true), JsonIgnore]
            public int isVisibility { get; set; }

        }
        [SugarTable("test_patient")]
        public class PatientModel
        {
            public PatientModel() { }
            [SugarColumn(IsPrimaryKey = true, IsIdentity = true), JsonIgnore]
            public int id { get; set; }
            [JsonProperty("patient_name"), SugarColumn(ColumnName = "patient_name")]
            public string patientName { get; set; }
            [JsonProperty("patient_gender"), SugarColumn(ColumnName = "patient_gender")]
            public String patientSex { get; set; }
            [JsonProperty("patient_age"), SugarColumn(ColumnName = "patient_age")]
            public String patientAge { get; set; }
            /// <summary>
            /// 自带条码
            /// </summary>
            [JsonProperty("patient_num"), SugarColumn(ColumnName = "patient_num")]
            public String patientNum { get; set; }
            public override string ToString()
            {
                return JsonConvert.SerializeObject(this);
            }
        }

        [SugarTable("test_point")]
        public class Point
        {
            public Point() { }
            [SugarColumn(IsPrimaryKey = true, IsIdentity = true), JsonIgnore]
            public int id { get; set; }
            [SugarColumn(ColumnName = "result_point"), JsonIgnore]
            public String point { get; set; }
            public Point(string point)
            {
                this.point = point;
            }
            public override string ToString()
            {
                return JsonConvert.SerializeObject(this);
            }
        }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this);
        }


    }
}
