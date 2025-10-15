using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyNike.Basic
{
    public partial class FormSalesMan : Form
    {
        public FormSalesMan()
        {
            InitializeComponent();
        }
        //绑定数据
        private void BindData()
        {
            DBhelper.PrepareSql("select * from SalesMan");
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.DataSource = DBhelper.ExecQuery();
        }
        //下拉框设置
        private void BindCb()
        {
            this.cbGender.Items.Add("--请选择--");
            this.cbGender.Items.Add("男");
            this.cbGender.Items.Add("女");
            this.cbGender.Text = "--请选择--";

            this.cbRole.Items.Add("--请选择--");
            this.cbRole.Items.Add("店长");
            this.cbRole.Items.Add("导购员");
            this.cbRole.Items.Add("收银员");
            this.cbRole.Text = "--请选择--";
        }
        private void FormSalesMan_Load(object sender, EventArgs e)
        {
            BindData();
            BindCb();
        }
        //新增员工
        private void button1_Click(object sender, EventArgs e)
        {
            DBhelper.PrepareSql("insert into SalesMan(SalesmanName,Mobile,Pwd,Gender,Wage,CommissionRate,Role) values(@SalesmanName,@Mobile,@Pwd,@Gender,@Wage,@CommissionRate,@Role)");
            DBhelper.SetParameter("SalesmanName", this.txtName.Text);
            DBhelper.SetParameter("Mobile", this.txtMobile.Text);
            DBhelper.SetParameter("Pwd", this.txtPwd.Text);
            DBhelper.SetParameter("Gender", this.cbGender.Text);
            DBhelper.SetParameter("Wage", this.txtWage.Text);
            DBhelper.SetParameter("CommissionRate", this.txtRate.Text);
            DBhelper.SetParameter("Role", this.cbRole.Text);
            int count = DBhelper.ExecNonQuery();
            if (count == 1)
            {
                MessageBox.Show("新增成功");
                BindData();
            }
            else
            {
                MessageBox.Show("新增失败");
            }
        }
        //选择数据
        private void dataGridView1_Click(object sender, EventArgs e)
        {
            int id = int.Parse(this.dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
            DBhelper.PrepareSql("select * from SalesMan where SalesmanID = @SalesmanID");
            DBhelper.SetParameter("SalesmanID", id);
            DataTable dt = new DataTable();
            dt = DBhelper.ExecQuery();
            if (dt.Rows.Count != 1)
            {
                MessageBox.Show("获取不到数据");
            }
            this.txtName.Text = dt.Rows[0]["SalesmanName"].ToString();
            this.txtMobile.Text = dt.Rows[0]["Mobile"].ToString();
            this.txtPwd.Text = dt.Rows[0]["Pwd"].ToString();
            this.cbGender.Text = dt.Rows[0]["Gender"].ToString();
            this.txtWage.Text = dt.Rows[0]["Wage"].ToString();
            this.txtRate.Text = dt.Rows[0]["CommissionRate"].ToString();
            this.cbRole.Text = dt.Rows[0]["Role"].ToString();
        }
        //修改员工
        private void button2_Click(object sender, EventArgs e)
        {
            int id = int.Parse(this.dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
            DBhelper.PrepareSql("update SalesMan set SalesmanName = @SalesmanName,Mobile = @Mobile,Pwd = @Pwd,Gender = @Gender,Wage = @Wage,CommissionRate = @CommissionRate,Role = @Role where SalesmanID = @SalesmanID");
            DBhelper.SetParameter("SalesmanName", this.txtName.Text);
            DBhelper.SetParameter("Mobile", this.txtMobile.Text);
            DBhelper.SetParameter("Pwd", this.txtPwd.Text);
            DBhelper.SetParameter("Gender", this.cbGender.Text);
            DBhelper.SetParameter("Wage", this.txtWage.Text);
            DBhelper.SetParameter("CommissionRate", this.txtRate.Text);
            DBhelper.SetParameter("Role", this.cbRole.Text);
            DBhelper.SetParameter("SalesmanID", id);
            int count = DBhelper.ExecNonQuery();
            if (count == 1)
            {
                MessageBox.Show("修改成功");
                BindData();
            }
            else
            {
                MessageBox.Show("修改失败");
            }
        }

        private void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("是否确认删除，删除后无法恢复", "删除提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (result == DialogResult.Cancel)
            {
                return;
            }
            int id = int.Parse(this.dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
            DBhelper.PrepareSql("delete SalesMan where SalesmanID = @SalesmanID");
            DBhelper.SetParameter("SalesmanID",id);
            int count = DBhelper.ExecNonQuery();
            if (count == 1)
            {
                MessageBox.Show("删除成功");
                BindData();
            }
            else
            {
                MessageBox.Show("删除失败");
            }
        }
    }
}
