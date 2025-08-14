using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AntdUI;
using GZYX.Tool;
using Microsoft.Extensions.Configuration;

namespace GZYX.ViewC
{
    public partial class SetView : UserControl
    {
        private string filePath { get; set; }
        PlcSets dataSource;

        public SetView()
        {

            InitializeComponent();
            InitTableColumns();
            loadConfig();
        }

        public void loadConfig()
        {
            ConfigurationBuilder builder = new ConfigurationBuilder();
            builder.AddJsonFile("appSetting.json");
            IConfiguration configuration = builder.Build();

            // 2、读取配置信息
            filePath = configuration["AppSettings:PfilePath"];

            // 加载保存的数据
            LoadSet();
        }

        /// <summary>
        /// 加载设置
        /// </summary>
        private void LoadSet()
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                var loadedData = JsonHelper.LoadData<PlcSets>(filePath);
                if (loadedData != null && loadedData.plcSetLists.Count > 0)
                {
                    dataSource = loadedData;
                    table1.DataSource = dataSource.plcSetLists;
                    table1.Refresh();
                }
                else
                {
                    dataSource = new PlcSets();
                    table1.DataSource = dataSource.plcSetLists;
                    table1.Refresh();
                }
            }
        }

        private void InitTableColumns()
        {
            try
            {
                // 1. 初始化表格列
                table1.Columns = new ColumnCollection
                {
                    new Column("Name", "配件").SetEditable(true).SetFixed(),
                    new Column("Voltage", "变量名").SetEditable(true).SetFixed(),
                    new ColumnSwitch("isReadToPlc", "PLC取值 ", ColumnAlign.Center),
                    new Column("PlcAddress", "PLC地址区间", ColumnAlign.Center),
                    new Column("constData", "常量值").SetFixed(),
                    new ColumnSwitch("isWriteToPlc", "输出PLC", ColumnAlign.Center),
                    new Column("Action", "操作").SetFixed().SetWidth("auto"),
                };

                // 2. 绑定数据
                if (dataSource == null || dataSource.plcSetLists.Count == 0)
                {
                    table1.DataSource = new PlcSets().plcSetLists;
                }
                else
                {
                    table1.DataSource = dataSource.plcSetLists;
                }
                table1.CellClick += Table1_CellClick;
                table1.CellButtonClick += Table1_CellButtonClick;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Table1_CellButtonClick(object sender, TableButtonEventArgs e)
        {
            var u = (PlcSet)e.Record;
         
            var buttontext = e.Btn.Text;
          

            if (buttontext == "删除")
            {
                dataSource.plcSetLists.Remove(u);
                table1.Refresh();

                // 保存数据到文件
                if (!string.IsNullOrEmpty(filePath))
                {
                    JsonHelper.SaveData(filePath, dataSource);
                }
            }
        }

        private void Table1_CellClick(object sender, TableClickEventArgs e)
        {
            Console.WriteLine("点击");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                LoadSet();
                AntdUI.Message.success(this.FindForm(), $"刷新成功");
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this.FindForm(), $"刷新失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 新增按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void add_Click(object sender, EventArgs e)
        {
            ShowAddDialog();
        }

        /// <summary>
        /// 显示新增对话框
        /// </summary>
        private void ShowAddDialog()
        {
            var parentForm = this.FindForm();
            var form = new AntdUI.Modal.Config(
                parentForm,
                "新增设置",
                new AntdUI.Panel
                {
                    Size = new Size(400, 300),
                    Controls =
                    {
                        
                      
                        new AntdUI.Label
                        {
                            Text = "变量名:",
                            Location = new Point(20, 20),
                            Size = new Size(80, 30),
                        },
                        new AntdUI.Input
                        {
                            Name = "txtVoltage",
                            Location = new Point(110, 20),
                            Size = new Size(250, 30),
                        },
                        new AntdUI.Label
                        {
                            Text = "PLC地址:",
                            Location = new Point(20, 60),
                            Size = new Size(80, 30),
                        },
                        new AntdUI.Input
                        {
                            Name = "txtPlcAddress",
                            Location = new Point(110, 60),
                            Size = new Size(250, 30),
                        },
                        new AntdUI.Label
                        {
                            Text = "常量值:",
                            Location = new Point(20, 100),
                            Size = new Size(80, 30),
                        },
                        new AntdUI.InputNumber
                        {
                            Name = "numConstData",
                            Location = new Point(110, 100),
                            Size = new Size(250, 30),
                        },
                        new AntdUI.Label
                        {
                            Text = "PLC取值:",
                            Location = new Point(20, 140),
                            Size = new Size(80, 30),
                        },
                        new AntdUI.Switch
                        {
                            Name = "swReadToPlc",
                            Location = new Point(110, 140),
                            Size = new Size(80, 30),
                        },
                        new AntdUI.Label
                        {
                            Text = "输出PLC:",
                            Location = new Point(20, 180),
                            Size = new Size(80, 30),
                        },
                        new AntdUI.Switch
                        {
                            Name = "swWriteToPlc",
                            Location = new Point(110, 180),
                            Size = new Size(80, 30),
                        },
                          new AntdUI.Label
                        {
                            Text = "配件名:",
                            Location = new Point(20,210),
                            Size = new Size(80, 30),
                        },

                        new AntdUI.Input
                        {
                            Name = "PName",
                            Location = new Point(110, 210),
                            Size = new Size(250, 30),
                        },





                    },
                }
            )
            {
                OnOk = (config) =>
                {
                    try
                    {
                        var panel = (AntdUI.Panel)config.Content;
                        var Pname= panel
                            .Controls.OfType<AntdUI.Input>()
                            .FirstOrDefault(c => c.Name == "PName");
                        var txtVoltage = panel
                            .Controls.OfType<AntdUI.Input>()
                            .FirstOrDefault(c => c.Name == "txtVoltage");
                        var txtPlcAddress = panel
                            .Controls.OfType<AntdUI.Input>()
                            .FirstOrDefault(c => c.Name == "txtPlcAddress");
                        var numConstData = panel
                            .Controls.OfType<AntdUI.InputNumber>()
                            .FirstOrDefault(c => c.Name == "numConstData");
                        var swReadToPlc = panel
                            .Controls.OfType<AntdUI.Switch>()
                            .FirstOrDefault(c => c.Name == "swReadToPlc");
                        var swWriteToPlc = panel
                            .Controls.OfType<AntdUI.Switch>()
                            .FirstOrDefault(c => c.Name == "swWriteToPlc");

                        if (string.IsNullOrWhiteSpace(txtVoltage?.Text))
                        {
                            AntdUI.Message.error(parentForm, "请输入变量名");
                            return false;
                        }

                        var newItem = new PlcSet
                        {
                            Name = Pname?.Text ?? "",
                            Voltage = txtVoltage.Text,
                            PlcAddress = txtPlcAddress?.Text ?? "",
                            constData = (int)(numConstData?.Value ?? 0),
                            isReadToPlc = swReadToPlc?.Checked ?? false,
                            isWriteToPlc = swWriteToPlc?.Checked ?? false,
                        };

                        if (dataSource == null)
                        {
                            dataSource = null;
                        }

                        dataSource.plcSetLists.Add(newItem);

                        table1.Invoke(
                            new Action(() =>
                            {
                                table1.DataSource = dataSource.plcSetLists;
                                table1.Refresh();
                            })
                        );

                        // 保存数据到文件
                        if (!string.IsNullOrEmpty(filePath))
                        {
                            JsonHelper.SaveData(filePath, dataSource);
                        }

                        AntdUI.Message.success(parentForm, "新增成功");
                        return true;
                    }
                    catch (Exception ex)
                    {
                        AntdUI.Message.error(parentForm, $"新增失败: {ex.Message}");
                        return false;
                    }
                },
            };

            AntdUI.Modal.open(form);
        }

        /// <summary>
        /// 保存按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sava_Click(object sender, EventArgs e)
        {
            try
            {
                JsonHelper.SaveData(filePath, dataSource);
                AntdUI.Message.success(this.FindForm(), $"保存成功");
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this.FindForm(), $"保存失败: {ex.Message}");
            }
        }
    }
}
