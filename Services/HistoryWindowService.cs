using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.model;
using TKDataManager.sql;
using TKDataManager.util;

namespace TKDataManager.Services
{
    public interface IHistoryWindowService
    {
        List<UploadModel> queryAllUploadModel(ConditionModel condition, int curPage);
        int queryCountUploadModle(ConditionModel condition);
        UploadModel queryUploadModelPoint(UploadModel um);
        void update(ref List<UploadModel> ums, string patientName, string patientAge, string patientGender, string barCode, string patientLisBarCode, string doctor,string detectionNumber);
        bool UpdateUploadModel(UploadModel um);
    }

    public class HistoryWindowService : IHistoryWindowService
    {
        public List<UploadModel> queryAllUploadModel(ConditionModel condition, int curPage)
        {
            Expression<Func<UploadModel, bool>> exp = getExpression(condition);
            return SqlHelper.getInstance().queryAllUploadModel(exp, curPage);
        }
        public Expression<Func<UploadModel, bool>> getExpression(ConditionModel condition)
        {
            Expression<Func<UploadModel, bool>> exp = null;
            if (condition != null)
            {
                long timeStart = string.IsNullOrEmpty(condition.DetectionTimeStart) ? 0 : ToolUtils.DateTimeToTimestamp(DateTime.Parse(condition.DetectionTimeStart));
                long timeEnd = string.IsNullOrEmpty(condition.DetectionTimeEnd) ? 0 : ToolUtils.DateTimeToTimestamp(DateTime.Parse(condition.DetectionTimeEnd)) + 86400000;

                exp = Expressionable.Create<UploadModel>() //创建表达式
                .AndIF(!string.IsNullOrEmpty(condition.PatientName), it => it.patient.patientName.Contains(condition.PatientName))
                .AndIF(!string.IsNullOrEmpty(condition.LisBarcode), it => it.lisBarcode.Contains(condition.LisBarcode))
                .AndIF(!string.IsNullOrEmpty(condition.Barcode), it => it.patient.patientNum.Contains(condition.Barcode))
                .AndIF(condition.DetectionResultEnable && condition.DetectionResults != null && condition.DetectionResults.Length > 0, it => condition.DetectionResults.Contains(it.detectionResult))
                .AndIF(condition.DetectionTimeEnable && timeStart > 0, it => (string.IsNullOrEmpty(it.detectionTime) ? 0 : long.Parse(it.detectionTime)) >= timeStart)
                .AndIF(condition.DetectionTimeEnable && timeEnd > 0, it => (string.IsNullOrEmpty(it.detectionTime) ? 0 : long.Parse(it.detectionTime)) <= timeEnd)
                .ToExpression();
            }
            return exp;
        }
        /// <summary>
        /// 更新UploadModel 
        /// </summary>
        /// <param name="um"></param>
        /// <param name="barcodeMatch"></param>
        /// <returns></returns>
        public bool UpdateUploadModel(UploadModel um)
        {
            if (um == null)
            {
                return false;
            }
            int row = SqlHelper.getInstance().UpdateUploadModelExceptPatientInfo(um);

            //if (barcodeMatch)
            //{
            //    row= SqlHelper.getInstance().UpdateUploadModelExceptPatientInfo(um, (it)=> it.patient.patientNum == um.patient.patientNum);
            //}
            //else {
            //    row = SqlHelper.getInstance().UpdateUploadModelExceptPatientInfo(um, (it) => it.lisBarcode == um.patient.patientNum);
            //}

            Log.info("UpdateUploadModel" + " row=" + row);
            if (row > 0)
            {
                return true;
            }

            return false;
        }
        //更新数据
        public void update(ref List<UploadModel> ums, string patientName, string patientAge, string patientGender, string barCode, string patientLisBarCode, string doctor, string detectionNumber)
        {
            if (ums == null)
            {
                return;
            }
            foreach (UploadModel uploadModel in ums)
            {
                if (uploadModel != null)
                {
                    UploadModel.PatientModel patient = uploadModel.patient;
                    if (patient == null)
                    {
                        patient = new UploadModel.PatientModel();

                    }
                    patient.patientName = patientName;
                    patient.patientAge = patientAge;
                    patient.patientSex = patientGender;
                    patient.patientNum = barCode;
                    if (uploadModel.patient == null)
                    {
                        SqlHelper.getInstance().Add(patient);
                        uploadModel.patientId = patient.id;
                    }
                    else
                    {
                        SqlHelper.getInstance().Update(patient);
                    }
                    patient.id = uploadModel.patientId;
                    uploadModel.patient = patient;
                    uploadModel.lisBarcode = patientLisBarCode;
                    uploadModel.doctor = doctor;
                    uploadModel.detectionNum = detectionNumber;
                }
                SqlHelper.getInstance().Update(uploadModel);
                Log.info("saveInfo 保存成功");
            }

        }
        public int queryCountUploadModle(ConditionModel condition)
        {
            Expression<Func<UploadModel, bool>> exp = getExpression(condition);
             return SqlHelper.getInstance().queryCountUploadModle(exp);
        }

        /// <summary>
        /// 获取单个完整的结果
        /// </summary>
        /// <param name="um"></param>
        /// <returns></returns>
        public UploadModel queryUploadModelPoint(UploadModel um)
        {
            return SqlHelper.getInstance().queryUploadModelPoint(um);
        }
    }
}
