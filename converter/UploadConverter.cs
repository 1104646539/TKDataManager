using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace TKDataManager.converter
{
    internal class UploadConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            string result ="未上传";
            if (value is bool) { 
                bool uplaod = (bool)value;
                if (uplaod) {
                    result = "已上传";
                }
            }
            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string str = "";
            if (value is string) {
                str = (string)value;
            }
            return str?.Equals("已上传");
        }
    }
}
