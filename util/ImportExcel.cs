using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using TKDataManager.model;
using TKDataManager.sql;
using TKDataManager.util;
namespace TKDataManager.util
{
    /**
     * 
     * 使用npoi实现
     * 
     **/
    class ImportExcel
    {
        private string fileName = null; //文件名  
        private IWorkbook workbook = null;
        private FileStream fs = null;
        private bool disposed;


        public ImportExcel(string fileName)//构造函数，读入文件名  
        {
            this.fileName = fileName;
            disposed = false;
        }

        public void importExcel()
        {
            ISheet sheet = null;
            fs = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            workbook = WorkbookFactory.Create(fs);
            sheet = workbook.GetSheetAt(0);

            if (sheet != null)
            {
                IRow firstRow = sheet.GetRow(0);
                int cellCount = firstRow.LastCellNum;

                for (int i = 1; i < sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    ICell cellBarCode = row.GetCell(1);
                    ICell cellName = row.GetCell(2);
                    ICell cellGender = row.GetCell(3);
                    ICell cellAge = row.GetCell(4);
                    Log.info("cellBarCode=" + cellBarCode.StringCellValue + " " + "cellName=" + cellName.StringCellValue + " "
                        + "cellGender=" + cellGender.StringCellValue + " " + "cellAge=" + cellAge.StringCellValue + " ");
                    if (cellBarCode.StringCellValue != null)
                    {
                        //根据条码找到result表记录，更改里面的patient
                        //List<UploadModel> ums = SqlHelper.getInstance().queryAllUploadModelForBarCode(cellBarCode.StringCellValue);

                        //for (int j = 0; j < ums.Count; j++)
                        //{
                        //UploadModel um = ums[j];
                        //UploadModel.PatientModel pm = um.patient;

                        //pm.patientName = cellName.StringCellValue;
                        //pm.patientAge = cellAge.StringCellValue;
                        //pm.patientSex = cellGender.StringCellValue;

                        //SqlHelper.getInstance().Update(pm);

                        //pm.id = um.patientId;
                        //um.patient = pm;

                        //SqlHelper.getInstance().Update(um);

                        //直接找到patient表条码匹配的内容，更改即可
                        List<UploadModel.PatientModel> pms = SqlHelper.getInstance().queryPatientForBarCode(cellBarCode.StringCellValue);

                            for (int j = 0; j < pms.Count; j++)
                            {

                                UploadModel.PatientModel pm = pms[j];

                                pm.patientName = cellName.StringCellValue;
                                pm.patientAge = cellAge.StringCellValue;
                                pm.patientSex = cellGender.StringCellValue;

                                SqlHelper.getInstance().Update(pm);

                            }
                    }
                }
            }
        }
    }
}
