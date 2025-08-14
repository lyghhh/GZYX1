namespace GZYX
{
    partial class PreselectionAllocation
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ConfigSet = new Button();
            panel1 = new AntdUI.Panel();
            mathStatus = new AntdUI.Input();
            label2 = new AntdUI.Label();
            MatchClick = new Button();
            History_Set = new Button();
            button2 = new Button();
            PlcStatus = new AntdUI.Input();
            label1 = new AntdUI.Label();
            connectPlc = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // ConfigSet
            // 
            ConfigSet.Location = new Point(11, 21);
            ConfigSet.Name = "ConfigSet";
            ConfigSet.Size = new Size(167, 37);
            ConfigSet.TabIndex = 1;
            ConfigSet.Text = "配件配置";
            ConfigSet.UseVisualStyleBackColor = true;
            ConfigSet.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(mathStatus);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(MatchClick);
            panel1.Controls.Add(History_Set);
            panel1.Controls.Add(PlcStatus);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(connectPlc);
            panel1.Controls.Add(ConfigSet);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1762, 153);
            panel1.TabIndex = 3;
            panel1.Text = "panel1";
            // 
            // mathStatus
            // 
            mathStatus.Location = new Point(549, 86);
            mathStatus.Name = "mathStatus";
            mathStatus.SelectionStart = 4;
            mathStatus.Size = new Size(151, 40);
            mathStatus.TabIndex = 11;
            mathStatus.Text = "等待匹配";
            // 
            // label2
            // 
            label2.Location = new Point(404, 89);
            label2.Name = "label2";
            label2.Size = new Size(123, 31);
            label2.TabIndex = 10;
            label2.Text = "匹配状态";
            // 
            // MatchClick
            // 
            MatchClick.Location = new Point(848, 45);
            MatchClick.Name = "MatchClick";
            MatchClick.Size = new Size(162, 31);
            MatchClick.TabIndex = 9;
            MatchClick.Text = "手动匹配";
            MatchClick.UseVisualStyleBackColor = true;
            MatchClick.Click += MatchClick_Click;
            // 
            // History_Set
            // 
            History_Set.Location = new Point(848, 99);
            History_Set.Name = "History_Set";
            History_Set.Size = new Size(162, 31);
            History_Set.TabIndex = 8;
            History_Set.Text = "日志数据";
            History_Set.UseVisualStyleBackColor = true;
            History_Set.Click += History_Set_Click;
            // 
            // button2
            // 
            button2.Location = new Point(12, 83);
            button2.Name = "button2";
            button2.Size = new Size(167, 37);
            button2.TabIndex = 5;
            button2.Text = "PLC配置";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // PlcStatus
            // 
            PlcStatus.Location = new Point(393, 17);
            PlcStatus.Name = "PlcStatus";
            PlcStatus.SelectionStart = 3;
            PlcStatus.Size = new Size(151, 40);
            PlcStatus.TabIndex = 4;
            PlcStatus.Text = "未连接";
            // 
            // label1
            // 
            label1.Location = new Point(239, 21);
            label1.Name = "label1";
            label1.Size = new Size(123, 31);
            label1.TabIndex = 3;
            label1.Text = "PLC状态";
            // 
            // connectPlc
            // 
            connectPlc.Location = new Point(227, 86);
            connectPlc.Name = "connectPlc";
            connectPlc.Size = new Size(135, 37);
            connectPlc.TabIndex = 2;
            connectPlc.Text = "PLC连接";
            connectPlc.UseVisualStyleBackColor = true;
            connectPlc.Click += button1_Click_1;
            // 
            // PreselectionAllocation
            // 
            // 
            // logTextBox
            // 
            logTextBox = new RichTextBox();
            logTextBox.Location = new Point(12, 159);
            logTextBox.Name = "logTextBox";
            logTextBox.Size = new Size(1738, 718);
            logTextBox.TabIndex = 4;
            logTextBox.ReadOnly = true;
            logTextBox.BackColor = Color.Black;
            logTextBox.ForeColor = Color.LimeGreen;
            logTextBox.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point);
            // 
            // label3
            // 
            label3 = new AntdUI.Label();
            label3.Location = new Point(1050, 21);
            label3.Name = "label3";
            label3.Size = new Size(123, 31);
            label3.TabIndex = 12;
            label3.Text = "执行日志";
            panel1.Controls.Add(label3);
            // 
            // PreselectionAllocation
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1762, 889);
            Controls.Add(logTextBox);
            Controls.Add(panel1);
            Name = "PreselectionAllocation";
            Text = "PreselectionAllocation";
            Load += PreselectionAllocation_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Button ConfigSet;
        private ViewC.SetView setView1;
        private AntdUI.Panel panel1;
        private Button connectPlc;
        private AntdUI.Label label1;
        private AntdUI.Input PlcStatus;
        private Button button2;
        private AntdUI.Input mathStatus;
        private AntdUI.Label label2;
        private Button MatchClick;
        private Button History_Set;
        private RichTextBox logTextBox;
        private AntdUI.Label label3;
    }
}