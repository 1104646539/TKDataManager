using HandyControl.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.model;
using TKDataManager.sql;

namespace TKDataManager.util
{
    public class UploadUtil
    {
        static UploadUtil instance;
        public static UploadUtil getInstance()
        {
            if (instance == null)
            {
                instance = new UploadUtil();
            }
            return instance;
        }
        /// <summary>
        /// 初始化上传
        /// </summary>
        public void init()
        {
            if (!SystemGlobal.uploadConfig.IsUploadDB)
            {
                UploadSerialPortUtil.getInstance();
            }
            else
            {
                UploadSqlHelper.getInstance();
            }
        }
        /// <summary>
        /// 上传
        /// </summary>
        /// <param name="um"></param>
        public void upload(UploadModel um, Action successAction = null, Action failedAction = null)
        {
            int success = -1;
            if (SystemGlobal.uploadConfig.IsUploadDB)
            {
                if (SystemGlobal.uploadConfig.IsSql)
                {
                    //数据库上传
                    if (SystemGlobal.uploadConfig.is_cover)
                    {
                        bool isExist = UploadSqlHelper.getInstance().isExistTestResultByPrimaryKey(um.lisBarcode);
                        if (isExist)
                        {
                            success = UploadSqlHelper.getInstance().updateTestResult(um);
                        }
                        else
                        {
                            success = UploadSqlHelper.getInstance().addTestResult(um);
                        }
                    }
                    else
                    {
                        success = UploadSqlHelper.getInstance().addTestResult(um);
                    }
                }
                else
                {
                    success = UploadSqlHelper.getInstance().addTestResultBySP(um);
                }
            }
            else
            { 
                //导出txt
                success = UploadExportTxtUtil.getInstance().export(um);
            }
            if (success > 0)
            {
                successAction.Invoke();
            }
            else
            {
                failedAction.Invoke();
            }

        }

    }
}
