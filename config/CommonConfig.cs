using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDataManager.config
{
     class CommonConfig
    {
        /// <summary>
        /// 编号
        /// </summary>
        public string detection_num { get; set; }
        /// <summary>
        /// 连接的端口号
        /// </summary>
        public string port { get; set; }
        /// <summary>
        /// 最后一个数据的id tk500
        /// </summary>
        public string last_id { get; set; }
        /// <summary>
        /// 连接的方式 0串口 1网络
        /// </summary>
        public int connect_mode { get; set; }
        /// <summary>
        /// 连接的ip
        /// </summary>
        public string ip { get; set; }
        /// <summary>
        /// 仪器类型
        /// 
        /// </summary>
        public int machine_type { get; set; }

        /// <summary>
        /// 是否显示当天的数据
        /// </summary>
        public bool show_today_time { get; set; }

        /// <summary>
        /// 当前连接的串口
        /// </summary>
        public string cur_serial_port { get; set; }
        /// <summary>
        /// 点击新建后的焦点模式 0医院条码 1自带条码
        /// </summary>
        public int foc_mode { get; set; }
        /// <summary>
        /// 焦点模式是否是医院条码
        /// </summary>
        public bool FocLis { get { return foc_mode != 1; } }
        /// <summary>
        /// 连接方式是否是串口
        /// </summary>
        public bool ConnectModeSerial { get { return connect_mode != 1; } }

        /// <summary>
        /// 是否只显示当天的数据
        /// </summary>
        public bool show_today { get; set; }
        /// <summary>
        /// 打开软件是否自动连接
        /// </summary>
        public bool auto_connect { get; set; }
        /// <summary>
        /// 微型仪器编号
        /// </summary>
        public int manualNum { get; set; }
        /// <summary>
        /// 微型仪器编号最后更新时间
        /// </summary>
        public long lastUpdateTime { get; set; }

        /// <summary>
        /// 微型仪器编号每天自动清零
        /// </summary>
        public bool manualNumAutoReset { get; set; }
    }
}
