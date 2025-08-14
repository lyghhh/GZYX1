namespace GZYX.ViewC
{
    partial class PlcBasicSet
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
            plcIp = new AntdUI.Input();
            label1 = new AntdUI.Label();
            label9 = new AntdUI.Label();
            outVOrder = new AntdUI.Input();
            label10 = new AntdUI.Label();
            isCanMatchAddress = new AntdUI.Input();
            label11 = new AntdUI.Label();
            plcPort = new AntdUI.Input();
            label12 = new AntdUI.Label();
            isOkMathValue = new AntdUI.Input();
            isFinshAddress = new AntdUI.Input();
            label2 = new AntdUI.Label();
            isFinshOkValue = new AntdUI.Input();
            outAddress = new AntdUI.Input();
            开始 = new AntdUI.Label();
            label4 = new AntdUI.Label();
            isNgMathValue = new AntdUI.Input();
            label3 = new AntdUI.Label();
            isFinshNgValue = new AntdUI.Input();
            label5 = new AntdUI.Label();
            vRelationShip1 = new AntdUI.Label();
            vRelationShip = new AntdUI.Input();
            load = new AntdUI.Button();
            sava = new AntdUI.Button();
            panel1 = new AntdUI.Panel();
            SavafilePath = new AntdUI.Input();
            label8 = new AntdUI.Label();
            TatgetValue = new AntdUI.Input();
            label7 = new AntdUI.Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // plcIp
            // 
            plcIp.Location = new Point(205, 21);
            plcIp.Name = "plcIp";
            plcIp.SelectionStart = 9;
            plcIp.Size = new Size(223, 50);
            plcIp.TabIndex = 39;
            plcIp.Text = "127.0.0.1";
            // 
            // label1
            // 
            label1.Location = new Point(18, 21);
            label1.Name = "label1";
            label1.Size = new Size(157, 50);
            label1.TabIndex = 40;
            label1.Text = "PLCIP地址：";
            // 
            // label9
            // 
            label9.Location = new Point(18, 336);
            label9.Name = "label9";
            label9.Size = new Size(157, 50);
            label9.TabIndex = 41;
            label9.Text = "输出地址区间：";
            // 
            // outVOrder
            // 
            outVOrder.Location = new Point(226, 258);
            outVOrder.Name = "outVOrder";
            outVOrder.SelectionStart = 4;
            outVOrder.Size = new Size(235, 50);
            outVOrder.TabIndex = 42;
            outVOrder.Text = "ABCD";
            // 
            // label10
            // 
            label10.Location = new Point(18, 258);
            label10.Name = "label10";
            label10.Size = new Size(157, 50);
            label10.TabIndex = 43;
            label10.Text = "输出变量顺序：";
            // 
            // isCanMatchAddress
            // 
            isCanMatchAddress.Location = new Point(205, 170);
            isCanMatchAddress.Name = "isCanMatchAddress";
            isCanMatchAddress.SelectionStart = 3;
            isCanMatchAddress.Size = new Size(223, 50);
            isCanMatchAddress.TabIndex = 44;
            isCanMatchAddress.Text = "100";
            // 
            // label11
            // 
            label11.Location = new Point(18, 182);
            label11.Name = "label11";
            label11.Size = new Size(157, 50);
            label11.TabIndex = 45;
            label11.Text = "请求匹配：";
            // 
            // plcPort
            // 
            plcPort.Location = new Point(205, 99);
            plcPort.Name = "plcPort";
            plcPort.SelectionStart = 4;
            plcPort.Size = new Size(223, 50);
            plcPort.TabIndex = 46;
            plcPort.Text = "9600";
            // 
            // label12
            // 
            label12.Location = new Point(18, 99);
            label12.Name = "label12";
            label12.Size = new Size(157, 50);
            label12.TabIndex = 47;
            label12.Text = "端口号：";
            // 
            // isOkMathValue
            // 
            isOkMathValue.Location = new Point(535, 170);
            isOkMathValue.Name = "isOkMathValue";
            isOkMathValue.SelectionStart = 1;
            isOkMathValue.Size = new Size(75, 50);
            isOkMathValue.TabIndex = 48;
            isOkMathValue.Text = "0";
            // 
            // isFinshAddress
            // 
            isFinshAddress.Location = new Point(215, 402);
            isFinshAddress.Name = "isFinshAddress";
            isFinshAddress.SelectionStart = 3;
            isFinshAddress.Size = new Size(223, 50);
            isFinshAddress.TabIndex = 49;
            isFinshAddress.Text = "100";
            // 
            // label2
            // 
            label2.Location = new Point(18, 402);
            label2.Name = "label2";
            label2.Size = new Size(157, 50);
            label2.TabIndex = 50;
            label2.Text = "匹配完成：";
            // 
            // isFinshOkValue
            // 
            isFinshOkValue.Location = new Point(551, 402);
            isFinshOkValue.Name = "isFinshOkValue";
            isFinshOkValue.SelectionStart = 1;
            isFinshOkValue.Size = new Size(75, 50);
            isFinshOkValue.TabIndex = 51;
            isFinshOkValue.Text = "0";
            // 
            // outAddress
            // 
            outAddress.Location = new Point(215, 326);
            outAddress.Name = "outAddress";
            outAddress.SelectionStart = 3;
            outAddress.Size = new Size(223, 50);
            outAddress.TabIndex = 52;
            outAddress.Text = "100";
            // 
            // 开始
            // 
            开始.Location = new Point(463, 170);
            开始.Name = "开始";
            开始.Size = new Size(54, 50);
            开始.TabIndex = 53;
            开始.Text = "OK：";
            // 
            // label4
            // 
            label4.Location = new Point(616, 170);
            label4.Name = "label4";
            label4.Size = new Size(75, 50);
            label4.TabIndex = 54;
            label4.Text = "NG：";
            // 
            // isNgMathValue
            // 
            isNgMathValue.Location = new Point(707, 170);
            isNgMathValue.Name = "isNgMathValue";
            isNgMathValue.SelectionStart = 1;
            isNgMathValue.Size = new Size(75, 50);
            isNgMathValue.TabIndex = 55;
            isNgMathValue.Text = "0";
            // 
            // label3
            // 
            label3.Location = new Point(490, 402);
            label3.Name = "label3";
            label3.Size = new Size(50, 50);
            label3.TabIndex = 56;
            label3.Text = "OK：";
            // 
            // isFinshNgValue
            // 
            isFinshNgValue.Location = new Point(713, 402);
            isFinshNgValue.Name = "isFinshNgValue";
            isFinshNgValue.SelectionStart = 1;
            isFinshNgValue.Size = new Size(75, 50);
            isFinshNgValue.TabIndex = 57;
            isFinshNgValue.Text = "0";
            // 
            // label5
            // 
            label5.Location = new Point(632, 402);
            label5.Name = "label5";
            label5.Size = new Size(75, 50);
            label5.TabIndex = 58;
            label5.Text = "NG：";
            // 
            // vRelationShip1
            // 
            vRelationShip1.Location = new Point(18, 501);
            vRelationShip1.Name = "vRelationShip1";
            vRelationShip1.Size = new Size(157, 50);
            vRelationShip1.TabIndex = 59;
            vRelationShip1.Text = "变量关系：";
            // 
            // vRelationShip
            // 
            vRelationShip.Location = new Point(226, 485);
            vRelationShip.Multiline = true;
            vRelationShip.Name = "vRelationShip";
            vRelationShip.Size = new Size(339, 128);
            vRelationShip.TabIndex = 60;
            // 
            // load
            // 
            load.Location = new Point(205, 818);
            load.Name = "load";
            load.Size = new Size(129, 50);
            load.TabIndex = 61;
            load.Text = "刷新";
            load.Type = AntdUI.TTypeMini.Primary;
            load.Click += load_Click;
            // 
            // sava
            // 
            sava.Location = new Point(0, 818);
            sava.Name = "sava";
            sava.Size = new Size(129, 50);
            sava.TabIndex = 62;
            sava.Text = "保存";
            sava.Type = AntdUI.TTypeMini.Warn;
            sava.Click += sava_Click_1;
            // 
            // panel1
            // 
            panel1.Controls.Add(SavafilePath);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(TatgetValue);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(sava);
            panel1.Controls.Add(load);
            panel1.Controls.Add(vRelationShip);
            panel1.Controls.Add(vRelationShip1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(isFinshNgValue);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(isNgMathValue);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(开始);
            panel1.Controls.Add(outAddress);
            panel1.Controls.Add(isFinshOkValue);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(isFinshAddress);
            panel1.Controls.Add(isOkMathValue);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(plcPort);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(isCanMatchAddress);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(outVOrder);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(plcIp);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1352, 914);
            panel1.TabIndex = 39;
            panel1.Text = "panel1";
            // 
            // SavafilePath
            // 
            SavafilePath.Location = new Point(226, 725);
            SavafilePath.Name = "SavafilePath";
            SavafilePath.Size = new Size(339, 50);
            SavafilePath.TabIndex = 66;
            // 
            // label8
            // 
            label8.Location = new Point(18, 725);
            label8.Name = "label8";
            label8.Size = new Size(157, 50);
            label8.TabIndex = 65;
            label8.Text = "保存路径：";
            // 
            // TatgetValue
            // 
            TatgetValue.Location = new Point(226, 647);
            TatgetValue.Name = "TatgetValue";
            TatgetValue.SelectionStart = 1;
            TatgetValue.Size = new Size(75, 50);
            TatgetValue.TabIndex = 64;
            TatgetValue.Text = "0";
            // 
            // label7
            // 
            label7.Location = new Point(18, 647);
            label7.Name = "label7";
            label7.Size = new Size(157, 50);
            label7.TabIndex = 63;
            label7.Text = "目标值：";
            // 
            // PlcBasicSet
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "PlcBasicSet";
            Size = new Size(1352, 914);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Input plcIp;
        private AntdUI.Label label1;
        private AntdUI.Label label9;
        private AntdUI.Input outVOrder;
        private AntdUI.Label label10;
        private AntdUI.Input isCanMatchAddress;
        private AntdUI.Label label11;
        private AntdUI.Input plcPort;
        private AntdUI.Label label12;
        private AntdUI.Input isOkMathValue;
        private AntdUI.Input isFinshAddress;
        private AntdUI.Label label2;
        private AntdUI.Input isFinshOkValue;
        private AntdUI.Input input1;
        private AntdUI.Label 开始;
        private AntdUI.Label label4;
        private AntdUI.Input isNgMathValue;
        private AntdUI.Label label3;
        private AntdUI.Input isFinshNgValue;
        private AntdUI.Label label5;
        private AntdUI.Label label6;
        private AntdUI.Input input2;
        private AntdUI.Button load;
        private AntdUI.Button sava;
        private AntdUI.Panel panel1;
        private AntdUI.Input input3;
        private AntdUI.Label label7;
        private AntdUI.Input TargetValue;
        private AntdUI.Input vRelationShip;
        private AntdUI.Label vRelationShip1;
        private AntdUI.Input TatgetValue;
        private AntdUI.Input outAddress;
        private AntdUI.Input SavafilePath;
        private AntdUI.Label label8;
    }
}
