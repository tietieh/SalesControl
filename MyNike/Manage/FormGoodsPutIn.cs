using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyNike.Manage
{
    public partial class FormGoodsPutIn : Form
    {
        public FormGoodsPutIn()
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
        private void btCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormGoodsPutIn_Load(object sender, EventArgs e)
        {
            BindType();
        }
        //读取信息
        private void btRead_Click(object sender, EventArgs e)
        {
            DBhelper.PrepareSql("select * from Goods where BarCode = @BarCode");
            DBhelper.SetParameter("BarCode", this.txtCode.Text);
            DataTable dt = new DataTable();
            dt = DBhelper.ExecQuery();
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("该商品为全新商品，库存中不存在");
                this.txtName.Text = "";
                this.cbType.SelectedValue = 0;
                this.txtStorePrice.Text = "";
                this.txtSalePrice.Text = "";
                this.txtDiscount.Text = "";
            }
            else
            {
                this.txtName.Text = dt.Rows[0]["GoodsName"].ToString();
                this.cbType.SelectedValue = dt.Rows[0]["TypeID"].ToString();
                this.txtStorePrice.Text = dt.Rows[0]["StorePrice"].ToString();
                this.txtSalePrice.Text = dt.Rows[0]["SalePrice"].ToString();
                this.txtDiscount.Text = dt.Rows[0]["Discount"].ToString();
            }
        }

        private void btPutIn_Click(object sender, EventArgs e)
        {
            DBhelper.PrepareSql("select * from Goods where BarCode = @BarCode");
            DBhelper.SetParameter("BarCode", this.txtCode.Text);
            DataTable dt = new DataTable();
            dt = DBhelper.ExecQuery();
            if (dt.Rows.Count == 0)//新增
            {
                DBhelper.PrepareSql("insert into Goods(BarCode,TypeID,GoodsName,StorePrice,SalePrice,Discount,StockNum,StockDate) values(@BarCode,@TypeID,@GoodsName,@StorePrice,@SalePrice,@Discount,@StockNum,getdate())");
                DBhelper.SetParameter("BarCode",this.txtCode.Text);
                DBhelper.SetParameter("TypeID", this.cbType.SelectedValue.ToString());
                DBhelper.SetParameter("GoodsName", this.txtName.Text);
                DBhelper.SetParameter("StorePrice", this.txtStorePrice.Text);
                DBhelper.SetParameter("SalePrice", this.txtSalePrice.Text);
                DBhelper.SetParameter("Discount", this.txtDiscount.Text);
                DBhelper.SetParameter("StockNum", this.txtNumber.Text);
                int count = DBhelper.ExecNonQuery();
                if (count == 1)
                {
                    MessageBox.Show("入库成功");
                }
                else
                {
                    MessageBox.Show("入库失败");
                }
            }
            else//修改
            {
                string sql = "update Goods set TypeID = @TypeID,GoodsName = @GoodsName,StorePrice = @StorePrice,SalePrice = @SalePrice,Discount = @Discount,StockNum += @StockNum,StockDate = getdate() where BarCode = @BarCode";
                DBhelper.PrepareSql(sql);
                DBhelper.SetParameter("TypeID", this.cbType.SelectedValue.ToString());
                DBhelper.SetParameter("GoodsName", this.txtName.Text);
                DBhelper.SetParameter("StorePrice", this.txtStorePrice.Text);
                DBhelper.SetParameter("SalePrice", this.txtSalePrice.Text);
                DBhelper.SetParameter("Discount", this.txtDiscount.Text);
                DBhelper.SetParameter("StockNum", this.txtNumber.Text);
                DBhelper.SetParameter("BarCode", this.txtCode.Text);
                int count = DBhelper.ExecNonQuery();
                if (count == 1)
                {
                    MessageBox.Show("入库成功");
                }
                else
                {
                    MessageBox.Show("入库失败");
                }
            }
        }
    }
}
