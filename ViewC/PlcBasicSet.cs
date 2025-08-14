using AntdUI;
using GZYX.Tool;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GZYX.ViewC
{
    public partial class PlcBasicSet : UserControl
    {
        private string filePath { get; set; }
        private PlcBasic PlcBasic { get; set; }
        public PlcBasicSet()
        {
            try
            {
                InitializeComponent();
                loadConfig();
            }catch (Exception ex) {
                AntdUI.Message.error(this.FindForm(), "初始化配置失败" + ex.Message);

            }
           
        }

        public void loadConfig()
        {
            ConfigurationBuilder builder = new ConfigurationBuilder();
            builder.AddJsonFile("appSetting.json");
            IConfiguration configuration = builder.Build();

            // 2、读取配置信息
            filePath = configuration["AppSettings:BfilePath"];

            // 加载保存的数据
            LoadSet();
        }

        private void RenderData()
        {
            try
            {
                plcIp.Text = PlcBasic.PLCIP;
                plcPort.Text = PlcBasic.Port.ToString();
                isCanMatchAddress.Text = PlcBasic.isCanMatchAddress.ToString();
                isOkMathValue.Text = PlcBasic.isOkCanMath.ToString();
                isNgMathValue.Text = PlcBasic.isNgCanMath.ToString();
                isFinshAddress.Text = PlcBasic.isFinshAddress.ToString();
                isFinshOkValue.Text = PlcBasic.isFinshOkValue.ToString();
                isFinshNgValue.Text = PlcBasic.isFinshNgValue.ToString();
                outAddress.Text = PlcBasic.outAddress.ToString();
                outVOrder.Text = PlcBasic.outVOrder.ToString();
                vRelationShip.Text = PlcBasic.vRelationShip.ToString();
                TatgetValue.Text = PlcBasic.TatgetValue.ToString();
                SavafilePath.Text = PlcBasic.SavafilePath.ToString();
            }
            catch (Exception ex)
            {

                AntdUI.Message.error(this.FindForm(), "渲染失败"+ex.Message);
            }
           

        }

        private void SavaData()
        {
            try
            {


                PlcBasic.PLCIP = plcIp.Text;
                PlcBasic.Port = int.Parse(plcPort.Text);
                PlcBasic.isCanMatchAddress = int.Parse(isCanMatchAddress.Text);
                PlcBasic.isOkCanMath = short.Parse(isOkMathValue.Text);
                PlcBasic.isNgCanMath = short.Parse(isNgMathValue.Text);
                PlcBasic.isFinshAddress = int.Parse(isFinshAddress.Text);
                PlcBasic.isFinshOkValue = short.Parse(isFinshOkValue.Text);
                PlcBasic.isFinshNgValue = short.Parse(isFinshNgValue.Text);
                PlcBasic.outAddress = outAddress.Text;
                PlcBasic.outVOrder = outVOrder.Text;
                PlcBasic.vRelationShip = vRelationShip.Text;
                PlcBasic.TatgetValue = int.Parse(TatgetValue.Text);
                PlcBasic.SavafilePath = SavafilePath.Text;
            }
            catch (Exception ex)
            {
                AntdUI.Message.success(this.FindForm(), "渲染数据失败"+ex.Message);


            }

        }


        /// <summary>
        /// 加载配置
        /// </summary>
        private void LoadSet()
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                PlcBasic = JsonHelper.LoadData<PlcBasic>(filePath);
                RenderData();


            }
        }







        /// <summary>
        /// 保存按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sava_Click_1(object sender, EventArgs e)
        {
            try
            {
                SavaData();
                JsonHelper.SaveData(filePath, PlcBasic);
                AntdUI.Message.success(this.FindForm(), "保存成功");
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this.FindForm(), "保存失败"+ex.Message);

            }
        }
        /// <summary>
        /// 刷新按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void load_Click(object sender, EventArgs e)
        {
            try
            {
                LoadSet();
                AntdUI.Message.success(this.FindForm(), "刷新成功");
            }
            catch (Exception ex)
            {

                AntdUI.Message.error(this.FindForm(), "刷新失败" + ex.Message);
            }
          
        }
    }
}
