using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MyNike.Basic;
using MyNike.DataSelect;
using MyNike.Manage;

namespace MyNike
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            this.lblTime.Text = DateTime.Now.ToString("yyyy年MM月dd日 hh:mm:ss");
            this.lblWelcome.Text = LoginConfig.SalesmanName + "(" + LoginConfig.Role + ")" + "，欢迎您";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.lblTime.Text = DateTime.Now.ToString("yyyy年MM月dd日 hh:mm:ss");
        }
        //商品分类管理
        private void pictureBox10_Click(object sender, EventArgs e)
        {
            FormType formType = new FormType();
            formType.MdiParent = this;
            formType.Show();
            this.panelMain.Controls.Add(formType);
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            FormSalesMan formSalesMan = new FormSalesMan();
            formSalesMan.MdiParent = this;
            formSalesMan.Show();
            this.panelMain.Controls.Add(formSalesMan);
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            FormGoodsView formGoodsView = new FormGoodsView();
            formGoodsView.MdiParent = this;
            formGoodsView.Show();
            this.panelMain.Controls.Add(formGoodsView);
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            FormGoodsPutIn formGoodsPutIn = new FormGoodsPutIn();
            formGoodsPutIn.MdiParent = this;
            formGoodsPutIn.Show();
            this.panelMain.Controls.Add(formGoodsPutIn);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            FormCash formCash = new FormCash();
            formCash.Show();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            FormSalary formSalary = new FormSalary();
            formSalary.MdiParent = this;
            formSalary.Show();
            this.panelMain.Controls.Add(formSalary);
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            FormSales formSales = new FormSales();
            formSales.MdiParent = this;
            formSales.Show();
            this.panelMain.Controls.Add(formSales);
        }
    }
}
