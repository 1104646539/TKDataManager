using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.model;

namespace TKDataManager.util
{
    class PDFUtil
    {
        public PDFUtil() {
            
        }
        PdfDocument document;
        PdfPage page;
        XGraphics gfx;
        int cur_x;
        int cur_y;

        int margin_left_right = 20;//左右边距
        int margin_top_bottom = 20;//上下边距

        XColor colorTheme;
        XColor colorGray;
        XColor colorBlack;
        System.Drawing.Text.PrivateFontCollection pfcFonts;
        XPdfFontOptions options;
        string fontName ="STSONG";

        public void createPDF(string filePath,UploadModel um) {

            //1. 定义文档对象
               document = new PdfDocument();
            //2. 新增一页
               page = document.AddPage();
            // 设置纸张大小
              page.Size = PageSize.A4;
            //3. 创建一个绘图对象
               gfx = XGraphics.FromPdfPage(page);

            //定制化内容开始
              cur_x = 0 + margin_left_right;
              cur_y = 0 + margin_top_bottom;


            //pfcFonts = new System.Drawing.Text.PrivateFontCollection();
            //string strFontPath = Directory.GetCurrentDirectory()+"/STSONG.TTF";//字体设置
            //pfcFonts.AddFontFile(strFontPath);


            options = new XPdfFontOptions(PdfFontEncoding.Unicode, PdfFontEmbedding.Always);


            //画笔
            colorTheme = XColor.FromArgb(0x37, 0x00, 0xb3);
             colorGray = XColor.FromArgb(0x99, 0x99, 0x99);
             colorBlack = XColor.FromArgb(0x00, 0x00, 0x00);

            //绘制标题
            drawTitle(gfx, um);
            //绘制个人信息表格
            drawPatientInfo(gfx,um);
            //绘制表格
            drawChart(gfx,um);
            //绘制结果判定规则
            drawResultDetermine(gfx,um);
            //绘制医生签名区
            drawDoctor(gfx,um);
            //绘制建议区
            drawSuggestions(gfx,um);
            
            document.Save(filePath);
        }
        /**
         *
         * 建议提示区
         *
         **/
        private void drawSuggestions(XGraphics gfx, UploadModel um)
        {
            cur_y += 30;
            string text = "";
            XFont fontTitle = new XFont(fontName, 16, XFontStyle.Regular);
            XSize xSizeTitle = gfx.MeasureString(text, fontTitle, XStringFormats.Center);
            XFont fontContent = new XFont(fontName, 12, XFontStyle.Regular);
            XSize xSizeContent = gfx.MeasureString(text, fontContent, XStringFormats.Center);

            text = "检测意义";
            xSizeTitle = gfx.MeasureString(text, fontTitle, XStringFormats.Center);
            gfx.DrawString(text, fontTitle, XBrushes.Black, new XRect(margin_left_right, cur_y,
               page.Width- margin_left_right*2, xSizeTitle.Height), XStringFormats.Center);
            cur_y += (int)xSizeTitle.Height+5;

            text = "便潜血试验定量检测，能够早期发现肠道问题，较早期发现结肠癌和癌前病变，使疾病在可治愈阶段得到\n根治，从而减少结肠癌的发病率和死亡率。";
            drawTextAutoLine(gfx,text);

            text = "温馨提示";
            xSizeTitle = gfx.MeasureString(text, fontTitle, XStringFormats.Center);
            gfx.DrawString(text, fontTitle, XBrushes.Black, new XRect(margin_left_right, cur_y,
               page.Width - margin_left_right * 2, xSizeTitle.Height), XStringFormats.Center);
            cur_y += (int)xSizeTitle.Height + 5;

            text = "1、检测结果呈现阳性，说明您的肠道有出血，应引起高度重视，引发肠道出血的原因有（溃疡性结肠炎，\n痔疮，肠道息肉、腺瘤肠道癌肿以及不明原因出血）请尽快到医院做肠镜做进一步确诊。\n2、检测结果呈阴性，建议每年度参加检查，如有自我感觉的症状时，请及早到医院就医。";
            drawTextAutoLine(gfx, text);


            //text = "便潜血试验定量检测，能够早期发现肠道问题，较早期发现结肠癌和癌前病变，使疾病在可治愈阶段得到根治，从而减少结肠癌的发病率和死亡率。";
            //xSizeContent = gfx.MeasureString(text, fontContent, XStringFormats.Center);
            //gfx.DrawString(text, fontContent, XBrushes.Black, new XRect(margin_left_right, cur_y,
            //  page.Width - margin_left_right * 2, 200), XStringFormats.Center);
            //cur_y += (int)xSizeContent.Height + 2;

            //text = "温馨提示";
            //xSizeTitle = gfx.MeasureString(text, fontTitle, XStringFormats.Center);
            //gfx.DrawString(text, fontTitle, XBrushes.Black, new XRect(margin_left_right, cur_y,
            //   page.Width - margin_left_right * 2, xSizeTitle.Height), XStringFormats.Center);
            //cur_y += (int)xSizeTitle.Height + 2;

            //text = "1、检测结果呈现阳性，说明您的肠道有出血，应引起高度重视，引发肠道出血的原因有（溃疡性结肠炎，痔疮，肠道息肉、腺瘤肠道癌肿以及不明原因出血）请尽快到医院做肠镜做进一步确诊。\n2、检测结果呈阴性，建议每年度参加检查，如有自我感觉的症状时，请及早到医院就医。";
            //xSizeContent = gfx.MeasureString(text, fontContent, XStringFormats.Center);
            //gfx.DrawString(text, fontContent, XBrushes.Black, new XRect(margin_left_right, cur_y,
            //  page.Width - margin_left_right * 2, xSizeContent.Height), XStringFormats.Center);
            //cur_y += (int)xSizeContent.Height + 2;

        }

        private void drawTextAutoLine(XGraphics gfx, string text)
        {
            XTextFormatter tf = new XTextFormatter(gfx);
            XFont fontContent = new XFont(fontName, 12, XFontStyle.Regular);
            XSize xSizeContent = gfx.MeasureString(text, fontContent, XStringFormats.Center);

            int cnt = 0;
            int height = 0;

            for (int i = 0; i < text.Length; i++)
            {
                XSize xsize = gfx.MeasureString(text.Substring(0, i + 1), fontContent, XStringFormats.TopLeft);
                double width = xsize.Width;
                if (width >= page.Width - 2 * margin_left_right)
                {
                    cnt = i; //表示一行可以放多少个汉字。
                    height = (int)xsize.Height;
                    break;
                }
            }
            cnt = cnt > 0 ? cnt : text.Length;//每一行多少汉字


            int row = text.Length / cnt;
            if (row * cnt < text.Length) {
                row += 1;
            }

            tf.DrawString(text, fontContent, XBrushes.Black, new XRect(margin_left_right, cur_y,
               page.Width - margin_left_right * 2, row * (height + 5)), XStringFormats.TopLeft);

            cur_y += row * (height+5);
        }

            /**
    * 
    * 医生签名区
    * 
    **/
            private void drawDoctor(XGraphics gfx, UploadModel um)
        {
            int lineWidth= 100;
            cur_y += 50;
            string text = "检测医生:" ;
            XFont font = new XFont(fontName, 12, XFontStyle.Regular);
            XSize xSize = gfx.MeasureString(text, font, XStringFormats.CenterLeft);
            
            gfx.DrawString(text, font, XBrushes.Black, new XRect(page.Width-margin_left_right-xSize.Width- lineWidth, cur_y,
               xSize.Width, xSize.Height), XStringFormats.Center);

            cur_y += 10;
            XPen pen = new XPen(colorBlack, 1);
            gfx.DrawLine(pen, page.Width - margin_left_right- lineWidth, cur_y, page.Width - margin_left_right,cur_y);

        }

        /**
* 
* 结果判定规则
* 
**/
        private void drawResultDetermine(XGraphics gfx, UploadModel um)
        {
            cur_y += 20;

            string ljz = "";
            if (um.project != null && um.project.ljz != null)
            {
                ljz = um.project.ljz;
            }
            string concentrateUnit = "";
            if (um.project != null && um.project.concentrateUnit != null)
            {
                concentrateUnit = um.project.concentrateUnit;
            }
            int con = 0;
            if ( um.concentration != null)
            {
                con = int.Parse(um.concentration);
            }

            string text = "阳性参考值:"+ljz+concentrateUnit;
            XFont font = new XFont(fontName, 12, XFontStyle.Regular);
            XSize xSize = gfx.MeasureString(text, font, XStringFormats.CenterLeft);

           
            gfx.DrawString(text, font, XBrushes.Black, new XRect(margin_left_right , cur_y,
               xSize.Width, xSize.Height), XStringFormats.Center);

            cur_y += (int)xSize.Height + 3;

            XPen pen = new XPen(colorBlack, 1);
            gfx.DrawLine(pen, margin_left_right,  cur_y, page.Width- margin_left_right , cur_y);

            string[,] infos = new string[2,4];
            infos[0, 0] = um.project?.projectName+"浓度";
            infos[0, 1] = "≥";
            infos[0, 2] = "" + ljz;
            infos[0, 3] = um.project?.projectName+"阳性";
            infos[1, 0] = "";
            infos[1, 1] = "＜";
            infos[1, 2] = ""+ljz;
            infos[1, 3] = "阴性";
            float[] weights = new float[] { 2, 1, 1, 4 };
            
            drawChartInfo(gfx,infos,weights,false);
            
            cur_y += 10;
            gfx.DrawLine(pen, margin_left_right, cur_y, page.Width - margin_left_right, cur_y);
            cur_y += 2;
            text = "检测结果："+ con + concentrateUnit+" "+um.detectionResult;
            xSize = gfx.MeasureString(text, font, XStringFormats.CenterLeft);
            gfx.DrawString(text, font, XBrushes.Black, new XRect(margin_left_right, cur_y,
            xSize.Width, xSize.Height), XStringFormats.Center);
        }

        //距离边框的上下左右的内间距
        int leftMargin_con = 50;
        int rightMargin_con = 20;
        int topMargin_con = 20;
        int bottomMargin_con = 20;
        //整个的高度
        double height_con;
        //整个的宽度
        double width_con;
        //折线图的高度
        double nHeight_con;
        //折线图的宽度
        double nWidth_con;
        double lineHeight_con;
        int rowCount_con = 5;
        int columnCount_con = 0;
        //显示的最大值width_con
        int showMax_con = 500;
        //实际的最大值
        int max_con = 0;
        //姓名
        string patientName_con = "";
        //项目名
        string project_con = "";
        //浓度单位
        string conUnit_con = "";
        /**
         * 柱型的宽度
         */
        private float value_conWidth_con = 40;
        //默认的最小高度
        int value_con = 120;
        //左边view的宽度
        double leftChartWidth_con;


        private void drawChart(XGraphics gfx, UploadModel um)
        {
            cur_y += 10;

            //绘制左边的TC线图
            drawPointChart(gfx, um);
            //绘制右边的浓度图
            drawConChart(gfx,um);

            cur_y += ((int)height_point);
        }

        private void drawPointChart(XGraphics gfx, UploadModel um)
        {

            height_point = 250;
            width_point = (page.Width - margin_left_right * 2) / 2 - 20;
            nHeight_point = height_point - topMargin_point - bottomMargin_point;
            nWidth_point = width_point - leftMargin_point - rightMargin_point;
            lineHeight_point = nHeight_point / rowCount_point;

            updateViewPoint(gfx,um);
        }
        int leftMargin_point = 50;
        int rightMargin_point = 20;
        int topMargin_point = 20;
        int bottomMargin_point = 20;
        //int[] points=new int[]{508, 509, 508, 508, 508, 508, 508, 508, 508, 508, 508, 508, 508, 508, 508, 508, 508, 508, 508, 507, 507, 507, 507, 507, 507, 507, 507, 507, 507, 506, 506, 506, 506, 506, 506, 506, 506, 506, 506, 506, 506, 506, 506, 506, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 504, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 505, 506, 506, 506, 506, 506, 506, 506, 506, 506, 507, 507, 507, 507, 507, 507, 508, 508, 508, 508, 509, 509, 509, 509, 509, 509, 509, 510, 510, 510, 510, 511, 511, 511, 512, 512, 512, 512, 513, 513, 513, 513, 514, 514, 514, 515, 515, 516, 516, 517, 517, 518, 518, 519, 519, 520, 521, 521, 522, 523, 524, 525, 526, 527, 528, 530, 531, 533, 535, 536, 538, 541, 543, 546, 548, 551, 555, 558, 562, 566, 570, 574, 578, 583, 587, 593, 597, 603, 608, 614, 619, 625, 631, 637, 643, 649, 656, 662, 668, 675, 681, 688, 694, 701, 708, 715, 722, 729, 736, 744, 751, 758, 766, 774, 782, 790, 798, 807, 815, 825, 834, 843, 853, 863, 873, 884, 895, 906, 917, 929, 940, 952, 964, 976, 988, 1000, 1011, 1023, 1034, 1045, 1056, 1067, 1077, 1088, 1097, 1106, 1115, 1123, 1132, 1139, 1146, 1152, 1159, 1164, 1169, 1175, 1179, 1184, 1188, 1191, 1195, 1198, 1201, 1204, 1206, 1208, 1209, 1211, 1212, 1214, 1215, 1216, 1217, 1217, 1218, 1219, 1220, 1220, 1220, 1221, 1221, 1221, 1221, 1221, 1220, 1220, 1220, 1219, 1218, 1218, 1217, 1217, 1216, 1215, 1214, 1213, 1211, 1210, 1208, 1207, 1205, 1203, 1202, 1199, 1198, 1195, 1193, 1191, 1189, 1186, 1184, 1181, 1178, 1176, 1172, 1169, 1166, 1163, 1159, 1156, 1152, 1148, 1144, 1140, 1136, 1132, 1127, 1122, 1117, 1112, 1107, 1101, 1095, 1089, 1083, 1077, 1070, 1063, 1057, 1050, 1043, 1036, 1029, 1022, 1015, 1007, 1000, 992, 984, 976, 968, 960, 952, 944, 936, 928, 919, 911, 903, 895, 886, 878, 870, 862, 853, 845, 837, 828, 820, 812, 803, 795, 787, 778, 770, 762, 754, 746, 738, 729, 721, 712, 704, 696, 687, 679, 671, 663, 655, 647, 639, 632, 624, 617, 610, 603, 596, 590, 584, 577, 572, 566, 561, 556, 551, 547, 542, 538, 535, 531, 528, 525, 522, 519, 517, 514, 512, 510, 509, 507, 506, 504, 503, 501, 500, 499, 498, 497, 496, 495, 494, 493, 492, 492, 491, 490, 490, 489, 488, 488, 487, 486, 486, 485, 485, 484, 484, 484, 483, 483, 482, 482, 482, 482, 481, 481, 481, 480, 480, 480, 479, 479, 479, 478, 478, 478, 478, 478, 477, 478, 477, 477, 477, 477, 476, 476, 476, 476, 476, 476, 475, 475, 475, 475, 475, 475, 475, 474, 474, 474, 474, 474, 474, 473, 474, 473, 473, 473, 473, 473, 473, 473, 473, 472, 472, 472, 472, 472, 471, 472, 471, 471, 471, 471, 471, 471, 471, 471, 471, 471, 471, 471, 471, 471, 471, 470, 470, 471, 470, 471, 470, 471, 471, 471, 471, 471, 471, 471, 471, 471, 471, 471, 471, 472, 472, 472, 472, 473, 473, 474, 474, 475, 475, 475, 476, 476, 477, 477, 478, 478, 479, 480, 480, 481, 482, 483, 484, 485, 486, 487, 488, 489, 490, 492, 493, 494, 496, 498, 500, 502, 504, 507, 509, 512, 514, 517, 520, 524, 527, 530, 534, 538, 542, 547, 552, 557, 562, 567, 572, 578, 584, 591, 598, 604, 612, 620, 628, 636, 645, 654, 663, 673, 683, 693, 703, 714, 726, 737, 749, 761, 773, 786, 800, 813, 827, 842, 857, 872, 888, 904, 921, 938, 956, 974, 993, 1013, 1032, 1053, 1075, 1097, 1120, 1144, 1169, 1194, 1220, 1245, 1272, 1298, 1324, 1351, 1378, 1405, 1431, 1458, 1485, 1512, 1539, 1565, 1592, 1617, 1642, 1667, 1691, 1714, 1736, 1757, 1777, 1797, 1815, 1832, 1849, 1864, 1879, 1892, 1905, 1917, 1928, 1937, 1946, 1954, 1960, 1967, 1972, 1976, 1980, 1983, 1986, 1988, 1991, 1992, 1994, 1996, 1997, 1998, 1999, 2000, 2001, 2001, 2002, 2001, 2001, 2001, 2001, 2000, 2000, 2000, 2000, 1999, 1999, 1998, 1998, 1997, 1996, 1996, 1994, 1993, 1992, 1990, 1988, 1986, 1984, 1982, 1980, 1977, 1975, 1972, 1970, 1967, 1964, 1961, 1957, 1953, 1949, 1944, 1940, 1934, 1929, 1922, 1916, 1909, 1902, 1894, 1885, 1876, 1867, 1856, 1845, 1834, 1821, 1809, 1795, 1781, 1767, 1752, 1737, 1722, 1707, 1691, 1676, 1661, 1645, 1629, 1614, 1598, 1582, 1567, 1551, 1536, 1521, 1506, 1491, 1476, 1461, 1447, 1433, 1419, 1405, 1391, 1377, 1363, 1349, 1335, 1321, 1307, 1293, 1279, 1265, 1250, 1236, 1221, 1206, 1191, 1175, 1159, 1142, 1125, 1107, 1088, 1069, 1049, 1028, 1007, 985, 962, 939, 915, 892, 868, 844, 820, 797, 774, 752, 731, 710, 691, 673, 656, 641, 627, 614, 603, 592, 583, 575, 568, 561, 555, 550, 545, 541, 537, 533, 530, 527, 524, 522, 520, 518, 516, 514, 512, 510, 509, 507, 506, 504, 503, 501, 500, 499, 498, 496, 495, 494, 493, 492, 490, 489, 488, 487, 486, 485, 485, 483, 482, 481, 481, 480, 479, 479, 478, 477, 477, 476, 475, 475, 475, 474, 474, 473, 473, 473, 473, 472, 472, 472, 471, 471, 470, 470, 469, 469, 469, 468, 468, 467, 467, 466, 466, 465, 465, 465, 465, 464, 463, 463, 462, 462, 462, 461, 461, 460, 460, 460, 459, 459, 458, 458, 458, 457, 457, 457, 456, 456, 456, 456, 456, 455, 455, 455, 455, 454, 454, 454, 454, 454, 454, 453, 453, 453, 453, 453, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 452, 453, 452, 452, 453, 453, 453, 453, 453, 453, 453, 453, 453, 453, 453, 453, 453, 453, 453, 453, 453, 453, 453, 453, 453, 453, 454, 454, 454, 454, 454, 454, 454, 455, 455, 455, 456, 456, 456, 456, 457, 457, 457, 458, 458, 458, 458, 459, 459, 460, 460, 461, 461, 461, 461, 462, 462, 463, 463, 463, 464, 464, 464, 465, 465, 465, 466, 466, 466, 467, 467, 468, 468, 469, 469, 470, 470, 471, 471, 472, 472, 473, 474, 474, 475, 476, 476, 477, 478, 478, 479, 479, 480};
        int[] points = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        //整个的高度
        double height_point;
        //整个的宽度
        double width_point;
        //折线图的高度
        double nHeight_point;
        //折线图的宽度
        double nWidth_point;

        double lineHeight_point;
        int rowCount_point = 5;
        int columnCount_point = 0;
        //显示的最大值
        int showMax_point = 500;
        //实际的最大值
        int max_point = 0;
        //项目名
        string project_point = "";

        public void updateViewPoint(XGraphics gfx, UploadModel um)
        {
            if (um == null)
            {
                return;
            }
            //将string转换成int[]
            if (um.points != null)
            {
                string[] strs = um.points.Replace("[", "").Replace("]", "").Split(',');
                int[] pos = new int[strs.Length];
                for (int i = 0; i < strs.Length; i++)
                {
                    try
                    {
                        pos[i] = Int32.Parse(strs[i]);
                    }
                    catch
                    {
                        pos[i] = 0;
                    }
                }
                points = pos;
            }


            if (um.project != null)
            {
                project_point = um.project.projectName;
            }
            for (int i = 0; i < points.Length; i++)
            {
                max_point = Math.Max(max_point, points[i]);
            }
            //取最大值1.1倍作为最大y坐标,然后向上取100的倍数
            showMax_point = (int)(max_point * 1.1);
            showMax_point = (((int)(showMax_point / 100)) + 1) * 100;


            DrawFramePoint(gfx,um);

            DrawXLinePoint(gfx, um);

            DrawPointsPoint(gfx, um);

            DrawHintPoint(gfx, um);
        }
    
        private void DrawFramePoint(XGraphics gfx, UploadModel um)
        {
            XPen pen = new XPen(colorGray, 1);
            gfx.DrawRoundedRectangle(pen, new XRect(margin_left_right , cur_y, width_point, height_point), new XSize(5, 5));
        }

        private void DrawHintPoint(XGraphics gfx, UploadModel um)
        {
            //    //绘制项目名
            //    TextBlock tbP = new TextBlock();
            //    tbP.Foreground = new SolidColorBrush(Color.FromRgb(0x66, 0x66, 0x66));
            //    tbP.FontSize = 8;
            //    tbP.Text = "血红蛋白";
            //    tbP.RenderTransform = new RotateTransform(270);
            //    Canvas.SetLeft(tbP, 5);
            //    Canvas.SetTop(tbP, height_point / 2 + 10);
            //    root.Add(tbP);
            string text = project_point;
            XFont font = new XFont(fontName, 6, XFontStyle.Regular);
            XSize xSize = gfx.MeasureString(text, font, XStringFormats.Center);

            double dx = margin_left_right + xSize.Width / 2;
            //先保存画布状态，旋转，绘制文字，在恢复成保持的状态
            XGraphicsState xs = gfx.Save();
            gfx.TranslateTransform(10, cur_y + height_point / 2);
            gfx.RotateTransform(270);

            gfx.DrawString(text, font, XBrushes.Black, new XRect(0, cur_y,
    xSize.Width, height_point), XStringFormats.Center);

            gfx.Restore();


            //绘制检测线，控制线
            text = "控制线";
            gfx.DrawString(text, font, XBrushes.Black, new XRect(nWidth_point / 4 * 1 + leftMargin_point - xSize.Width / 2,cur_y+ height_point - topMargin_point-xSize.Height/2-10, xSize.Width, xSize.Height), XStringFormats.Center);

            text = "检测线";
            xSize = gfx.MeasureString(text, font, XStringFormats.Center);
            gfx.DrawString(text, font, XBrushes.Black, new XRect(nWidth_point / 4 * 3 + leftMargin_point - xSize.Width / 2, cur_y + height_point - topMargin_point - xSize.Height / 2-10, xSize.Width, xSize.Height), XStringFormats.Center);
            
        }


        private void DrawPointsPoint(XGraphics gfx, UploadModel um)
        {
            XPoint[] xPoints ;
            if (points == null || points.Length <= 2)
            {
                return;
            }
            xPoints = new XPoint[points.Length];
            
            //计算每个点的宽高,并且记录下来
            double oneH = (float)nHeight_point / (float)showMax_point;
            double oneW = (float)nWidth_point / (float)points.Length;

            for (int i = 0; i < points.Length; i++)
            {
                double x = oneW * i + leftMargin_point;
                double y = cur_y + nHeight_point+topMargin_point - (oneH * points[i]);
                xPoints[i] = new XPoint(x,y);
            }
            //绘制折线图
            XGraphicsPath graphicsPath = new XGraphicsPath();
            graphicsPath.AddCurve(xPoints);
            XPen xPen = new XPen(colorTheme, 2);
            gfx.DrawPath(xPen, graphicsPath);

        }

        private void DrawXLinePoint(XGraphics gfx, UploadModel um)
        {
            double left = leftMargin_point;
            double right = nWidth_point + leftMargin_point;
            XPen pen = new XPen(colorGray, 1);
            XFont font = new XFont(fontName, 6, XFontStyle.Regular);
            for (int i = 0; i <= rowCount_point; i++)
            {
                //绘制横线
                double y = topMargin_point + i * lineHeight_point;
                gfx.DrawLine(pen, left + leftChartWidth_con, y + cur_y, right + leftChartWidth_con, y + cur_y);

                //绘制左边的提示
                int yStr = (int)(showMax_point - (showMax_point / rowCount_point * i));
                gfx.DrawString(yStr + "", font, XBrushes.Black, new XRect(left - 55 , y + cur_y - 2, 50, 5), XStringFormats.CenterRight);
                Console.Write("");
            }

        }



        private void drawConChart(XGraphics gfx, UploadModel um)
        {
            
            height_con = 250;
            width_con = (page.Width - margin_left_right * 2) / 2 - 20;
            nHeight_con = height_con - topMargin_con - bottomMargin_con;
            nWidth_con = width_con - leftMargin_con - rightMargin_con;
            lineHeight_con = nHeight_con / rowCount_con;
            leftChartWidth_con = page.Width / 2;
            updateViewCON(gfx, um);
        }

        public void updateViewCON(XGraphics gfx, UploadModel um)
        {
            if (um == null)
            {
                return;
            }
            int con = 0;
            if (um.concentration != null)
            {
                con = int.Parse(um.concentration);
            }
            max_con = con;
            if (um.patient != null)
            {
                patientName_con = um.patient.patientName;
            }
            if (um.project != null)
            {
                project_con = um.project.projectName;
                conUnit_con = um.project.concentrateUnit;
            }


            if (max_con < value_con)
            {
                showMax_con = value_con;
            }
            else
            {
                showMax_con = (int)(max_con * 1.1);
            }

            //取最大值1.1倍作为最大y坐标,然后向上取100的倍数
            //        showMax_con = (float) (max * 1.1);
            showMax_con = (((int)(showMax_con / 20)) + 1) * 20;
            
            DrawFrameCON(gfx,um);

            DrawXLineCON(gfx, um);

            DrawConCON(gfx, um);

            DrawHintCON(gfx, um);
        }
       
        private void DrawFrameCON(XGraphics gfx, UploadModel um)
        {
            XPen pen = new XPen(colorGray, 1);
            gfx.DrawRoundedRectangle(pen,new XRect(margin_left_right+ leftChartWidth_con, cur_y,width_con,height_con),new XSize(5,5));
        }

        private void DrawHintCON(XGraphics gfx, UploadModel um)
        {
            //绘制项目名
            //先测量
            string text = project_con + "浓度(" + conUnit_con + ")";
            XFont font = new XFont(fontName, 6, XFontStyle.Regular);
            XSize xSize =  gfx.MeasureString(text,font, XStringFormats.Center);

            double dx = margin_left_right + xSize.Width / 2;
            //先保存画布状态，旋转，绘制文字，在恢复成保持的状态
            XGraphicsState xs = gfx.Save();
            gfx.TranslateTransform(70, cur_y + height_con / 2);
            gfx.RotateTransform(270);

            gfx.DrawString(text, font, XBrushes.Black, new XRect(0, cur_y,
    xSize.Width, height_con), XStringFormats.Center);

            gfx.Restore();
            

            //绘制检测人姓名
            text = patientName_con;
            XSize xSize2 = gfx.MeasureString(text, font, XStringFormats.Center);
            XTextFormatter xtf = new XTextFormatter(gfx);
            xtf.Alignment = XParagraphAlignment.Justify;
            gfx.DrawString(patientName_con, font, XBrushes.Black, new XRect(nWidth_con / 2 + leftMargin_con -xSize2.Width/2 + leftChartWidth_con, height_con - topMargin_con + 5+cur_y,
                xSize2.Width, xSize2.Height), XStringFormats.Center);

        }
        

        private void DrawConCON(XGraphics gfx, UploadModel um)
        {
            if (max_con < 0)
            {
                return;
            }

            double oneH = (float)nHeight_con / (float)showMax_con;
            double left = (leftMargin_con) + (nWidth_con / 2 - value_conWidth_con / 2);
            double top = height_con - (max_con * oneH)+cur_y-bottomMargin_con;
            double right = left + value_conWidth_con;
            double bottom = top + (max_con * oneH);

            XPen pen = new XPen(colorTheme, 1);
            
            gfx.DrawRectangle(pen, new XSolidBrush(colorTheme), new XRect(left + leftChartWidth_con, top, value_conWidth_con, max_con * oneH));

        }

        private void DrawXLineCON(XGraphics gfx, UploadModel um)
        {
            XPen pen = new XPen(colorGray, 1);
            XFont font = new XFont(fontName, 6, XFontStyle.Regular);
            double left = leftMargin_con;
            double right = nWidth_con + leftMargin_con;

            for (int i = 0; i <= rowCount_con; i++)
            {
                //绘制横线
                double y = topMargin_con + i * lineHeight_con;
                gfx.DrawLine(pen,left + leftChartWidth_con, y + cur_y,right+ leftChartWidth_con, y + cur_y);

                //绘制左边的提示
                int yStr = (int)(showMax_con - (showMax_con / rowCount_con * i));
                gfx.DrawString(yStr+"", font, XBrushes.Black, new XRect(left-55 + leftChartWidth_con, y+cur_y-2, 50, 5), XStringFormats.CenterRight);
                Console.Write("");
            }
        }
    
    /**
     *
     * 绘制个人信息
     * 
     **/
    private void drawPatientInfo(XGraphics gfx, UploadModel um)
        {
            float[] rowWidthWeight = new float[] { 0.7f, 1f, 0.7f, 1f };
            string[,] infos = new string[2, 4];

            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(um.detectionTime + "0000");
            TimeSpan toNow = new TimeSpan(lTime);
            DateTime dtResult = dtStart.Add(toNow);


            infos[0, 0] = "姓名";
            infos[0, 1] = um.patient == null || um.patient.patientName == null ? "" : um.patient.patientName;
            infos[0, 2] = "性别";
            infos[0, 3] = um.patient == null || um.patient.patientSex == null ? "" : um.patient.patientSex;

            infos[1, 0] = "年龄";
            infos[1, 1] = um.patient == null || um.patient.patientAge == null ? "" : um.patient.patientAge;
            infos[1, 2] = "检测时间";
            infos[1, 3] = dtResult.ToString("yyyy-MM-dd");

            drawChartInfo(gfx,infos, rowWidthWeight,true);
        }
        /**
         *  绘制列表的，自己封装的
         **/
        private void drawChartInfo(XGraphics gfx, string[,] infos,float[] weights,bool isBetweenLine)
        {
            //行高
            int rowHeight = 20;
            float[] rowWidthWeight = weights;
            //真实行宽
            double[] rowWidth = new double[rowWidthWeight.Length];
            float weightCount = 0;
            double width = page.Width - margin_left_right * 2;

            XPen pen = new XPen(XColor.FromKnownColor(XKnownColor.Black), 1);

            if (isBetweenLine) { 

            //绘制行中间横线
            for (int i = 0; i <= infos.GetLength(0); i++) {
                //横线2
                gfx.DrawLine(pen, cur_x, cur_y + (rowHeight * i), page.Width - margin_left_right, cur_y + (rowHeight * i));
            }
          
            ////横线最下面的
            //gfx.DrawLine(pen, cur_x, cur_y + rowHeight * 2, page.Width - margin_left_right, cur_y + rowHeight * 2);

            //竖线最左
            gfx.DrawLine(pen, cur_x, cur_y, cur_x, cur_y + rowHeight * 2);
            }
            for (int i = 0; i < rowWidthWeight.Length; i++)
            {
                weightCount += rowWidthWeight[i];

            }

            XFont font = new XFont(fontName, 12, XFontStyle.Regular);

            //竖线，中间的
            double leftOffset = 0;
            for (int i = 0; i < rowWidthWeight.Length; i++)
            {
                double left = leftOffset + margin_left_right;
                rowWidth[i] = (width * (rowWidthWeight[i] / weightCount));
                //绘制信息
                gfx.DrawString(infos[0, i], font, XBrushes.Black, new XRect(left, cur_y, rowWidth[i], rowHeight), XStringFormats.Center);

                gfx.DrawString(infos[1, i], font, XBrushes.Black, new XRect(left, cur_y + rowHeight, rowWidth[i], rowHeight), XStringFormats.Center);

                leftOffset += rowWidth[i];
                if (isBetweenLine) { 
                //绘制竖线
                gfx.DrawLine(pen, margin_left_right + leftOffset, cur_y, margin_left_right + leftOffset, cur_y + rowHeight * 2);
                }
            }

            cur_y += rowHeight * infos.GetLength(0);
            
        }
        /**
         *  
         *  绘制报告标题
         *
         **/
        private void drawTitle(XGraphics gfx, UploadModel um)
        {
            string title =SystemGlobal.reportConfig.hospital_name==null?"": SystemGlobal.reportConfig.hospital_name;
            XFont font = new XFont("STSONG", 18,XFontStyle.Regular);
            gfx.DrawString(title, font, XBrushes.Black, new XRect(cur_x, cur_y, page.Width - 2 * cur_x, 30), XStringFormats.Center);
            cur_y += 35;
            font = new XFont(fontName, 16, XFontStyle.Regular);
            string name = "检测报告";
            if (um.project != null && um.project.projectName != null) {
                name= um.project.projectName+"检测报告";
            }

            gfx.DrawString(name, font, XBrushes.Black, new XRect(cur_x, cur_y, page.Width - 2 * cur_x, 20), XStringFormats.Center);

            string barcode = "";
            if (um.patient != null && um.patient != null && !um.patient.Equals(""))
            {
                barcode = um.patient.patientNum;
            }
            else {
                barcode = um.uid+"";
            }

            font = new XFont(fontName, 12, XFontStyle.Regular);
            gfx.DrawString("条码:"+ barcode, font, XBrushes.Black, new XRect(cur_x, cur_y+5, page.Width - 2 * cur_x, 20), XStringFormats.TopRight);
            cur_y += 30;
            
        }




    }
}
