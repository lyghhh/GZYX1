using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AntdUI;
using GZYX.BatchFormula;
using GZYX.Tool;
using GZYX.ViewC;
using Microsoft.Extensions.Configuration;
using static System.Windows.Forms.Design.AxImporter;

namespace GZYX
{
    public partial class PreselectionAllocation : Form
    {
        private string BfilePath { get; set; }
        private string PfilePath { get; set; }
        private ConnectPLc ConnectPLc { get; set; }

        private PlcSets PlcBSets { get; set; } = new PlcSets();
        private PlcSets PlcVSets { get; set; } = new PlcSets();

        /// <summary>
        /// 是否连接PLC
        /// </summary>
        private bool isConectPlc { get; set; }

        /// <summary>
        /// PLC 基础配置
        /// </summary>
        private PlcBasic PlcBasic { get; set; }

        /// <summary>
        /// 任务超时时间（毫秒）
        /// </summary>
        private int TaskTimeoutMs { get; set; } = 30000; // 默认30秒

        /// <summary>
        /// PLC心跳检测间隔（毫秒）
        /// </summary>
        private int HeartbeatIntervalMs { get; set; } = 5000; // 默认5秒

        /// <summary>
        /// 心跳检测取消令牌
        /// </summary>
        private CancellationTokenSource heartbeatCancellationTokenSource;

        /// <summary>
        /// 日志文件路径
        /// </summary>
        private string LogFilePath { get; set; }

        /// <summary>
        /// 日志写入锁
        /// </summary>
        private readonly object logLock = new object();

        public PreselectionAllocation()
        {
            InitializeComponent();
            isConectPlc = false;
            ConfigurationBuilder builder = new ConfigurationBuilder();

            builder.AddJsonFile("appSetting.json");
            IConfiguration configuration = builder.Build();

            // 2、读取配置信息
            BfilePath = configuration["AppSettings:BfilePath"];
            PfilePath = configuration["AppSettings:PfilePath"];
            
            // 初始化日志文件路径
            LogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", $"TaskLog_{DateTime.Now:yyyyMMdd}.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(LogFilePath));

            LoadSet();
            Connect();
        }

        /// <summary>
        /// 窗体加载事件
        /// </summary>
        private void PreselectionAllocation_Load(object sender, EventArgs e)
        {
            WriteLog("系统启动", "PreselectionAllocation窗体已加载");
        }

        /// <summary>
        /// 加载设置
        /// </summary>
        public void LoadSet()
        {
            try
            {
                PlcBasic = JsonHelper.LoadData<PlcBasic>(BfilePath);
                PlcVSets = JsonHelper.LoadData<PlcSets>(PfilePath);
                WriteLog("配置加载", "成功加载PLC基础配置和变量配置");
            }
            catch (Exception ex)
            {
                WriteLog("配置加载", $"加载失败: {ex.Message}", LogLevel.Error);
                AntdUI.Message.error(this.FindForm(), $"加载失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 日志级别枚举
        /// </summary>
        public enum LogLevel
        {
            Info,
            Warning,
            Error,
            Success
        }

        /// <summary>
        /// 写入日志
        /// </summary>
        /// <param name="category">日志分类</param>
        /// <param name="message">日志消息</param>
        /// <param name="level">日志级别</param>
        private void WriteLog(string category, string message, LogLevel level = LogLevel.Info)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                string logEntry = $"[{timestamp}] [{level}] [{category}] {message}";

                // 写入文件
                lock (logLock)
                {
                    File.AppendAllText(LogFilePath, logEntry + Environment.NewLine);
                }

                // 更新UI日志控件
                if (logTextBox.InvokeRequired)
                {
                    logTextBox.Invoke(new Action(() => UpdateLogTextBox(logEntry, level)));
                }
                else
                {
                    UpdateLogTextBox(logEntry, level);
                }
            }
            catch (Exception ex)
            {
                // 避免日志记录本身出错导致程序崩溃
                Console.WriteLine($"日志记录失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 更新日志文本框
        /// </summary>
        /// <param name="logEntry">日志条目</param>
        /// <param name="level">日志级别</param>
        private void UpdateLogTextBox(string logEntry, LogLevel level)
        {
            // 根据日志级别设置颜色
            Color logColor = level switch
            {
                LogLevel.Error => Color.Red,
                LogLevel.Warning => Color.Yellow,
                LogLevel.Success => Color.LimeGreen,
                _ => Color.White
            };

            logTextBox.SelectionStart = logTextBox.TextLength;
            logTextBox.SelectionLength = 0;
            logTextBox.SelectionColor = logColor;
            logTextBox.AppendText(logEntry + Environment.NewLine);
            logTextBox.SelectionColor = logTextBox.ForeColor;
            logTextBox.ScrollToCaret();

            // 限制日志行数，避免内存占用过大
            if (logTextBox.Lines.Length > 1000)
            {
                var lines = logTextBox.Lines.Skip(200).ToArray();
                logTextBox.Lines = lines;
            }
        }

        private static (int start, int end) ParseAddress(string input)
        {
            int index = input.IndexOf('-');
            if (index == -1)
                throw new FormatException("Invalid address format");

            return (
                start: int.Parse(input.AsSpan(0, index)),
                end: int.Parse(input.AsSpan(index + 1))
            );
        }

        /// <summary>
        /// 开始匹配任务（带超时重试机制）
        /// </summary>
        /// <returns></returns>
        public async Task StartTask()
        {
            int retryCount = 0;
            const int maxRetries = 3;
            
            while (retryCount <= maxRetries)
            {
                try
                {
                    WriteLog("任务执行", $"开始执行匹配任务 (第{retryCount + 1}次尝试)");
                    
                    // 使用CancellationTokenSource实现超时控制
                    using var cts = new CancellationTokenSource(TaskTimeoutMs);
                    
                    await ExecuteTaskWithTimeout(cts.Token);
                    
                    WriteLog("任务执行", "匹配任务执行成功", LogLevel.Success);
                    return; // 成功执行，退出重试循环
                }
                catch (OperationCanceledException) when (retryCount < maxRetries)
                {
                    retryCount++;
                    WriteLog("任务执行", $"任务执行超时({TaskTimeoutMs}ms)，准备第{retryCount + 1}次重试", LogLevel.Warning);
                    await Task.Delay(2000); // 重试前等待2秒
                }
                catch (OperationCanceledException)
                {
                    WriteLog("任务执行", $"任务执行超时，已达到最大重试次数({maxRetries})", LogLevel.Error);
                    throw;
                }
                catch (Exception ex) when (retryCount < maxRetries)
                {
                    retryCount++;
                    WriteLog("任务执行", $"任务执行失败: {ex.Message}，准备第{retryCount + 1}次重试", LogLevel.Warning);
                    await Task.Delay(2000); // 重试前等待2秒
                }
                catch (Exception ex)
                {
                    WriteLog("任务执行", $"任务执行失败，已达到最大重试次数: {ex.Message}", LogLevel.Error);
                    throw;
                }
            }
        }

        /// <summary>
        /// 执行带超时控制的任务
        /// </summary>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns></returns>
        private async Task ExecuteTaskWithTimeout(CancellationToken cancellationToken)
        {
            // 使用 ConcurrentDictionary 解决线程安全问题
            var options1 = new ConcurrentDictionary<string, double[]>();
            var tasks = new List<Task>();

            WriteLog("数据读取", $"开始读取PLC数据，共{PlcVSets.plcSetLists.Count}个配置项");

            foreach (var plc in PlcVSets.plcSetLists)
            {
                cancellationToken.ThrowIfCancellationRequested();
                
                if (plc.isReadToPlc)
                {
                    string input = plc.PlcAddress;
                    var voltage = plc.Voltage; // 避免闭包捕获问题

                    tasks.Add(
                        Task.Run(async () =>
                        {
                            try
                            {
                                cancellationToken.ThrowIfCancellationRequested();
                                
                                var (start, end) = ParseAddress(input);
                                int count = (end - start + 1) / 2;

                                WriteLog("PLC读取", $"读取电压{voltage}，地址{input}，数量{count}");
                                
                                var getresult = ConnectPLc.ReadFloats(start, count);
                                var result = getresult.Select(item => (double)item).ToArray();
                                options1[voltage] = result;
                                
                                WriteLog("PLC读取", $"成功读取电压{voltage}数据，值: [{string.Join(", ", result.Take(3))}...]");
                            }
                            catch (Exception ex)
                            {
                                WriteLog("PLC读取", $"读取电压{voltage}失败: {ex.Message}", LogLevel.Error);
                                throw;
                            }
                        }, cancellationToken)
                    );
                }
                else if (!plc.isReadToPlc && plc.constData != -1)
                {
                    tasks.Add(
                        Task.Run(() =>
                        {
                            cancellationToken.ThrowIfCancellationRequested();
                            options1[plc.Voltage] = new[] { (double)plc.constData };
                            WriteLog("常量数据", $"使用常量值: 电压{plc.Voltage} = {plc.constData}");
                        }, cancellationToken)
                    );
                }
            }

            // 等待所有任务完成
            await Task.WhenAll(tasks);
            cancellationToken.ThrowIfCancellationRequested();

            WriteLog("数据处理", $"数据读取完成，共获取{options1.Count}组数据");

            // 数据排序和优化计算
            List<KeyValuePair<string, double[]>> sorted = options1
                .OrderBy(kv => kv.Key)
                .ToList();
                
            var optimizer = new HighVolumeParameterOptimizer(sorted);

            WriteLog("优化计算", $"开始优化计算，目标值: {PlcBasic.TatgetValue}");
            
            var result = optimizer.FindClosestCombination(
                PlcBasic.vRelationShip,
                PlcBasic.TatgetValue
            );
            
            cancellationToken.ThrowIfCancellationRequested();

            // 根据输入的索引顺序整合
            List<int> OrderList = new List<int>();
            foreach (char c in PlcBasic.outVOrder.ToUpper())
            {
                if (char.IsLetter(c))
                {
                    int position = c - 'A' + 1;
                    OrderList.Add(position);
                }
            }

            // 记录优化结果
            WriteLog("优化结果", $"总组合数: {result.TotalCombinations}", LogLevel.Success);
            WriteLog("优化结果", $"最佳组合索引: {result.CombinationIndex}", LogLevel.Success);
            WriteLog("优化结果", $"最佳值: {result.BestValue}", LogLevel.Success);
            WriteLog("优化结果", $"目标值: {result.TargetValue}", LogLevel.Success);
            WriteLog("优化结果", $"绝对误差: {result.AbsoluteError}", LogLevel.Success);
            WriteLog("优化结果", $"相对误差: {result.RelativeError:P}", LogLevel.Success);
            WriteLog("优化结果", $"索引组合: [{string.Join(", ", result.VariableIndices)}]", LogLevel.Success);
            WriteLog("优化结果", $"输出顺序: {PlcBasic.outVOrder}", LogLevel.Success);

            foreach (var item in OrderList)
            {
                if (result.VariableIndices.Count > item - 1)
                {
                    var variableIndex = result.VariableIndices[item - 1];
                    WriteLog("输出参数", $"位置{item}: 变量索引{variableIndex}");
                }
            }
        }

        /// <summary>
        /// 连接PLC
        /// </summary>
        public void Connect()
        {
            try
            {
                // 检查PLC是否已经连接
                if (isConectPlc && ConnectPLc != null)
                {
                    WriteLog("PLC连接", "PLC已经连接，无需重复连接", LogLevel.Info);
                    return;
                }
                
                WriteLog("PLC连接", $"尝试连接PLC: {PlcBasic.PLCIP}:{PlcBasic.Port}");
                
                ConnectPLc = new ConnectPLc(PlcBasic.PLCIP, PlcBasic.Port);
                bool isConnect = ConnectPLc.IsConnectPLc();
                
                if (isConnect)
                {
                    PlcStatus.BackColor = Color.Green;
                    PlcStatus.Text = "连接成功";
                    isConectPlc = true;
                    
                    WriteLog("PLC连接", "PLC连接成功", LogLevel.Success);
                    
                    // 启动心跳检测
                    StartHeartbeatMonitoring();
                    
                    // 启动匹配监听
                    Task.Factory.StartNew(async () =>
                    {
                        await CanMasth();
                    });
                }
                else
                {
                    PlcStatus.BackColor = Color.Red;
                    PlcStatus.Text = "连接失败";
                    isConectPlc = false;
                    WriteLog("PLC连接", "PLC连接失败", LogLevel.Error);
                }
            }
            catch (Exception ex)
            {
                PlcStatus.BackColor = Color.Red;
                PlcStatus.Text = "连接异常";
                isConectPlc = false;
                WriteLog("PLC连接", $"PLC连接异常: {ex.Message}", LogLevel.Error);
            }
        }

        /// <summary>
        /// 启动PLC心跳检测
        /// </summary>
        private void StartHeartbeatMonitoring()
        {
            // 停止之前的心跳检测
            StopHeartbeatMonitoring();
            
            heartbeatCancellationTokenSource = new CancellationTokenSource();
            var token = heartbeatCancellationTokenSource.Token;
            
            Task.Factory.StartNew(async () =>
            {
                WriteLog("心跳检测", "PLC心跳检测已启动");
                
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        await Task.Delay(HeartbeatIntervalMs, token);
                        
                        if (token.IsCancellationRequested) break;
                        
                        // 执行心跳检测 - 尝试读取一个简单的地址
                        bool heartbeatResult = await CheckPlcHeartbeat();
                        
                        if (heartbeatResult)
                        {
                            if (!isConectPlc)
                            {
                                // PLC重新连接成功
                                isConectPlc = true;
                                this.Invoke(new Action(() =>
                                {
                                    PlcStatus.BackColor = Color.Green;
                                    PlcStatus.Text = "连接成功";
                                }));
                                WriteLog("心跳检测", "PLC连接已恢复", LogLevel.Success);
                            }
                        }
                        else
                        {
                            if (isConectPlc)
                            {
                                // PLC连接丢失
                                isConectPlc = false;
                                this.Invoke(new Action(() =>
                                {
                                    PlcStatus.BackColor = Color.Red;
                                    PlcStatus.Text = "连接丢失";
                                }));
                                WriteLog("心跳检测", "PLC连接丢失", LogLevel.Warning);
                            }
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        WriteLog("心跳检测", $"心跳检测异常: {ex.Message}", LogLevel.Error);
                    }
                }
                
                WriteLog("心跳检测", "PLC心跳检测已停止");
            }, token);
        }

        /// <summary>
        /// 停止PLC心跳检测
        /// </summary>
        private void StopHeartbeatMonitoring()
        {
            heartbeatCancellationTokenSource?.Cancel();
            heartbeatCancellationTokenSource?.Dispose();
            heartbeatCancellationTokenSource = null;
        }

        /// <summary>
        /// 检查PLC心跳
        /// </summary>
        /// <returns>心跳检测结果</returns>
        private async Task<bool> CheckPlcHeartbeat()
        {
            try
            {
                // 尝试读取一个简单的地址来检测PLC连接状态
                // 这里使用一个固定的地址进行心跳检测
                var heartbeatResult = ConnectPLc.ReadInt(0); // 读取D0地址
                return true;
            }
            catch
            {
                return false;
            }
        }

        int StartTaskIndex = 0;
        /// <summary>
        /// 监听是否可以启动匹配
        /// </summary>
        /// <returns></returns>
        private async Task CanMasth()
        {
            WriteLog("匹配监听", "开始监听PLC匹配信号");
            
            while (true)
            {
                try
                {
                    if (!isConectPlc)
                    {
                        await Task.Delay(5000); // PLC未连接时等待更长时间
                        continue;
                    }

                    var matchData = ConnectPLc.ReadInt(PlcBasic.isCanMatchAddress);
                    
                    if (matchData == PlcBasic.isOkCanMath && StartTaskIndex == 0)
                    {
                        StartTaskIndex++;
                        WriteLog("匹配监听", $"检测到匹配信号，值: {matchData}，开始执行匹配任务");
                        
                        // 更新匹配状态显示
                        this.Invoke(new Action(() =>
                        {
                            mathStatus.Text = "正在匹配";
                            mathStatus.BackColor = Color.Yellow;
                        }));
                        
                        try
                        {
                            await StartTask();
                            
                            // 匹配成功
                            this.Invoke(new Action(() =>
                            {
                                mathStatus.Text = "匹配完成";
                                mathStatus.BackColor = Color.LightGreen;
                            }));
                            
                            WriteLog("匹配监听", "匹配任务执行完成", LogLevel.Success);
                        }
                        catch (Exception ex)
                        {
                            // 匹配失败
                            this.Invoke(new Action(() =>
                            {
                                mathStatus.Text = "匹配失败";
                                mathStatus.BackColor = Color.LightCoral;
                            }));
                            
                            WriteLog("匹配监听", $"匹配任务执行失败: {ex.Message}", LogLevel.Error);
                        }
                        finally
                        {
                            StartTaskIndex = 0; // 重置任务索引，允许下次匹配
                            
                            // 延迟后恢复等待状态
                            await Task.Delay(3000);
                            this.Invoke(new Action(() =>
                            {
                                mathStatus.Text = "等待匹配";
                                mathStatus.BackColor = SystemColors.Control;
                            }));
                        }
                    }

                    await Task.Delay(1000);
                }
                catch (Exception ex)
                {
                    WriteLog("匹配监听", $"监听过程中发生异常: {ex.Message}", LogLevel.Error);
                    await Task.Delay(5000); // 异常时等待更长时间
                }
            }
        }

        /// <summary>
        /// 窗体关闭时的清理工作
        /// </summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try
            {
                WriteLog("系统关闭", "正在关闭系统并清理资源");
                
                // 停止心跳检测
                StopHeartbeatMonitoring();
                
                // 关闭PLC连接
                ConnectPLc?.Client?.Close();
                
                WriteLog("系统关闭", "系统已安全关闭", LogLevel.Success);
            }
            catch (Exception ex)
            {
                WriteLog("系统关闭", $"关闭过程中发生异常: {ex.Message}", LogLevel.Error);
            }
            finally
            {
                base.OnFormClosed(e);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowAddDialog(); 
        }

        private void ShowAddDialog()
        {
            var parentForm = this.FindForm();
            var form = new AntdUI.Drawer.Config(
                parentForm,
                new AntdUI.Panel
                {
                    Size = new Size(800, 600),
                    Controls = { new SetView() { Dock = DockStyle.Fill } },
                }
            )
            {
                Align = TAlignMini.Right,
            };

            AntdUI.Drawer.open(form);
        }


        private void button2_Click(object sender, EventArgs e)
        {
            var parentForm = this.FindForm();
            var form = new AntdUI.Drawer.Config(
                parentForm,
                new AntdUI.Panel
                {
                    Size = new Size(800, 600),
                    Controls = { new PlcBasicSet() { Dock = DockStyle.Fill } },
                }
            )
            {
                Align = TAlignMini.Right,
            };

            AntdUI.Drawer.open(form);
        }

        /// <summary>
        /// 手动PLC连接按钮点击事件
        /// </summary>
        private void button1_Click_1(object sender, EventArgs e) 
        {
            WriteLog("手动操作", "用户点击手动连接PLC按钮");
            Connect();
        }

        /// <summary>
        /// 手动匹配按钮点击事件
        /// </summary>
        private async void MatchClick_Click(object sender, EventArgs e)
        {
            if (!isConectPlc)
            {
                WriteLog("手动匹配", "PLC未连接，无法执行手动匹配", LogLevel.Warning);
                AntdUI.Message.warn(this, "PLC未连接，请先连接PLC");
                return;
            }

            WriteLog("手动匹配", "用户触发手动匹配");
            
            try
            {
                // 更新状态显示
                mathStatus.Text = "手动匹配中";
                mathStatus.BackColor = Color.Orange;
                
                await StartTask();
                
                // 匹配成功
                mathStatus.Text = "手动匹配完成";
                mathStatus.BackColor = Color.LightGreen;
                
                WriteLog("手动匹配", "手动匹配执行成功", LogLevel.Success);
                AntdUI.Message.success(this, "手动匹配执行成功");
                
                // 3秒后恢复等待状态
                await Task.Delay(3000);
                mathStatus.Text = "等待匹配";
                mathStatus.BackColor = SystemColors.Control;
            }
            catch (Exception ex)
            {
                // 匹配失败
                mathStatus.Text = "手动匹配失败";
                mathStatus.BackColor = Color.LightCoral;
                
                WriteLog("手动匹配", $"手动匹配执行失败: {ex.Message}", LogLevel.Error);
                AntdUI.Message.error(this, $"手动匹配失败: {ex.Message}");
                
                // 3秒后恢复等待状态
                await Task.Delay(3000);
                mathStatus.Text = "等待匹配";
                mathStatus.BackColor = SystemColors.Control;
            }
        }

        /// <summary>
        /// 日志数据按钮点击事件
        /// </summary>
        private void History_Set_Click(object sender, EventArgs e)
        {
            try
            {
                WriteLog("日志查看", "用户打开日志文件");
                
                if (File.Exists(LogFilePath))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = LogFilePath,
                        UseShellExecute = true
                    });
                }
                else
                {
                    AntdUI.Message.warn(this, "日志文件不存在");
                    WriteLog("日志查看", "日志文件不存在", LogLevel.Warning);
                }
            }
            catch (Exception ex)
            {
                WriteLog("日志查看", $"打开日志文件失败: {ex.Message}", LogLevel.Error);
                AntdUI.Message.error(this, $"打开日志文件失败: {ex.Message}");
            }
        }
    }
}
