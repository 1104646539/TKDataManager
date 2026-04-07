using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.converter;
using TKDataManager.model;

namespace TKDataManager.util
{
    internal class ExportExcel
    {
        static string[] titles = new string[] { "编号", "条码", "项目名", "项目代码", "姓名", "性别", "年龄", "T(Hb)", "C(Hb)", "T/C(Hb)", "浓度(Hb)", "浓度单位(Hb)", "T(Tf)", "C(Tf)", "T/C(Tf)", "浓度(Tf)", "浓度单位(Tf)", "结果判定",  "检测时间" };

        //导出到Excel
        public static bool exportExcel(UploadModel[] ums, string filePath)
        {
            if (ums == null || ums.Length <= 0)
            {
                return false;
            }
            //if (!new FileInfo(filePath).Exists)
            //{
            //    new FileInfo(filePath).Create();
            //}

            var newFile = @filePath;
            //转换
            var contents = transition(ums);

            using (var fs = new FileStream(newFile, FileMode.Create, FileAccess.Write))
            {
                IWorkbook workbook = new XSSFWorkbook();
                var rowIndex = 0;
                ISheet sheet1 = workbook.CreateSheet("Sheet1");
                

                //标题格式
                IFont titleFont = workbook.CreateFont();
                titleFont.Boldweight = (Int16)FontBoldWeight.Bold;
                titleFont.FontHeight = 28;

                ICellStyle titleStyle =workbook.CreateCellStyle();
                titleStyle.SetFont(titleFont);
                titleStyle.Alignment = HorizontalAlignment.CenterSelection;

                //内容头格式
                IFont headerFont = workbook.CreateFont();
                headerFont.FontHeight = 14;

                ICellStyle headerStyle = workbook.CreateCellStyle();
                headerStyle.SetFont(headerFont);
                headerStyle.Alignment = HorizontalAlignment.CenterSelection;

                //内容格式
                IFont contentFont = workbook.CreateFont();
                contentFont.FontHeight = 12;

                ICellStyle contentStyle = workbook.CreateCellStyle();
                contentStyle.Alignment = HorizontalAlignment.Center;

                //标题
                var rowTitle = sheet1.CreateRow(rowIndex);
                rowIndex += 2;
                var titleCell = rowTitle.CreateCell(0);
                CellRangeAddress region = new CellRangeAddress(0, 0, 0, 13);
                sheet1.AddMergedRegion(region);

                titleCell.SetCellValue("检测结果报告");
                titleCell.CellStyle = titleStyle;

                //内容头
                var headerRow =sheet1.CreateRow(rowIndex);
                rowIndex++;
                for (int i = 0; i < titles.Length; i++)
                {
                    var cell = headerRow.CreateCell(i);
                    cell.SetCellValue(titles[i]);
                    cell.CellStyle = headerStyle;
                }
       
                //内容
                for (int i = 0; i < ums.Length; i++)
                {
                    var row = sheet1.CreateRow(rowIndex);
                    for (int j = 0; j < titles.Length; j++)
                    {
                        var cell = row.CreateCell(j);
                        cell.CellStyle = contentStyle;
                        cell.SetCellValue(contents[i][j]);
                    }
                    rowIndex++;
                }
                workbook.Write(fs);
            }

            return true;
        }
           /// <summary>
           /// 把 模型转换为可以直接写入的列表形式
           /// </summary>
           /// <param name="ums"></param>
           /// <returns></returns>
        private static List<List<string>> transition(UploadModel[] ums)
        {
            List<List<string>> contents = new List<List<string>>();
            if (ums == null || ums.Length <= 0)
            {
                return contents;
            }
            DateConverter dateConverter = new DateConverter();
           

            for (int i = 0; i < ums.Length; i++)
            {
                List<string> list = new List<string>();
                UploadModel um= ums[i];
                list.Add(um.detectionNum ?? "-");
                list.Add(um.lisBarcode ?? "-");
                //list.Add(um.patient==null?"-":um.patient.patientNum ?? "-");
                list.Add(um.project == null ? "-" : um.project.projectName ?? "-");

                list.Add(um.project == null  ? "-" : um.project.code ?? "-");
                list.Add(um.patient == null ? "-" : um.patient.patientName ?? "-");
                list.Add(um.patient == null ? "-" : um.patient.patientSex ?? "-");
                list.Add(um.patient == null ? "-" : um.patient.patientAge ?? "-");

                list.Add(um.t ?? "-");
                list.Add(um.c ?? "-");
                list.Add(um.dr ?? "-");
                list.Add(um.concentration ?? "-");
                list.Add(um.project == null ? "-" : um.project.concentrateUnit ?? "-");

                if (um.project != null && ToolUtils.isDoubleCard(um.project.code))
                {
                    list.Add(um.t2 ?? "-");
                    list.Add(um.c2 ?? "-");
                    list.Add(um.dr2 ?? "-");
                    list.Add(um.concentration2 ?? "-");
                    list.Add(um.project == null ? "-" : um.project.concentrateUnit2 ?? "-");
                }
                else {
                    list.Add("-");
                    list.Add("-");
                    list.Add("-");
                    list.Add("-");
                    list.Add("-");
                }

                list.Add(um.detectionResult ?? "-");
                if (um.detectionTime == null || um.detectionTime.Equals(""))
                {
                    list.Add("-");
                }
                else
                {
                    list.Add(ToolUtils.ConvertLongToDateTime(long.Parse(um.detectionTime)));
                }
                contents.Add(list);
            }
            return contents;
        }
    }
}
