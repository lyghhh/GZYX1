using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GZYX.Tool;

namespace GZYX.MathTool
{
    /// <summary>
    /// 计算整合数据,返回值
    /// </summary>
    internal class GetData
    {
        public ConnectPLc ConnectPLc { get; set; }

        public GetData(ConnectPLc ConnectPLc)
        {
            this.ConnectPLc = ConnectPLc;
        }

        /// <summary>
        /// 获取外圈数据
        /// </summary>
        public async Task<List<WQData>> GetWQData(short wqCount)
        {
            //ReData,DeData,AeData
            var ReData = this.ConnectPLc.ReadFloats(10000, wqCount);
            var DeData = this.ConnectPLc.ReadFloats(10300, wqCount);
            var AeData = this.ConnectPLc.ReadFloats(10600, wqCount);
            var QrData = await this.ConnectPLc.BatchReadStringd(100, wqCount);
            return ReData
                .Select(
                    (value, index) =>
                    {
                        return new WQData
                        {
                            ReData = value,
                            AeData = AeData[index],
                            DeData = DeData[index],
                            QrCode = QrData[index],
                        };
                    }
                )
                .ToList();
        }

        /// <summary>
        /// 获取内圈数据
        /// </summary>
        public async Task<List<NQData>> GetNQData(short nqCount)
        {
            //ReData,DeData,AeData
            var RiData = this.ConnectPLc.ReadFloats(10900, nqCount);
            var DiData = this.ConnectPLc.ReadFloats(11200, nqCount);
            var AiData = this.ConnectPLc.ReadFloats(11500, nqCount);
            var QrData = await this.ConnectPLc.BatchReadStringd(100, nqCount);

            await Console.Out.WriteLineAsync(QrData[0]);

            return RiData
                .Select(
                    (value, index) =>
                    {
                        return new NQData
                        {
                            RiData = value,
                            AiData = AiData[index],
                            DiData = DiData[index],
                            QrCode = QrData[index],
                        };
                    }
                )
                .ToList();
        }

        public async Task<NWData> GetNWData(
            double B,
            List<double> Dw,
            double MaxVlue,
            double MinValue,
            short wqCount,
            short nqCount
        )
        {
            var GetW = await this.GetWQData(wqCount);
            var GetN = await this.GetNQData(nqCount);

            return new NWData()
            {
                wQDatas = GetW,
                nQDatas = GetN,
                B = B,
                Dw = Dw,
                maxValue = MaxVlue,
                minValue = MinValue,
            };
        }

        /// <summary>
        /// 将结果写入PLC中
        /// </summary>
        /// <param name="writeResult"></param>
        /// <returns></returns>
        public async Task<bool[][]> WriteToPLC(
            List<Tuple<int, int, int>> writeResult,
            short wqCount,
            short nqCount
        )
        {
            short[] wqCountArr = new short[wqCount];
            short[] nqCountArr = new short[nqCount];
            short[] gCountArr = new short[wqCount];

            for (int i = 0; i < wqCount; i++)
            {
                if (i < writeResult.Count)
                {
                    wqCountArr[i] = (short)writeResult[i].Item1;
                    gCountArr[i] = (short)writeResult[i].Item3;
                }
                else
                {
                    wqCountArr[i] = -1;
                    gCountArr[i] = -1;
                }
            }
            for (int i = 0; i < nqCount; i++)
            {
                if (i < writeResult.Count)
                {
                    gCountArr[i] = (short)writeResult[i].Item2;
                }
                else
                {
                    nqCountArr[i] = -1;
                }
            }

            ////外圈，内圈，滚子
            //var w = writeResult.Select(item=>(Int16)item.Item1).ToArray();
            //var n = writeResult.Select(item=>(Int16)item.Item2).ToArray();
            //var g = writeResult.Select(item=>(Int16)item.Item3).ToArray();

            var tasks = new[]
            {
                ConnectPLc.BatchWriteInt16(15000, wqCountArr),
                ConnectPLc.BatchWriteInt16(15200, nqCountArr),
                ConnectPLc.BatchWriteInt16(15400, gCountArr),
            };

            return await Task.WhenAll(tasks);
        }

        /// <summary>
        ///验证是否可以匹配
        /// </summary>
        /// <returns></returns>
        public Int16 isCanMatch()
        {
            return ConnectPLc.ReadInt(9004);
        }

        /// <summary>
        /// 匹配完成后写入
        /// </summary>
        /// <param name="mathOkCount"></param>
        /// <param name="isFinsh"></param>
        /// <returns></returns>
        public async Task<bool[][]> WriteResult(Int16 mathOkCount, Int16 isFinsh)
        {
            var Tasks = new[]
            {
                ConnectPLc.BatchWriteInt16(9020, new[] { mathOkCount }),
                ConnectPLc.BatchWriteInt16(9024, new[] { isFinsh }),
            };

            return await Task.WhenAll(Tasks);
        }
    }
}
