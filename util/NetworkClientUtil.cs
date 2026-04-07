
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WebSocketSharp;
using WebSocketSharp.Server;

namespace TKDataManager.util
{
    class NetworkClientUtil
    {
        //private Encoding READN_CODING = Encoding.GetEncoding("gbk");
        

        public NetworkClientUtil()
        { 
            
        }
        public static  bool isPort(string port)
        {
            return true;
        }

        public static bool isIp(string ip)
        {

            return true;

        }
        public void close() {
            if (socket != null) {
                socket.Close();
            }
        }
        WebSocket socket;
        string ip; string port;

        public string getIp()
        {
            return ip;
        }
        public string getPort()
        {
            return port;
        }
        public void connect(string ip, string port, OnNetWorkPortNewData onNetWorkPortNewData)
        {
            this.ip = ip;
            this.port = port;
            this.onNetWorkPortNewData = onNetWorkPortNewData;
            //socketServer = new WebSocketServer(Properties.Settings.Default.Port);
            //socketServer.AddWebSocketService("/Upload", () => new Echo(onNetWorkPortNewData));
            //socketServer.Start();


            socket = new WebSocket("ws://"+ ip+":"+port, null);
            socket.OnMessage += (sender, e) =>
             {
                 long id = 0;
                 if (onNetWorkPortNewData != null)
                 {
                     onNetWorkPortNewData.onNewDataForNetwork(e.Data, ref id);
                 }
             };

            
            socket.OnError += onError;
            socket.OnOpen += onOpen;
            socket.OnClose += onClose;


            //socket.ConnectAsync();这句报错。平台不支持，.net framework 4.5 可以使用 .net core不行
            Task task1 = Task.Run(() =>  //无参数启动异步
            {
                socket.Connect();
            });


        }

        /**
* 连接断开 
*/
        private void onClose(object sender, EventArgs e)
        {
            Log.info("onClose");
            if (onNetWorkPortNewData != null)
            {
                onNetWorkPortNewData.onClose("网络连接断开");
            }
        }

        /**
* 连接成功 
*/
        private void onOpen(object sender, EventArgs e)
        {
            Log.info("onOpen");
            if (onNetWorkPortNewData != null)
            {
                onNetWorkPortNewData.onOpen("网络连接成功");
            }
        }

        /**
* 连接错误，重新连接 
*/
        private void onError(object sender, ErrorEventArgs e)
        {
            //if (socket != null) {
            //    socket.Connect();
            //}
            Log.info("onError");
            if (onNetWorkPortNewData != null)
            {
                onNetWorkPortNewData.onError("网络连接错误");
            }
        }

        public OnNetWorkPortNewData onNetWorkPortNewData { get; set; }

        public interface OnNetWorkPortNewData
        {
            bool onNewDataForNetwork(string data,ref long id);
            void onOpen(string str);
            void onClose(string str);
            void onError(string str);
        }


    }
}
    





























    //    private Encoding READN_CODING = Encoding.GetEncoding("gbk");
    //public NetworkUtil(OnNetWorkPortNewData onNetWorkPortNewData)
    //{

    //    try
    //    {
    //        Socket server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
    //        EndPoint endPoint = new IPEndPoint(IPAddress.Any, 9999);
    //        server.Bind(endPoint);
    //        server.Listen(10);

    //        Thread thread = new Thread(new ThreadStart(delegate { getClient(server); }));
    //        thread.IsBackground = true;
    //        thread.Start();
    //    }
    //    catch (Exception e)
    //    {
    //        Log.info("error");
    //    }


    //}
    ///**
    // * 不断的监听新的客户端发送的数据
    // **/
    //private void getClient(object s)
    //{
    //    Socket server = s as Socket;
    //    Socket client = null;

    //    while (true)
    //    {
    //        try
    //        {
    //            Log.info("正在监听");
    //            client = server.Accept();

    //            if (client != null)
    //            {
    //                string pointInfo = client.RemoteEndPoint.ToString();
    //                    Log.info("pointInfo="+ pointInfo);
    //             string ip = pointInfo.Split(':')[0];
    //                string port = pointInfo.Split(':')[1];
    //                    Log.info("pointInfo2=" + pointInfo);
    //                    //string name = Dns.GetHostEntry(ip).HostName;
    //                Log.info("有新连接了:ip=" + ip + " port=" + port );
    //                    if (onNetWorkPortNewData != null) {
    //                        onNetWorkPortNewData.onOpen("有新连接了");
    //                    }
    //                listenNewClient(client);
    //            }

    //        }
    //        catch (Exception e)
    //        {
    //            Log.info("新连接出问题了");
    //                if (onNetWorkPortNewData != null)
    //                {
    //                    onNetWorkPortNewData.onCLose("出错了");
    //                }
    //            }

    //    }


    //}
    ///**
    // * 监听新客户端发送来的数据
    // **/
    //private void listenNewClient(Socket client)
    //{
    //    sb.Clear();
    //    Thread readDataThread = new Thread(readData);
    //    readDataThread.IsBackground = true;
    //    readDataThread.Start(client);
    //}
    //StringBuilder sb = new StringBuilder();
    //private void readData(object c)
    //{
    //        Log.info("readData");
    //   Socket client = c as Socket;
    //    while (true)
    //    {
    //        Thread.Sleep(200);
    //        Log.info("!(client.Poll(10, SelectMode.SelectRead))=" + !(client.Poll(10, SelectMode.SelectRead)));
    //        if (client != null)
    //        {

    //            byte[] bs = new byte[1024];
    //            int size = client.Receive(bs);
    //            if (size > 0)
    //            {
    //                byte[] byte2 = new byte[size];
    //                Array.Copy(bs, byte2, size);
    //                string str = READN_CODING.GetString(byte2);
    //                sb.Append(str);
    //                Log.info("接受到客户端的信息:" + "size=" + size + str);
    //                while (sb.ToString().Contains("\n"))
    //                {
    //                    Log.info("sb1=" + sb.ToString());
    //                    int index = sb.ToString().IndexOf('\n');
    //                    str = sb.ToString().Split('\n')[0];
    //                    sb = sb.Remove(0, index + 1);
    //                    Log.info("str2=" + str);
    //                    Log.info("sb2=" + sb.ToString());

    //                    if (onNetWorkPortNewData != null)
    //                    {
    //                        onNetWorkPortNewData.onNewDataForNetwork(str);
    //                    }
    //                }
    //            }
    //        }
    //    }
    //}

    //public OnNetWorkPortNewData onNetWorkPortNewData { get; set; }

    //public interface OnNetWorkPortNewData
    //{
    //    void onNewData(string data);
    //}
//}
//}
