using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDataManager.model
{
    internal class Settings
    {
        public string HospitalName { set; get; }
        public string ExportFilePath { set; get; }
        public bool IsAutoExportTxt { set; get; }
        public bool IsUid { set; get; }
        public int connectMode { set; get; }
    }
}
