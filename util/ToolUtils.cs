using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDataManager.util
{
   public class ToolUtils
    {
        /// <summary>
        /// 双联卡的项目名
        /// </summary>
        static string[] doubleCardCode = new string[] { "DFT" };
        public static string GetCurrentProjectPath
        {

            get
            {
                //return Environment.CurrentDirectory.Replace(@"\bin\Debug\net6.0-windows", "");//获取具体路径
                return Environment.CurrentDirectory;//获取具体路径
            }
        }
        /// <summary>
        /// 时间转时间戳
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static long DateTimeToTimestamp(DateTime dateTime)
        {
            DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            return (long)(dateTime - startTime).TotalMilliseconds;
        }
        /// <summary>
        /// 获取今天时间字符串
        /// </summary>
        /// <returns></returns>
        public static string ConvertTodayToString()
        {
            return DateTime.Now.ToString("yyyy年MM月dd日HH时mm分ss秒");
        }
        /// <summary>
        /// 获取今天时间字符串
        /// </summary>
        /// <returns></returns>
        public static string ConvertTodayToShortString()
        {
            return DateTime.Now.ToString("yyyy年MM月dd日");
        }
        /// <summary>
        /// 时间戳转时间
        /// </summary>
        /// <param name="timeStamp">时间戳</param>
        /// <returns>时间</returns>
        public static DateTime ConvertStringToDateTime(long timeStamp)
        {
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(timeStamp + "0000");
            TimeSpan toNow = new TimeSpan(lTime);
            return dtStart.Add(toNow);
        }
        /// <summary>
        /// 时间戳转时间
        /// </summary>
        /// <param name="d"></param>
        /// <returns></returns>
        public static String ConvertLongToDateTime(long d)
        {
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(d + "0000");
            TimeSpan toNow = new TimeSpan(lTime);
            DateTime dtResult = dtStart.Add(toNow);
            return dtResult.ToString("yyyy-MM-dd HH:mm:ss");
        }
        /// <summary>
        /// 保存json文件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <param name="filePath"></param>
        public static void saveJsonFile<T>(T obj, string filePath)
        {
            string json = JsonConvert.SerializeObject(obj);
            saveFile(json, filePath);
        }
        /// <summary>
        /// 保存通用配置
        /// </summary>
        public static void saveCommonConfig()
        {
            saveJsonFile(SystemGlobal.commonConfig, SystemGlobal.Config_Common);
        }
        internal static bool fileIsExist(string template_path)
        {
            if (string.IsNullOrEmpty(template_path))
            {
                return false;
            }
            return File.Exists(template_path);
        }
        internal static bool dirIsExist(string save_path)
        {
            if (string.IsNullOrEmpty(save_path))
            {
                return false;
            }
            return Directory.Exists(save_path);
        }
        /// <summary>
        /// 获取json文件信息
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static T getJsonFile<T>(string filePath)
        {
            string jsonContent = getFileContent(filePath);
            return JsonConvert.DeserializeObject<T>(jsonContent);
        }



        /// <summary>
        /// 保存文件
        /// </summary>
        /// <param name="content"></param>
        /// <param name="filePath"></param>
        public static void saveFile(string content, string filePath)
        {
            File.WriteAllText(filePath, content);
        }
        /// <summary>
        /// 获取文件信息
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static string getFileContent(string filePath)
        {
            return File.ReadAllText(filePath);
        }

        public static string strToStr(string str, string defaultValue)
        {
            if (str == null)
            {
                return defaultValue;
            }
            return str;
        }
        public static string strToStr(string str)
        {

            return strToStr(str, "");
        }
        
        /// <summary>
        /// 是否是双联卡
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static bool isDoubleCard(string code) {
            if (code == null ||  code.Length < 3) {
                return false;
            }

            return doubleCardCode.Contains(code);
        }
    }
}
