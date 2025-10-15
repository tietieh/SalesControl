using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyNike.Basic
{
    public partial class FormType : Form
    {
        public FormType()
        {
            InitializeComponent();
        }
        //读取分类信息
        private void BindData()
        {
            DBhelper.PrepareSql("select * from [Type]");
            this.dataGridView1.DataSource = DBhelper.ExecQuery();
        }
        private void FormType_Load(object sender, EventArgs e)
        {
            BindData();
        }
        //添加按钮
        private void btAdd_Click(object sender, EventArgs e)
        {
            if (this.txtType.Text.Equals(""))
            {
                MessageBox.Show("名称不能为空");
                return;
            }
            DBhelper.PrepareSql("insert into [Type](TypeName) values(@TypeName)");
            DBhelper.SetParameter("TypeName", this.txtType.Text);
            int count = DBhelper.ExecNonQuery();
            if (count == 1)
            {
                MessageBox.Show("添加成功");
                BindData();
            }
            else
            {
                MessageBox.Show("添加失败");
            }
        }
        //选中数据
        private void dataGridView1_Click(object sender, EventArgs e)
        {
            int id = int.Parse(this.dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
            DBhelper.PrepareSql("select * from [Type] where TypeID = @TypeID");
            DBhelper.SetParameter("TypeID", id);
            DataTable dt = new DataTable();
            dt = DBhelper.ExecQuery();
            if (dt.Rows.Count != 1)
            {
                MessageBox.Show("获取数据出问题");
                BindData();
                return;
            }
            this.txtType.Text = dt.Rows[0]["TypeName"].ToString();
        }
        //修改按钮
        private void btUpdate_Click(object sender, EventArgs e)
        {
            int id = int.Parse(this.dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
            DBhelper.PrepareSql("update [Type] set TypeName = @TypeName where TypeID = @TypeID");
            DBhelper.SetParameter("TypeName", this.txtType.Text);
            DBhelper.SetParameter("TypeID", id);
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
        //右键删除
        private void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("是否确认删除，删除后无法恢复", "删除提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (result == DialogResult.Cancel)
            {
                return;
            }
            int id = int.Parse(this.dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
            DBhelper.PrepareSql("delete from [Type] where TypeID = @TypeID");
            DBhelper.SetParameter("TypeID", id);
            int count = DBhelper.ExecNonQuery();
            if (count == 1)
            {
                MessageBox.Show("删除成功");
                BindData();
            }
            else
            {
                MessageBox.Show("修改失败");
            }
        }
    }
}
