namespace GZYX
{
    partial class UserControl1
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
            table1 = new AntdUI.Table();
            button1 = new Button();
            SuspendLayout();
            // 
            // table1
            // 
            table1.AllowDrop = true;
            table1.BackColor = SystemColors.ButtonShadow;
            table1.ColumnBack = SystemColors.ActiveCaption;
            table1.ColumnFont = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            table1.ColumnFore = SystemColors.ActiveBorder;
            table1.DefaultExpand = true;
            table1.Gap = 12;
            table1.Location = new Point(86, 46);
            table1.MultipleRows = true;
            table1.Name = "table1";
            table1.Size = new Size(1037, 289);
            table1.TabIndex = 0;
            table1.Text = "table1";
            table1.UseWaitCursor = true;
            // 
            // button1
            // 
            button1.Location = new Point(844, 469);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 1;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // UserControl1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(table1);
            Controls.Add(button1);
            Name = "UserControl1";
            Size = new Size(1244, 579);
            ResumeLayout(false);
        }

        #endregion
        private Button button1;
        public AntdUI.Table table1;
    }
}
