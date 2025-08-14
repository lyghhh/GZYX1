namespace GZYX.ViewC
{
    partial class SetView
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new AntdUI.Panel();
            sava = new AntdUI.Button();
            add = new AntdUI.Button();
            load = new AntdUI.Button();
            panel2 = new AntdUI.Panel();
            table1 = new AntdUI.Table();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(sava);
            panel1.Controls.Add(add);
            panel1.Controls.Add(load);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1426, 88);
            panel1.TabIndex = 0;
            panel1.Text = "panel1";
            // 
            // sava
            // 
            sava.Location = new Point(199, 25);
            sava.Margin = new Padding(4);
            sava.Name = "sava";
            sava.Size = new Size(178, 52);
            sava.TabIndex = 2;
            sava.Text = "保存";
            sava.Type = AntdUI.TTypeMini.Warn;
            sava.Click += sava_Click;
            // 
            // add
            // 
            add.Location = new Point(0, 25);
            add.Margin = new Padding(4);
            add.Name = "add";
            add.Size = new Size(178, 52);
            add.TabIndex = 1;
            add.Text = "新增";
            add.Type = AntdUI.TTypeMini.Success;
            add.Click += add_Click;
            // 
            // load
            // 
            load.Location = new Point(409, 25);
            load.Margin = new Padding(4);
            load.Name = "load";
            load.Size = new Size(178, 52);
            load.TabIndex = 0;
            load.Text = "刷新";
            load.Type = AntdUI.TTypeMini.Primary;
            load.Click += button1_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(table1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 88);
            panel2.Margin = new Padding(4);
            panel2.Name = "panel2";
            panel2.Size = new Size(1426, 742);
            panel2.TabIndex = 1;
            panel2.Text = "panel2";
            // 
            // table1
            // 
            table1.Dock = DockStyle.Fill;
            table1.EditMode = AntdUI.TEditMode.Click;
            table1.Gap = 12;
            table1.Location = new Point(0, 0);
            table1.Margin = new Padding(4);
            table1.Name = "table1";
            table1.Size = new Size(1426, 742);
            table1.TabIndex = 0;
            table1.Text = "table1";
            // 
            // SetView
            // 
            AutoScaleDimensions = new SizeF(13F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(4);
            Name = "SetView";
            Size = new Size(1426, 830);
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel panel1;
        private AntdUI.Panel panel2;
        private AntdUI.Table table1;
        private AntdUI.Button load;
        private AntdUI.Button add;
        private AntdUI.Button sava;
    }
}
