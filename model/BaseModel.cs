using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDataManager.model
{
     public class BaseModel<T>
    {
        public string code { get; set; }
        public int state { get; set; }
        public T data { get; set; }

    }
}
