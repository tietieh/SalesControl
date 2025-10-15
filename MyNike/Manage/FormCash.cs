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
    public partial class FormCash : Form
    {
        public FormCash()
        {
            InitializeComponent();
        }
        //绑定数据
        private void BindInfo()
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

            this.lblCashMan.Text = LoginConfig.SalesmanName;//名字
            this.lblReceiptsCode.Text = DateTime.Now.ToString("yyyyMMddhhmmssfff");//流水号
            this.lblSumMoney.Text = "￥0.00元";
            this.lblNumber.Text = "0";
            //应收，实收，找零
            this.txtReceiving.Text = "0.00";
            this.txtReceived.Text = "0.00";
            this.txtChanged.Text = "0.00";
        }
        private void FormCash_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (LoginConfig.Role.Equals("收银员"))
            {
                Application.Exit();
            }
        }

        private void FormCash_Load(object sender, EventArgs e)
        {

            BindInfo();
        }
        //当商品列表改变时更新值
        private void UpdateInfo()
        {
            double sumMoney = 0;
            int sumCount = 0;
            foreach (ListViewItem good in this.lvGoods.Items)
            {
                sumMoney += int.Parse(good.SubItems[6].Text) * double.Parse(good.SubItems[5].Text);//数量乘折后价
                sumCount += int.Parse(good.SubItems[6].Text);
            }
            this.lblSumMoney.Text = "￥" + sumMoney.ToString("F2") + "元";//两位小数
            this.lblNumber.Text = sumCount.ToString();
            this.txtReceiving.Text = sumMoney.ToString("F2"); //应收

        }
        //通过货号/条形码添加商品
        private void txtCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            int keycode = (int)e.KeyChar;
            if (keycode != 13)//判断不是回车键，退出
            {
                return;
            }
            foreach (ListViewItem good in this.lvGoods.Items)//列表中有同样商品
            {
                if (this.txtCode.Text.Equals(good.Text))
                {
                    int goodcount = int.Parse(good.SubItems[6].Text);
                    goodcount++;
                    good.SubItems[6].Text = goodcount.ToString();
                    //更新金额，数量
                    UpdateInfo();
                    return;
                }
            }
            //列表中没有同样的商品
            string sql = "select * from Goods inner join Type on Goods.TypeID = Type.TypeID where BarCode = @BarCode";
            DBhelper.PrepareSql(sql);
            DBhelper.SetParameter("BarCode", this.txtCode.Text);
            DataTable dt = new DataTable();
            dt = DBhelper.ExecQuery();
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("没有找到该商品");
                return;
            }
            //列表中添加商品
            ListViewItem item = new ListViewItem(dt.Rows[0]["BarCode"].ToString());
            item.SubItems.Add(dt.Rows[0]["GoodsName"].ToString());
            item.SubItems.Add(dt.Rows[0]["TypeName"].ToString());
            item.SubItems.Add(dt.Rows[0]["SalePrice"].ToString());
            item.SubItems.Add(dt.Rows[0]["Discount"].ToString());
            double salePrice = double.Parse(dt.Rows[0]["SalePrice"].ToString());
            double discount = double.Parse(dt.Rows[0]["Discount"].ToString());
            item.SubItems.Add((salePrice * discount).ToString("F2"));
            item.SubItems.Add("1");
            item.SubItems.Add(dt.Rows[0]["GoodsID"].ToString());
            this.lvGoods.Items.Add(item);
            //更新金额，数量
            UpdateInfo();
        }
        //+,-,删除
        private void lvGoods_KeyPress(object sender, KeyPressEventArgs e)
        {
            //+ 43, - 45, backspace 8 
            if (this.lvGoods.SelectedItems.Count == 0)
            {
                return;
            }
            int keyCode = (int)e.KeyChar;//键盘输入的值
            int goodCount = int.Parse(this.lvGoods.SelectedItems[0].SubItems[6].Text);//选中行的数量
            if (keyCode == 43)//该行数量加1
            {
                goodCount++;
                this.lvGoods.SelectedItems[0].SubItems[6].Text = goodCount.ToString();
                UpdateInfo();
            }
            if (keyCode == 45)//该行数量减1
            {
                if (goodCount == 1)
                {
                    return;
                }
                goodCount--;
                this.lvGoods.SelectedItems[0].SubItems[6].Text = goodCount.ToString();
                UpdateInfo();
            }
            if (keyCode == 8)//删除改行
            {
                this.lvGoods.SelectedItems[0].Remove();
                UpdateInfo();
            }
        }
        //结算按钮
        private void button1_Click(object sender, EventArgs e)
        {
            if (this.cbSalesMan.Text.Equals("--请选择--"))
            {
                MessageBox.Show("请选择导购员");
            }
            else if (double.Parse(this.txtReceived.Text) < double.Parse(this.txtReceiving.Text))
            {
                MessageBox.Show("实付金额不足");
            }
            else
            {
                //帐单
                string sql = "insert into Sales(ReceiptsCode,SalesDate,AllMoney,SalesmanID,CashierID) values(@ReceiptsCode,getdate(),@AllMoney,@SalesmanID,@CashierID) select @@identity";
                DBhelper.PrepareSql(sql);
                DBhelper.SetParameter("ReceiptsCode", this.lblReceiptsCode.Text);
                DBhelper.SetParameter("AllMoney", this.txtReceiving.Text);
                DBhelper.SetParameter("SalesmanID", this.cbSalesMan.SelectedValue.ToString());
                DBhelper.SetParameter("CashierID", LoginConfig.SalesmanID);
                int salesID = int.Parse(DBhelper.ExecSclar().ToString());//取出自动增长的账单编号
                                                                         //明细表
                foreach (ListViewItem good in this.lvGoods.Items)
                {
                    string sql1 = "insert into SalesDetail(SalesID,GoodsID,Quantity,GoodsMoney) values(@SalesID,@GoodsID,@Quantity,@GoodsMoney)";
                    DBhelper.PrepareSql(sql1);
                    DBhelper.SetParameter("SalesID", salesID);
                    DBhelper.SetParameter("GoodsID", good.SubItems[7].Text);
                    DBhelper.SetParameter("Quantity", good.SubItems[6].Text);
                    DBhelper.SetParameter("GoodsMoney", good.SubItems[5].Text);
                    DBhelper.ExecNonQuery();
                }
                //库存更改
                foreach (ListViewItem good in this.lvGoods.Items)
                {
                    string sql2 = "update Goods set StockNum -= @StockNum where BarCode =@BarCode";
                    DBhelper.PrepareSql(sql2);
                    DBhelper.SetParameter("StockNum", good.SubItems[6].Text);
                    DBhelper.SetParameter("BarCode", good.Text.ToString());
                    DBhelper.ExecNonQuery();
                }
                MessageBox.Show("结算成功");
                this.txtCode.Text = "";
                this.lvGoods.Items.Clear();
                BindInfo();
            }
        }
        //输入实收找零
        private void txtReceived_KeyPress(object sender, KeyPressEventArgs e)
        {
            int keyCode = (int)e.KeyChar;
            if (keyCode != 13)
            {
                return ;
            }
            this.txtChanged.Text = (double.Parse(this.txtReceived.Text) - double.Parse(this.txtReceiving.Text)).ToString("F2");
        }
    }
}
