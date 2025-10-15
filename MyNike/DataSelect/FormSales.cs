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
    public partial class FormSales : Form
    {
        public FormSales()
        {
            InitializeComponent();
        }
        //绑定下拉框
        private void BindCb()
        {
            DBhelper.PrepareSql("select * from SalesMan where Role = '导购员'");
            DataTable dt = new DataTable();
            dt = DBhelper.ExecQuery();
            DataRow dr = dt.NewRow();
            dr["SalesmanName"] = "--请选择--";
            dr["SalesmanID"] = 0;
            dt.Rows.InsertAt(dr, 0);
            this.cbSalesMan.DataSource = dt;
            this.cbSalesMan.DisplayMember = "SalesmanName";
            this.cbSalesMan.ValueMember = "SalesmanID";
        }
        //绑定时间
        private void BindTime()
        {
            if (this.cbSelectTime.Text.Equals("本日"))
            {
                this.dTPStart.Enabled = true;
                this.dTPEnd.Enabled = true;
                DateTime now = DateTime.Now;
                this.dTPStart.Value = now;
                this.dTPEnd.Value = now;
            }
            if (this.cbSelectTime.Text.Equals("本周"))
            {
                this.dTPStart.Enabled = true;
                this.dTPEnd.Enabled = true;
                DateTime now = DateTime.Now;
                int dayOfWeek = (int)now.DayOfWeek;
                if (dayOfWeek == 0)
                {
                    dayOfWeek = 7;
                }
                this.dTPStart.Value = now.AddDays(-dayOfWeek + 1);//本周第一天
                this.dTPEnd.Value = now.AddDays(7 - dayOfWeek);//本周最后一天
            }
            if (this.cbSelectTime.Text.Equals("本月"))
            {
                this.dTPStart.Enabled = true;
                this.dTPEnd.Enabled = true;
                DateTime now = DateTime.Now;
                int dayOfMonth = (int)now.Day;
                this.dTPStart.Value = now.AddDays(-dayOfMonth + 1);//本月第一天
                this.dTPEnd.Value = now.AddDays(-dayOfMonth + 1).AddMonths(1).AddDays(-1);//本月最后一天
            }
            if (this.cbSelectTime.Text.Equals("本年"))
            {
                this.dTPStart.Enabled = true;
                this.dTPEnd.Enabled = true;
                DateTime now = DateTime.Now;
                int dayOfYear = (int)now.DayOfYear;
                this.dTPStart.Value = now.AddDays(-dayOfYear + 1);//本年第一天
                this.dTPEnd.Value = now.AddDays(-dayOfYear + 1).AddYears(1).AddDays(-1);//本年最后一天
            }
        }
        //绑定数据
        private void BindData()
        {
            string sql = @"select ReceiptsCode 流水号,SalesDate 购物日期,AllMoney 购物金额,lirun 单笔利润,
                        DaoGouMan.SalesmanName 导购员,CashierMan.SalesmanName 收银员
                        from Sales
                        left join SalesMan DaoGouMan on Sales.SalesmanID = DaoGouMan.SalesmanID
                        left join SalesMan CashierMan on Sales.CashierID = CashierMan.SalesmanID
                        left join (select SalesID,sum((GoodsMoney-StorePrice)*Quantity) lirun
                        from SalesDetail left join Goods on SalesDetail.GoodsID = Goods.GoodsID
                        group by SalesID) LiRun on Sales.SalesID = LiRun.SalesID
                        where SalesDate between @start and @end";
            if (!this.cbSalesMan.SelectedValue.Equals(0))
            {
                sql += " and Sales.SalesmanID = " + this.cbSalesMan.SelectedValue.ToString();
            }
            DBhelper.PrepareSql(sql);
            DBhelper.SetParameter("start", this.dTPStart.Value.ToString("yyyy-MM-dd"));
            DBhelper.SetParameter("end", this.dTPEnd.Value.ToString("yyyy-MM-dd"));
            DataTable dt = new DataTable(); 
            dt = DBhelper.ExecQuery();
            this.dataGridView1.DataSource = dt;
            //
            this.lblCount.Text = "销售记录" + dt.Rows.Count + "条";
            double salesSumMoney = 0;
            double sumMoney = 0;
            foreach (DataRow dr in dt.Rows)
            {
                salesSumMoney += double.Parse(dr["购物金额"].ToString());
                sumMoney += double.Parse(dr["单笔利润"].ToString());
            }
            this.lblMoney.Text = "销售金额￥" + salesSumMoney + "元，利润￥" + sumMoney + "元";
        }
        private void FormSales_Load(object sender, EventArgs e)
        {
            BindCb();
            BindData();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindTime();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BindData();
        }
    }
}
