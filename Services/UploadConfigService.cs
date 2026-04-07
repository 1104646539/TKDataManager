using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.config;
using TKDataManager.model;
using TKDataManager.sql;
using TKDataManager.util;

namespace TKDataManager.Services
{
    interface IUploadConfigService
    {
        UploadConfig getLocalConfig();
        void SaveConfig(UploadConfig config);

        string[] getSerialPorts();

    }
    class UploadConfigService : IUploadConfigService
    {
        public UploadConfig getLocalConfig()
        {
            return SystemGlobal.uploadConfig;
        }

        public void SaveConfig(UploadConfig config)
        {
            UploadSqlHelper.saveConfig(config);
        }
        /// <summary>
        /// 获取所有串口名
        /// </summary>
        /// <returns></returns>
        public string[] getSerialPorts()
        {
            return SerialPortUtil.getSerialPorts();
        }
    }

}
