using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDataManager.util
{
    internal class SerialGlobal
    {
        //设置时间
        public const string SetTime = "SetTime";
        //获取设置温度
        public const string SetGetTEMP = "SetGetTEMP";
        //设置孵育时长
        public const string SetTimeLength = "SetTimeLength";
        //获取仪器id
        public const string GetID = "GetID";
        //获取仪器版本号
        public const string GetVersion = "GetVersion";
        //获取流水号
        public const string GetNO = "GetNO";
        //跳过
        public const string SkipNum = "SkipNum";
        //获取记录
        public const string GetRecord = "GetRecord";
        //清空记录
        public const string EmptyRecord = "EmptyRecord";
        public const string Enter = "\n";
        public const string Space = " ";
    }
}
