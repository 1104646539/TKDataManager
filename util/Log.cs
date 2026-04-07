using Serilog;
using Serilog.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDataManager.util
{
    /**
     * 日志类。基于serilog库
     **/ 
    internal class Log
    {
        static Logger logConfig;
        static Log log;
        Log()
        {
            logConfig = new LoggerConfiguration()
            .WriteTo.Console()
            .WriteTo.File("log/log.txt")
            .CreateLogger();
        }

        public static void init() {
            log = new Log();
        }
        public static void info(string str) {
            
            logConfig.Information(str);

        }
   
        public static void debug(string str)
        {
            logConfig.Debug(str);
        }
        public static void Error(string str)
        {
            logConfig.Error(str);
        }

    }
}
