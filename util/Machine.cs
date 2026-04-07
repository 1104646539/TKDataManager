using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDataManager.util
{
    internal class Machine
    {
        public enum MachineType{
            FULL_AUTOMATIC = 1,
            SEMI_AUTOMATIC = 2,
            MANUAL = 3,
        }
        ////全自动
        //public static int FULL_AUTOMATIC_ID = 0;
        ////半自动
        //public static int SEMI_AUTOMATIC_ID = 1;
        ////手动
        //public static int MANUAL_ID = 2;

        public static string[] machineNames = new string[] { "全自动荧光免疫分析仪(TK2000)", "半自动荧光免疫分析仪(TK1500)", "微型荧光免疫分析仪(TK500)" };
        /// <summary>
        /// 获取当前名
        /// </summary>
        /// <returns></returns>
        public static string getCurName()
        {
            int type = getCurType();
            if (valid(type))
            {
                return machineNames[type - 1];
            }
            else {
                return "";
            }

        }
        public static bool isFullAutomatic(int type) {
            return type == (int)MachineType.FULL_AUTOMATIC;
        }
        public static bool isSemiAutomatic(int type)
        {
            return type == (int)MachineType.SEMI_AUTOMATIC;
        }
        public static bool isManual(int type)
        {
            return type == (int)MachineType.MANUAL;
        }
        public static bool isManual()
        {
            int id = getCurType();
            return isManual(id);
        }
        public static bool isFullAutomatic()
        {
            int id = getCurType();
            return  isFullAutomatic(id);
        }
        public static bool isSemiAutomatic()
        {
            int id = getCurType();
            return isSemiAutomatic(id);
        }
        public static int getCurType() {
            return SystemGlobal.commonConfig.machine_type;
        }
        public static bool valid(int type)
        {
            return type <= machineNames.Length && type > 0;
        }
        public static void clearMachineType()
        {
            SystemGlobal.commonConfig.machine_type = 0;
            ToolUtils.saveCommonConfig();
        }
    }
}
