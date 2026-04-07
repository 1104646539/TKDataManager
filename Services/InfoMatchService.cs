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
    interface IInfoMatchService
    {
        PatientInfoConfig getLocalConfig();
        void SaveConfig(PatientInfoConfig config);

    }
    class InfoMatchService : IInfoMatchService
    {
        public PatientInfoConfig getLocalConfig()
        {
            return SystemGlobal.patienInfoConfig;
        }

        public void SaveConfig(PatientInfoConfig config)
        {
            PatientSqlHelper.savePatientConfig(config);
        }
    }
}
