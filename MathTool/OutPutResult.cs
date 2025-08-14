using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GZYX.MathTool
{
    internal class OutPutResult
    {

        public int WqCount {  get; set; }
        public int NqCount { get; set; }

        public int GzCount { get; set; }

        public double minValue { get; set; }
        public double maxValue { get; set; }


        public List<double> ReList { get; set; }
        public List<double> DeList { get; set; }
        public List<double> AeList { get; set; }

        public List<double> RiList { get; set; }
        public List<double> DiList { get; set; }
        public List<double> AiList { get; set; }
        public List<double> DwList { get; set; }

        public double B { get; set; }


        public NWData nwdatas  { get; set; }

        /// <summary>
        /// 内外圈全部数据
        /// </summary>
        /// <param name="nwdata"></param>
        public OutPutResult(NWData nwdata)
        {
          this.nwdatas= nwdata;
            this.WqCount = nwdata.wQDatas.Count; 
            this.NqCount = nwdata.nQDatas.Count;
            this.GzCount = nwdata.Dw.Count;
            //滚子数据
            this.DwList = nwdata.Dw;
            this.B = nwdata.B;
            //外圈数据
          this.ReList=nwdata.wQDatas.Select(item=>item.ReData).ToList();
          this.DeList=nwdata.wQDatas.Select(item=>item.DeData).ToList();
          this.AeList=nwdata.wQDatas.Select(item=>item.AeData).ToList();
            //内圈数据
          this.RiList = nwdata.nQDatas.Select(item => item.RiData).ToList();
          this.DiList = nwdata.nQDatas.Select(item => item.DiData).ToList();
          this.AiList = nwdata.nQDatas.Select(item => item.AiData).ToList();
            //获取最大值最小值
          this.minValue = nwdata.minValue;
          this.maxValue = nwdata.maxValue;



        }

        /// <summary>
        /// 计算F值
        /// </summary>
        /// <param name="wqIndex"></param>
        /// <param name="nqIndex"></param>
        /// <param name="gzIndex"></param>
        /// <returns></returns>
        public bool ComputeF(int wqIndex,int nqIndex,int gzIndex)
        {
           
            // Console.WriteLine(DeList[wqIndex] + DiList[nqIndex] + DwList[gzIndex]);

            if (DeList[wqIndex] + DiList[nqIndex] + DwList[gzIndex] >4.12)
            {
                return true;
            }else
            {
                return false;
            }
            // 公式计算
            double pd = DeList[wqIndex] - DiList[nqIndex] - 2 * DwList[gzIndex];
            double var1 = ReList[wqIndex] + RiList[nqIndex] - DwList[gzIndex];
            double var2 = 1 - (pd / (2 * var1));
            double alpha = Math.Acos(var2);
            double f = this.B - (AeList[wqIndex] + AiList[nqIndex]) + var1 * Math.Sin(alpha);
            //return true;
            //Console.WriteLine(  f);
            //if (f>=minValue &&f<=maxValue)
            //{
            //    return true;
            //}else
            //{
            //    return false;
            //} 
        }
       


        public List<Tuple<int, int, int>> GetResult()
        {
            // 步骤1: 构建二分图邻接矩阵
            bool[,] graph = new bool[WqCount, NqCount]; // graph[i,j] = true if (i,j)可行
            for (int i = 0; i < WqCount; i++)
            {
                for (int j = 0; j < NqCount; j++)
                {
                    //double sumBase = a1[i] + b1[j];
                    bool feasible = false;
                    for (int k = 0; k < GzCount; k++)
                    {
                        if (ComputeF(i,j,k))
                        {
                            feasible = true;
                            break; // 只要一个k满足即可
                        }
                    }
                    graph[i, j] = feasible;
                }
            }

            // 步骤2: 使用匈牙利算法计算最大匹配
            int[] match = new int[WqCount]; // match[j] = 匹配的外圈i, -1表示无匹配
            for (int j = 0; j < WqCount; j++)
            {
                match[j] = -1;
            }

            int maxCount = 0;
            for (int i = 0; i < WqCount; i++)
            {
                bool[] visited = new bool[WqCount];
                if (FindMatch(graph, i, visited, match))
                {
                    maxCount++;
                }
            }

            // 步骤3: 为匹配对选择滚动体类型
            List<Tuple<int, int, int>> bearings = new List<Tuple<int, int, int>>(); // (外圈, 内圈, 滚动体类型)
            for (int j = 0; j < WqCount; j++)
            {
                if (match[j] != -1)
                {
                    int i = match[j];
                    ///double sumBase = a1[i] + b1[j];
                    int selectedK = 0; // 默认选择第一个满足的k
                    for (int k = 0; k < GzCount; k++)
                    {
                        if (ComputeF(i,j,k))
                        {
                            selectedK = k;
                            break; // 选择第一个满足的k
                        }
                    }
                    bearings.Add(Tuple.Create(i + 1, j + 1, selectedK + 1)); // 编号从1开始
                }
            }

            // 输出结果
            Console.WriteLine("最大合格轴承数量: " + maxCount);
            Console.WriteLine("匹配方案 (外圈编号, 内圈编号, 滚动体类型编号):");
            foreach (var bearing in bearings)
            {
                Console.WriteLine($"({bearing.Item1}, {bearing.Item2}, {bearing.Item3})");
            }
            return bearings;
        }
        // 匈牙利算法辅助函数: 递归寻找增广路径
       public  bool FindMatch(bool[,] graph, int u, bool[] visited, int[] match)
        {
            for (int v = 0; v < WqCount; v++)
            {
                if (graph[u, v] && !visited[v])
                {
                    visited[v] = true;
                    if (match[v] == -1 || FindMatch(graph, match[v], visited, match))
                    {
                        match[v] = u;
                        return true;
                    }
                }
            }
            return false;
        }
















    }
}
