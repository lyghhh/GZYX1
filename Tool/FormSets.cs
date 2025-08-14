using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GZYX.Tool
{
    public class FormSets
    {
        public List<FormSet> formSets { get; set; } = new List<FormSet>();
    }

    public class FormSet
    {
        public string Name { get; set; }

        public bool hasChoose { get; set; }

        public double B { get; set; }
        public double fMin { get; set; }
        public double fmax { get; set; }

        public string Dw { get; set; }

        public string PLCIP { get; set; }

        public string pStatus { get; set; }

        public int pCount { get; set; }

        public short isCanMath { get; set; }

        public short isFinsh { get; set; }

        public string SavafilePath { get; set; }
    }
}
