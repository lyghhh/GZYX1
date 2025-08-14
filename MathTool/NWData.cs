using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GZYX.MathTool
{
    /// <summary>
    /// 内外圈需要整合的数据
    /// </summary>
    public class NWData
    {
        //外圈数据
        public List<WQData> wQDatas { get; set; }
        //内圈数据
        public List<NQData> nQDatas { get; set; }
        //滚动体
        public List<double> Dw {  get; set; }

        //B值
        public double B { get; set; }

        public double minValue { get; set; }
        public double maxValue { get; set; }



    }
    /// <summary>
    /// 外圈数据
    /// </summary>
    public  class WQData
    {
        public string   IdNumber { get; set; }
        public double ReData { get; set; }

        public double DeData { get; set; }

        public double AeData { get; set; }

        public string QrCode { get; set; }
    }

    /// <summary>
    /// 内圈数据
    /// </summary>


    public class NQData
    {
        public string IdNumber { get; set; }
        public double RiData { get; set; }

        public double DiData { get; set; }

        public double AiData { get; set; }

        public string QrCode { get; set; }

    }








}
