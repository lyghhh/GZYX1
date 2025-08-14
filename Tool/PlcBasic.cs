using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GZYX.Tool
{
   
    public  class PlcBasic
    {
       

        public string PLCIP { get; set; }
        public int  Port { get; set; }

        public string pStatus { get; set; }

        public int pCount { get; set; }
        public int isCanMatchAddress { get; set; }
        public short isOkCanMath { get; set; }
        public short isNgCanMath { get; set; }
        public int  isFinshAddress { get; set; }
        public short isFinshOkValue { get; set; }
        public short isFinshNgValue { get; set; }
        public string vRelationShip {  get; set; }
        public string outAddress {  get; set; }
        public string outVOrder {  get; set; }
        public int TatgetValue { get; set; }
        public string SavafilePath { get; set; }
    }
}
