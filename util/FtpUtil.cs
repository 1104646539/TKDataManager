using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.FtpClient;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.util;
namespace TKDataManager.util
{
    internal class FtpUtil
    {
        static FtpUtil instance;
        FtpClient client;
        private bool isConnected;

        public bool IsConnected
        {
            get { return isConnected && client != null; }
            set { isConnected = value; }
        }

        public static FtpUtil getInstance()
        {
            if (instance == null)
            {
                instance = new FtpUtil();
            }
            return instance;
        }
        FtpUtil()
        {
            init();
        }
        public void init(string url,string name,string psw)
        {
            try {
                client = new FtpClient();
                client.Host = url;
                client.Credentials = new NetworkCredential(name, psw);
                client.Connect();
                isConnected = client.IsConnected;
            } catch (Exception e) {
                Log.info($"init 初始化FTP失败 e={e.Message}");
            }
            Log.info($"init 初始化FTP IsConnected={IsConnected}");
        }
            public void init()
        {
            init(SystemGlobal.reportConfig.ftp_url, SystemGlobal.reportConfig.ftp_name  , SystemGlobal.reportConfig.ftp_psw);
        }
        /// <summary>
        /// 上传报告到ftp服务器
        /// </summary>
        /// <param name="file"></param>
        public void upload(string file)
        {
            if (!IsConnected) {
                Log.info($"FTP未连接 IsConnected == false SystemGlobal.reportConfig={SystemGlobal.reportConfig} file={file}");
                return;
            }
            if (!ToolUtils.fileIsExist(file)) {
                Log.info($"文件不存在 file={file}");
                return;
            }
            string Savepath = SystemGlobal.reportConfig.ftp_dir;
            if (string.IsNullOrEmpty(Savepath))
            {
                Savepath += "/" + Path.GetFileName(file);
            }
            else {
                Savepath += Path.GetFileName(file);
            }

            Log.info($"Savepath={Savepath} file={file}");
            using (var fileStream = File.OpenRead(file))
            {
                using (var ftpStream = client.OpenWrite(Savepath))
                {
                    var buffer = new byte[8 * 1024];
                    int count;
                    while ((count = fileStream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        ftpStream.Write(buffer, 0, count);
                    }
                }
            }
            Log.info($"上传成功 file={file}");
        }
        }
    }
