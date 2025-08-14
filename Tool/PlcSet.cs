using AntdUI;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GZYX.Tool
{
    internal class PlcSets
    {
        public List<PlcSet> plcSetLists { get; set; } = new List<PlcSet>();
    }

    internal class PlcSet
    {

        public string Name { get; set; }    
        public bool isReadToPlc { get; set; }

        public string PlcAddress { get; set; }

        public string Voltage { get; set; }

        public double constData { get; set; }

        public bool isWriteToPlc { get; set; }
        [JsonIgnore]
        public CellLink[] Action =>
          new CellLink[]
          {
                //new CellButton("edit", "编辑"),
                new CellButton("delete", "删除", TTypeMini.Error),
          };
    }
}
