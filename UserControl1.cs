using AntdUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace GZYX
{
    // 4. 数据类必须继承NotifyProperty
    public class SampleData : NotifyProperty
    {
        private int _id;
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        private string _name;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        private int _age;
        public int Age
        {
            get => _age;
            set { _age = value; OnPropertyChanged(); }
        }

        private bool _active;
        public bool Active
        {
            get => _active;
            set { _active = value; OnPropertyChanged(); }
        }

        // 5. 操作列必须返回CellLink数组
        public CellLink[] Action => new CellLink[] {
            new CellButton("edit", "编辑"),
            new CellButton("delete", "删除", TTypeMini.Error)
        };
    }











    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
            InitTableColumns();


        }
        private List<SampleData> GetSampleData()
        {
            return new List<SampleData> {
                new SampleData { Id = 1, Name = "张三", Age = 25, Active = true },
                new SampleData { Id = 2, Name = "李四", Age = 30, Active = false },
                new SampleData { Id = 3, Name = "王五", Age = 28, Active = true }
            };
        }











        private void InitTableColumns()
        {
            try
            {
                // 1. 初始化表格列
                table1.Columns = new ColumnCollection {
                new Column("Id", "ID").SetFixed(),
                new Column("Name", "姓名").SetFixed(),
                new Column("Age", "年龄", ColumnAlign.Center),
                new ColumnSwitch("Active", "激活状态", ColumnAlign.Center),
                new Column("Action", "操作").SetFixed().SetWidth("auto")
            };

                // 2. 绑定数据
              //  table1.DataSource = GetSampleData();
                MessageBox.Show($"数据加载完成，共 {GetSampleData().Count} 条记录");

           //        table1.Columns = new AntdUI.ColumnCollection()
           //        {

                //            new AntdUI.ColumnCheck("check").SetFixed(),
                //new AntdUI.Column("name", "姓名").SetFixed().SetLocalizationTitleID("Table.Column."),
                //new AntdUI.ColumnCheck("checkTitle", "不全选标题").SetColAlign().SetLocalizationTitleID("Table.Column."),
                //new AntdUI.ColumnRadio("radio", "单选").SetLocalizationTitleID("Table.Column."),
                //new AntdUI.Column("online", "状态", AntdUI.ColumnAlign.Center).SetLocalizationTitleID("Table.Column."),
                //new AntdUI.ColumnSwitch("enable", "启用", AntdUI.ColumnAlign.Center)
                //{
                //    LocalizationTitle ="Table.Column.{id}",
                //    Call = (value, record, i_row, i_col) => {
                //        System.Threading.Thread.Sleep(2000);
                //        return value;
                //    }
                //},
                //new AntdUI.Column("age", "年龄", AntdUI.ColumnAlign.Center).SetLocalizationTitleID("Table.Column."),
                //new AntdUI.Column("address", "住址").SetLocalizationTitleID("Table.Column."),
                //new AntdUI.Column("tag", "Tag"),
                //new AntdUI.Column("imgs", "图片").SetLocalizationTitleID("Table.Column."),















                //        };
                MessageBox.Show("123");
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            InitTableColumns();
            table1.Update();
        }
    }
}
