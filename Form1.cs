using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using GZYX.BatchFormula;
using GZYX.MathTool;
using GZYX.Tool;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;

namespace GZYX
{
    public partial class 滚子预选 : Form
    {
        private ConnectPLc connectPLc { get; set; }
        private FormSets FormSets { get; set; }
        private string filepath { get; set; }
        private string PLCIP { get; set; }
        private List<double> DwLists { get; set; }

        private double B { get; set; }
        private double fmin { get; set; }
        private double fmax { get; set; }

        private string pState { get; set; }

        private int Count { get; set; }

        private short isCanMath { get; set; }
        private short wqCount { get; set; }
        private short nqCount { get; set; }

        private System.Threading.Timer Timer { get; set; }

        private short StartIndex = 0;

        private string SavafilePath { get; set; }

        public 滚子预选()
        {
            InitializeComponent();

            ConfigurationBuilder builder = new ConfigurationBuilder();

            builder.AddJsonFile("appSetting.json");
            IConfiguration configuration = builder.Build();

            // 2、读取配置信息

            filepath = configuration["AppSettings:filePath"];
            loadFormSet();
            Connect();
        }

        #region 连接PLC
        public void Connect()
        {
            connectPLc = new ConnectPLc(PLCIP);
            bool isConnect = connectPLc.IsConnectPLc();
            if (isConnect)
            {
                PlcStatus.BackColor = Color.Green;
                PlcStatus.Text = "连接成功";
                Task.Factory.StartNew(async () =>
                {
                    await CanMasth();
                });
            }
            else
            {
                MessageBox.Show("连接失败");
            }
        }

        #endregion


        #region 监听是否可以匹配
        public async Task CanMasth()
        {
            while (true)
            {
                var result = connectPLc.ReadInt(9004);
                var RwqCount = connectPLc.ReadInt(9000);
                var RnqCount = connectPLc.ReadInt(9002);
                var okCount = connectPLc.ReadInt(9020);

                Invoke(() =>
                {
                    wqCountText.Text = RwqCount.ToString();
                    nqCountText.Text = RnqCount.ToString();
                    okCountText.Text = okCount.ToString();
                });

                await Console.Out.WriteLineAsync(isCanMath + "");

                if (result == isCanMath)
                {
                    await Console.Out.WriteLineAsync("请求匹配");
                    StartIndex++;
                    if (StartIndex == 1)
                    {
                        wqCount = RwqCount;
                        nqCount = RnqCount;
                        await StartMatch();
                        await Console.Out.WriteLineAsync("开始匹配");
                    }
                }
                await Task.Delay(1000);
            }
        }

        #endregion


        #region 匹配流程
        public async Task StartMatch()
        {
            try
            {
                Invoke(() =>
                {
                    okCountText.Text = "0";
                });
                //采集内外圈数据
                var getdatas = new GetData(connectPLc);
                var resultDatas = await getdatas.GetNWData(
                    this.B,
                    this.DwLists,
                    this.fmax,
                    this.fmin,
                    wqCount,
                    nqCount
                );
                Invoke(() =>
                {
                    pStatus.Text = "开始匹配！";
                    pStatus.BackColor = Color.Yellow;
                });

                // 开始匹配，获取匹配结果
                var outPutTool = new OutPutResult(resultDatas);

                var mathResults = outPutTool.GetResult();
                Invoke(() =>
                {
                    pStatus.Text = "匹配完成,写入数据...！";
                    pStatus.BackColor = Color.Green;
                });
                var Writeresult = await getdatas.WriteToPLC(mathResults, wqCount, nqCount);

                var aWriteresult = await getdatas.WriteResult((short)mathResults.Count, 1);

                Invoke(() =>
                {
                    Console.WriteLine("匹配方案 (外圈编号, 内圈编号, 滚动体类型编号):");
                    pStatus.Text = "匹配完成！";
                    DataTable dt = new DataTable("Datas");
                    DataColumn dc = new DataColumn();
                    dt.Columns.Add("外圈编号", typeof(int));
                    dt.Columns.Add("内圈编号", typeof(int));
                    dt.Columns.Add("滚动体编号", typeof(int));
                    for (int i = 0; i < mathResults.Count; i++)
                    {
                        dt.Rows.Add(
                            mathResults[i].Item1,
                            mathResults[i].Item2,
                            mathResults[i].Item3
                        );
                    }

                    dataGridView2.DataSource = dt;
                });

                await Task.Run(() =>
                {
                    var fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
                    var re = resultDatas.wQDatas.Select(item => (float)item.ReData).ToList();
                    var de = resultDatas.wQDatas.Select(item => (float)item.DeData).ToList();
                    var ae = resultDatas.wQDatas.Select(item => (float)item.AeData).ToList();
                    var di = resultDatas.nQDatas.Select(item => (float)item.DiData).ToList();
                    var ri = resultDatas.nQDatas.Select(item => (float)item.RiData).ToList();
                    var ai = resultDatas.nQDatas.Select(item => (float)item.AiData).ToList();
                    var wOk = mathResults.Select(item => (short)item.Item1).ToList();
                    var nOk = mathResults.Select(item => (short)item.Item2).ToList();
                    var gOk = mathResults.Select(item => (short)item.Item3).ToList();

                    WriteToCsv.WriteToCsvAll<float>(
                        re,
                        de,
                        ae,
                        $"D:\\AAAA\\中亿\\{fileName}",
                        "外圈数据",
                        "序号,沟曲率,沟径,沟位置"
                    );
                    WriteToCsv.WriteToCsvAll<float>(
                        ri,
                        di,
                        ai,
                        $"D:\\AAAA\\中亿\\{fileName}",
                        "内圈数据",
                        "序号,沟曲率,沟径,沟位置"
                    );
                    WriteToCsv.WriteToCsvAll<short>(
                        wOk,
                        nOk,
                        gOk,
                        $"D:\\AAAA\\中亿\\{fileName}",
                        "匹配数据",
                        "序号,外圈,内圈,滚子"
                    );
                });
                StartIndex = 0;
            }
            catch (Exception e)
            {
                StartIndex = 0;

                Invoke(() =>
                {
                    pStatus.Text = "匹配错误！";
                    pStatus.BackColor = Color.Red;
                });
            }
        }

        #endregion


        #region 写入数据


        #endregion


        //加载方案
        public void loadFormSet()
        {
            FormSets = JsonHelper.LoadData<FormSets>(filepath);
            var choose = FormSets.formSets.Where(item => item.hasChoose == true).ToArray();
            if (choose.Length > 0)
            {
                Console.WriteLine(choose[0].Name);
                RenderValue(choose[0]);
            }
        }

        //渲染B值，max值 min值,滚子数据
        public void RenderValue(FormSet set)
        {
            B = set.B;
            fmin = set.fMin;
            fmax = set.fmax;
            PLCIP = set.PLCIP;
            DataTable dt = new DataTable("Datas");
            DataColumn dc = new DataColumn();
            dt.Columns.Add("滚子编号", typeof(string));
            dt.Columns.Add("滚子值", typeof(double));
            Bvalue.Text = set.B.ToString();
            fMax.Text = set.fmax.ToString();
            fMin.Text = set.fMin.ToString();
            pStatus.Text = set.pStatus.ToString();
            pCount.Text = set.pCount.ToString();
            isCanMath = set.isCanMath;
            SavafilePath = set.SavafilePath;
            string[] sarrs = set.Dw.Split(',');
            for (int i = 0; i < sarrs.Length; i++)
            {
                dt.Rows.Add($"{i}", sarrs[i]);
            }

            List<double> dwData = sarrs.Select(s => Convert.ToDouble(s)).ToList();
            DwLists = dwData;
            dataGridView1.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //var sw = System.Diagnostics.Stopwatch.StartNew();
            //var options = new Dictionary<string, double[]>
            //{
            //    ["Resistance"] = (
            //        new List<double>
            //        {
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //        }
            //    )
            //        .Take(24)
            //        .ToArray(),
            //    ["Capacitance"] = (
            //        new List<double>
            //        {
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //        }
            //    )
            //        .Take(24)
            //        .ToArray(),
            //    ["Voltage"] = (
            //        new List<double>
            //        {
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //        }
            //    )
            //        .Take(24)
            //        .ToArray(),
            //    ["Voltage1"] = (
            //        new List<double>
            //        {
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //        }
            //    )
            //        .Take(5)
            //        .ToArray(),
            //    ["Voltage2"] = (
            //        new List<double>
            //        {
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //        }
            //    )
            //        .Take(5)
            //        .ToArray(),
            //    ["Voltage3"] = (
            //        new List<double>
            //        {
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //        }
            //    )
            //        .Take(1)
            //        .ToArray(),
            //    ["Voltage4"] = (
            //        new List<double>
            //        {
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //        }
            //    )
            //        .Take(1)
            //        .ToArray(),
            //    ["Voltage5"] = (
            //        new List<double>
            //        {
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //        }
            //    )
            //        .Take(1)
            //        .ToArray(),
            //    ["Voltage6"] = (
            //        new List<double>
            //        {
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //        }
            //    )
            //        .Take(1)
            //        .ToArray(),
            //    ["Voltage7"] = (
            //        new List<double>
            //        {
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //            1.0,
            //            2.0,
            //            3.0,
            //            4,
            //            5,
            //            6,
            //            7,
            //            8,
            //            9,
            //            10,
            //        }
            //    )
            //        .Take(1)
            //        .ToArray(),
            //};

            //// 总组合数: 200 * 150 * 100 = 3,000,000
            //var optimizer = new HighVolumeParameterOptimizer<double>(options);

            //// 查找最接近目标值的组合
            //var result = optimizer.FindClosestCombination(
            //    "Voltage * (1 - Exp(-0.1/(Resistance*Capacitance)))+Voltage1+Voltage2+Voltage2+Voltage3+Voltage5+Voltage6+Voltage7",
            //    8.5
            //);

            //Console.WriteLine("最佳组合:");
            //Console.WriteLine(result.CombinationIndex);
            //Console.WriteLine($"总组合数: {result.TotalCombinations}");
            //Console.WriteLine($"最佳组合索引: {result.CombinationIndex}");
            //Console.WriteLine($"最佳值: {result.BestValue}");
            //Console.WriteLine($"目标值: {result.TargetValue}");
            //Console.WriteLine($"绝对误差: {result.AbsoluteError}");
            //Console.WriteLine($"相对误差: {result.RelativeError:P}");

            //Console.WriteLine("\n最佳组合参数:");

            //Console.WriteLine($"\n索引组合: [{string.Join(", ", result.VariableIndices)}]");
            //sw.Stop();

            //Console.WriteLine($"计算完成！耗时: {sw.Elapsed.TotalMilliseconds:0.00} ms");
            //Console.WriteLine($"处理数据量: {result.TotalCombinations:N0} 行");
            //Console.WriteLine(
            //    $"计算速度: {result.TotalCombinations / sw.Elapsed.TotalSeconds:N0} 行/秒"
            //);

            //NWData nWData = new NWData();
            //nWData.maxValue = 2;
            //nWData.minValue = 1;
            //nWData.B = 1;
            //List<int> A = new List<int>() { 1, 2 };
            //List<double> AW = new List<double>() { 1 };
            //nWData.Dw = AW;

            //nWData.wQDatas = A.Select(x => new WQData { ReData = x, DeData = x, AeData = x }).ToList();

            //nWData.nQDatas = A.Select(x => new NQData { RiData = x, DiData = x, AiData = x }).ToList();

            //nWData.minValue = -1;
            //nWData.maxValue = 1;

            //nWData.B = 10;

            //var r = new OutPutResult(nWData);
            //var d = r.GetResult();

            //Console.WriteLine("最大合格轴承数量: " + d.Count);
            //Console.WriteLine("匹配方案 (外圈编号, 内圈编号, 滚动体类型编号):");
            //foreach (var bearing in d)
            //{
            //    Console.WriteLine($"({bearing.Item1}, {bearing.Item2}, {bearing.Item3})");
            //}
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void button7_Click(object sender, EventArgs e)
        {
            FormSets.formSets[0].B = Double.Parse(Bvalue.Text);
            FormSets.formSets[0].fMin = Double.Parse(fMin.Text);
            FormSets.formSets[0].fmax = Double.Parse(fMax.Text);
            FormSets.formSets[0].pCount = int.Parse(pCount.Text);
            FormSets.formSets[0].pStatus = pStatus.Text;
            JsonHelper.SaveData(filepath, FormSets);
        }

        private void Config_Set_Click(object sender, EventArgs e)
        {
            try
            {
                var psi = new ProcessStartInfo { FileName = filepath, UseShellExecute = true };

                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void History_Set_Click(object sender, EventArgs e)
        {
            try
            {
                var psi = new ProcessStartInfo { FileName = SavafilePath, UseShellExecute = true };

                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panel6_Paint(object sender, PaintEventArgs e) { }
    }
}
