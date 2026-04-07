using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDataManager.util
{
     class  MyEvent: PubSubEvent<Event> 
    {
        
    }
    class Event {
        public int what { get; set; }
        public object obj { get; set; }

        public Event() { 
        }
        public Event(int what)
        {
            this.what = what;
        }
        public Event(int what, object obj)
        {
            this.what = what;
            this.obj = obj;
        }
        public static Event Simple(int what) { 
            return new Event (what);
        }
        public static Event M(int what,object obj)
        {
            return new Event(what,obj);
        }

    }
    enum EventEnun { 
        RefreshSerialPort,//刷新 串口发生变化
        RefreshDetectionNum,//刷新 编号发生变化
        ExitApp

    }
}
