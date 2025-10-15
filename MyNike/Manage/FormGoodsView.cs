using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyNike.Manage
{
    public partial class FormGoodsView : Form
    {
        public FormGoodsView()
        {
            InitializeComponent();
        }
        //绑定下拉框
        private void BindType()
        {
            DBhelper.PrepareSql("select * from Type");
            DataTable dt = new DataTable();
            dt = DBhelper.ExecQuery();
            DataRow dr = dt.NewRow();
            dr["TypeName"] = "--请选择--";
            dr["TypeID"] = 0;
            dt.Rows.InsertAt(dr, 0);
            this.cbType.DataSource = dt;
            this.cbType.DisplayMember = "TypeName";
            this.cbType.ValueMember = "TypeID";
        }
        //绑定数据
        private void BindData()
        {
            string sql = "select * from Goods inner join Type on Goods.TypeID = Type.TypeID where 1 = 1";
            if (!this.txtCode.Text.Equals(""))
            {
                sql += " and BarCode = '" + this.txtCode.Text.Trim() + "'";
            }
            if (!this.txtName.Text.Equals(""))
            {
                sql += " and GoodsName like '%" + this.txtName.Text.Trim() + "%'";
            }
            if (!this.cbSelectTime.Text.Equals("全部"))
            {
                sql += string.Format(" and StockDate between '{0}' and '{1}'",this.dTPStart.Value.ToString("yyyy-MM-dd") + " 00:00:00", this.dTPEnd.Value.ToString("yyyy-MM-dd") + " 23:59:59");
            }
            if (!this.cbType.Text.Equals("--请选择--"))
            {
                sql += " and TypeName = '" + this.cbType.Text.Trim() + "'";
            }
            DBhelper.PrepareSql(sql);
            DataTable dt = new DataTable();
            dt = DBhelper.ExecQuery();
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.DataSource = dt;
            this.lblCount.Text = "当前共" + dt.Rows.Count + "条记录";
        }
        private void FormGoodsView_Load(object sender, EventArgs e)
        {
            BindType();
            this.dTPStart.Enabled = false;
            this.dTPEnd.Enabled = false;
            BindData();
        }
        //入库时间显示
        private void cbSelectTime_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cbSelectTime.Text.Equals("全部"))
            {
                this.dTPStart.Enabled = false;
                this.dTPEnd.Enabled = false;
            }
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
        //查询按钮
        private void btSearch_Click(object sender, EventArgs e)
        {
            BindData();
        }
    }
}
