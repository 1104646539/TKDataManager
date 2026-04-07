using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDataManager.model
{
    [SugarTable("test_machine_id")]
    class MachineId
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int id { get; set; }
        [SugarColumn(ColumnName = "machine_id")]
        public string machineId { get; set; }

        [SugarColumn(ColumnName = "last_id")]
        public int lastId { get; set; }


        public MachineId(string machineId,int lastId) { 
            this.machineId = machineId;
            this.lastId = lastId;
        }
        public MachineId() { }
    }
}
