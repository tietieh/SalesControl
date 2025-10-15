using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyNike.DataSelect
{
    public partial class FormSalary : Form
    {
        public FormSalary()
        {
            InitializeComponent();
        }
        //绑定时间
        private void BindTime()
        {
            DateTime now = DateTime.Now;
            int day = now.Day;
            if (this.cbTimeSelect.Text.Equals("本月"))
            {
                this.dTPStart.Value = now.AddDays(-day + 1);
                this.dTPEnd.Value = now.AddDays(-day + 1).AddMonths(1).AddDays(-1);
            }
            if (this.cbTimeSelect.Text.Equals("上个月"))
            {
                this.dTPStart.Value = now.AddDays(-day + 1).AddMonths(-1);
                this.dTPEnd.Value = now.AddDays(-day);
            }
        }
        //绑定数据
        private void BindData()
        {
            DBhelper.PrepareProc("procGetSalesSalary");
            DBhelper.SetParameter("starttime", this.dTPStart.Value.ToString("yyyy-MM-dd"));
            DBhelper.SetParameter("endtime", this.dTPEnd.Value.ToString("yyyy-MM-dd"));
            DataTable dt = new DataTable();
            dt = DBhelper.ExecQuery();
            this.dataGridView1.DataSource = dt;
        }
        private void FormSalary_Load(object sender, EventArgs e)
        {
            BindTime();
        }
        //更换时间时重新绑定时间
        private void cbTimeSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindTime();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BindData();
        }
    }
}
