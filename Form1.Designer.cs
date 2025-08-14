namespace GZYX
{
    partial class 滚子预选
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel4 = new Panel();
            panel2 = new Panel();
            panel7 = new Panel();
            dataGridView2 = new DataGridView();
            panel6 = new Panel();
            nqCountText = new TextBox();
            label11 = new Label();
            wqCountText = new TextBox();
            label10 = new Label();
            okCountText = new TextBox();
            label9 = new Label();
            pCount = new TextBox();
            label8 = new Label();
            pStatus = new TextBox();
            label7 = new Label();
            fMax = new TextBox();
            fMin = new TextBox();
            Bvalue = new TextBox();
            Save = new Button();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            History_Set = new Button();
            PlcStatus = new Button();
            label3 = new Label();
            GetStart = new Button();
            Config_Set = new Button();
            label2 = new Label();
            panel1 = new Panel();
            panel5 = new Panel();
            dataGridView1 = new DataGridView();
            panel3 = new Panel();
            button2 = new Button();
            label1 = new Label();
            button1 = new Button();
            panel4.SuspendLayout();
            panel2.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            panel6.SuspendLayout();
            panel1.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel4
            // 
            panel4.Controls.Add(panel2);
            panel4.Controls.Add(panel1);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(1380, 911);
            panel4.TabIndex = 4;
            // 
            // panel2
            // 
            panel2.Controls.Add(panel7);
            panel2.Controls.Add(panel6);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(486, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(894, 911);
            panel2.TabIndex = 5;
            // 
            // panel7
            // 
            panel7.Controls.Add(dataGridView2);
            panel7.Dock = DockStyle.Fill;
            panel7.Location = new Point(0, 236);
            panel7.Name = "panel7";
            panel7.Size = new Size(894, 675);
            panel7.TabIndex = 3;
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Dock = DockStyle.Fill;
            dataGridView2.GridColor = SystemColors.MenuBar;
            dataGridView2.Location = new Point(0, 0);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.ReadOnly = true;
            dataGridView2.RowHeadersWidth = 62;
            dataGridView2.Size = new Size(894, 675);
            dataGridView2.TabIndex = 2;
            // 
            // panel6
            // 
            panel6.Controls.Add(nqCountText);
            panel6.Controls.Add(label11);
            panel6.Controls.Add(wqCountText);
            panel6.Controls.Add(label10);
            panel6.Controls.Add(okCountText);
            panel6.Controls.Add(label9);
            panel6.Controls.Add(pCount);
            panel6.Controls.Add(label8);
            panel6.Controls.Add(pStatus);
            panel6.Controls.Add(label7);
            panel6.Controls.Add(fMax);
            panel6.Controls.Add(fMin);
            panel6.Controls.Add(Bvalue);
            panel6.Controls.Add(Save);
            panel6.Controls.Add(label6);
            panel6.Controls.Add(label5);
            panel6.Controls.Add(label4);
            panel6.Controls.Add(History_Set);
            panel6.Controls.Add(PlcStatus);
            panel6.Controls.Add(label3);
            panel6.Controls.Add(GetStart);
            panel6.Controls.Add(Config_Set);
            panel6.Controls.Add(label2);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(894, 236);
            panel6.TabIndex = 2;
            panel6.Paint += panel6_Paint;
            // 
            // nqCountText
            // 
            nqCountText.Location = new Point(415, 28);
            nqCountText.Name = "nqCountText";
            nqCountText.Size = new Size(150, 30);
            nqCountText.TabIndex = 25;
            nqCountText.Text = "0";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(293, 34);
            label11.Name = "label11";
            label11.Size = new Size(100, 24);
            label11.TabIndex = 24;
            label11.Text = "内圈个数：";
            // 
            // wqCountText
            // 
            wqCountText.Location = new Point(415, 72);
            wqCountText.Name = "wqCountText";
            wqCountText.Size = new Size(150, 30);
            wqCountText.TabIndex = 23;
            wqCountText.Text = "0";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(293, 78);
            label10.Name = "label10";
            label10.Size = new Size(100, 24);
            label10.TabIndex = 22;
            label10.Text = "外圈个数：";
            // 
            // okCountText
            // 
            okCountText.Location = new Point(415, 111);
            okCountText.Name = "okCountText";
            okCountText.Size = new Size(150, 30);
            okCountText.TabIndex = 21;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(293, 117);
            label9.Name = "label9";
            label9.Size = new Size(85, 24);
            label9.TabIndex = 20;
            label9.Text = "ok数量：";
            // 
            // pCount
            // 
            pCount.Location = new Point(415, 181);
            pCount.Name = "pCount";
            pCount.Size = new Size(150, 30);
            pCount.TabIndex = 19;
            pCount.Text = "0";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(293, 184);
            label8.Name = "label8";
            label8.Size = new Size(100, 24);
            label8.TabIndex = 18;
            label8.Text = "匹配次数：";
            // 
            // pStatus
            // 
            pStatus.Location = new Point(415, 148);
            pStatus.Name = "pStatus";
            pStatus.Size = new Size(150, 30);
            pStatus.TabIndex = 17;
            pStatus.Text = "等待匹配";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(293, 148);
            label7.Name = "label7";
            label7.Size = new Size(100, 24);
            label7.TabIndex = 16;
            label7.Text = "匹配状态：";
            // 
            // fMax
            // 
            fMax.Location = new Point(97, 145);
            fMax.Name = "fMax";
            fMax.Size = new Size(150, 30);
            fMax.TabIndex = 15;
            // 
            // fMin
            // 
            fMin.Location = new Point(97, 98);
            fMin.Name = "fMin";
            fMin.Size = new Size(150, 30);
            fMin.TabIndex = 14;
            // 
            // Bvalue
            // 
            Bvalue.Location = new Point(97, 54);
            Bvalue.Name = "Bvalue";
            Bvalue.Size = new Size(150, 30);
            Bvalue.TabIndex = 12;
            // 
            // Save
            // 
            Save.Location = new Point(683, 14);
            Save.Name = "Save";
            Save.Size = new Size(162, 31);
            Save.TabIndex = 11;
            Save.Text = "保存";
            Save.UseVisualStyleBackColor = true;
            Save.Click += button7_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(3, 148);
            label6.Name = "label6";
            label6.Size = new Size(88, 24);
            label6.TabIndex = 10;
            label6.Text = "f最大值：";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(3, 104);
            label5.Name = "label5";
            label5.Size = new Size(88, 24);
            label5.TabIndex = 9;
            label5.Text = "f最小值：";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 60);
            label4.Name = "label4";
            label4.Size = new Size(57, 24);
            label4.TabIndex = 8;
            label4.Text = "B值：";
            // 
            // History_Set
            // 
            History_Set.Location = new Point(683, 168);
            History_Set.Name = "History_Set";
            History_Set.Size = new Size(162, 31);
            History_Set.TabIndex = 7;
            History_Set.Text = "日志数据";
            History_Set.UseVisualStyleBackColor = true;
            History_Set.Click += History_Set_Click;
            // 
            // PlcStatus
            // 
            PlcStatus.BackColor = Color.FromArgb(192, 64, 0);
            PlcStatus.Location = new Point(108, 9);
            PlcStatus.Name = "PlcStatus";
            PlcStatus.Size = new Size(162, 31);
            PlcStatus.TabIndex = 6;
            PlcStatus.Text = "未连接";
            PlcStatus.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 14);
            label3.Name = "label3";
            label3.Size = new Size(96, 24);
            label3.TabIndex = 5;
            label3.Text = "PLC状态：";
            // 
            // GetStart
            // 
            GetStart.Location = new Point(683, 67);
            GetStart.Name = "GetStart";
            GetStart.Size = new Size(162, 31);
            GetStart.TabIndex = 4;
            GetStart.Text = "手动匹配";
            GetStart.UseVisualStyleBackColor = true;
            // 
            // Config_Set
            // 
            Config_Set.Location = new Point(683, 114);
            Config_Set.Name = "Config_Set";
            Config_Set.Size = new Size(162, 31);
            Config_Set.TabIndex = 3;
            Config_Set.Text = "选项配置";
            Config_Set.UseVisualStyleBackColor = true;
            Config_Set.Click += Config_Set_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 212);
            label2.Name = "label2";
            label2.Size = new Size(82, 24);
            label2.TabIndex = 2;
            label2.Text = "匹配结果";
            // 
            // panel1
            // 
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(panel3);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(486, 911);
            panel1.TabIndex = 4;
            // 
            // panel5
            // 
            panel5.Controls.Add(dataGridView1);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(0, 78);
            panel5.Name = "panel5";
            panel5.Size = new Size(486, 833);
            panel5.TabIndex = 5;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(486, 833);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panel3
            // 
            panel3.Controls.Add(button2);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(button1);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(486, 78);
            panel3.TabIndex = 4;
            // 
            // button2
            // 
            button2.Location = new Point(200, 38);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 2;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 51);
            label1.Name = "label1";
            label1.Size = new Size(82, 24);
            label1.TabIndex = 1;
            label1.Text = "滚子数据";
            // 
            // button1
            // 
            button1.Location = new Point(1051, 29);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // 滚子预选
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1380, 911);
            Controls.Add(panel4);
            Name = "滚子预选";
            Text = "滚子预选";
            panel4.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel1.ResumeLayout(false);
            panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel4;
        private Panel panel2;
        private Panel panel1;
        private Panel panel3;
        private Button button2;
        private Label label1;
        private Button button1;
        private DataGridView dataGridView1;
        private Panel panel5;
        private Panel panel7;
        private DataGridView dataGridView2;
        private Panel panel6;
        private Button PlcStatus;
        private Label label3;
        private Button GetStart;
        private Button Config_Set;
        private Label label2;
        private TextBox fMax;
        private TextBox fMin;
        private TextBox Bvalue;
        private Button Save;
        private Label label6;
        private Label label5;
        private Label label4;
        private Button History_Set;
        private TextBox pCount;
        private Label label8;
        private TextBox pStatus;
        private Label label7;
        private TextBox okCountText;
        private Label label9;
        private TextBox wqCountText;
        private Label label10;
        private TextBox nqCountText;
        private Label label11;
    }
}
