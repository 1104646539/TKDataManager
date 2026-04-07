using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using TKDataManager.model;
using TKDataManager.util;

namespace TKDataManager.converter
{
    class ItemTCConConverter : IMultiValueConverter
    {
        //public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        //{
        //    if (value is UploadModel) { 
        //        UploadModel model = (UploadModel)value;
        //        if (model != null && model.project != null && model.project.code != null) {
        //            if (!model.project.code.Equals("DFT"))
        //            {
        //                return model.t;
        //            }
        //            else {
        //                return model.t +"\n"+model.t2;
        //            }
        //        }
        //    }
        //    return "";

        //}

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            string projectCode = values[0] as string;
            string value1 = values[1] as string;
            string value2 = values[2] as string;

            if (projectCode != null && ToolUtils.isDoubleCard(projectCode))
            {
                return value1 + "\n" + value2;
            }
            else
            {
                return value1;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return "";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            return new object[3];
        }
    }
}
