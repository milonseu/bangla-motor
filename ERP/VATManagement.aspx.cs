using DAL;
using ERP.App_Code;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class VATManagement : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        public static int buttonclick = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Button1.Visible)
            {
                Button1.Visible = false;
                if (Request.Cookies["uid"] == null)
                {
                    Response.Redirect("login.aspx");
                }
                else
                {
                    if (Request.Cookies["utype"].Value == "Super Admin")
                    {
                        GetData();
                    }
                    else
                    {
                        string path = HttpContext.Current.Request.Url.AbsolutePath;
                        var lastPart = path.Split('/').Last();
                        path = "~/" + lastPart;
                        SqlParameter[] sp =
                        {
                            new SqlParameter("@user_id", SqlDbType.NVarChar, 64) { Value = Request.Cookies["uid"].Value },
                            new SqlParameter("@nurl", SqlDbType.NVarChar, 64) { Value = path }
                        };
                        if (dbConnection.IsExistWithParameter("select * from userpermissions where user_id=@user_id and nurl=@nurl", sp))
                        {
                            GetData();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('You need to check your mental condition...'); window.location='http://" + Request.Url.Authority + Request.ApplicationPath + "/DashBoard.aspx';", true);
                        }
                    }
                }
            }
        }
        private void GetData()
        {
            getCategoryData();
        }
        public void getCategoryData()
        {
            DropDownList2.Items.Clear();
            DropDownList2.Items.Insert(0, new ListItem("--Select--", ""));
            DataTable dt = new DataTable();
            dt = dbConnection.GetDataTableWithoutParameter("select t1.id,t1.name as subcategory,t2.name as category from subcategories t1 join categories t2 on t1.category_id=t2.id where t1.status=1 and t2.status=1");
            foreach (DataRow row in dt.Rows)
            {
                ListItem item = new ListItem();
                item.Text = row["subcategory"].ToString();
                item.Value = row["id"].ToString();
                item.Attributes["data-group"] = row["category"].ToString();
                DropDownList2.Items.Add(item);
            }
        }
        public void getCategoryData11(string categoryId)
        {
            getCategoryData();
            for (int i = 0; i < DropDownList2.Items.Count; i++)
            {
                if (DropDownList2.Items[i].Value == categoryId)
                {
                    DropDownList2.SelectedIndex = i;
                }
            }
        }
        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlParameter[] sp1 =
            {
                new SqlParameter("@category_id", SqlDbType.BigInt) {Value = DropDownList2.SelectedValue},
            };
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithParameter("select id,concat(part_name,' (',part_no,')') as name from products where category_id=@category_id and status=1", sp1), DropDownList3, "name", "id");

            var categoryId = DropDownList2.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            buttonclick = 1;
            SqlParameter[] sp2 =
            {
                new SqlParameter("@category_id", SqlDbType.BigInt) {Value = DropDownList2.SelectedValue},
            };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,((select name from categories where id = t3.category_id) + ' - ' + t3.name) as category,t1.part_no,t1.part_name,t4.name as unit from products t1 join subcategories t3 on t1.category_id=t3.id join units t4 on t1.unit_id=t4.id where t1.category_id=@category_id and t1.status=1", sp2), GridView1);

            var categoryId = DropDownList2.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            buttonclick = 2;
            SqlParameter[] sp3 =
            {
                new SqlParameter("@category_id", SqlDbType.BigInt) {Value = DropDownList2.SelectedValue},
                new SqlParameter("@id", SqlDbType.BigInt) {Value = DropDownList3.SelectedValue},
            };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,((select name from categories where id = t3.category_id) + ' - ' + t3.name) as category,t1.part_no,t1.part_name,t4.name as unit from products t1 join subcategories t3 on t1.category_id=t3.id join units t4 on t1.unit_id=t4.id where t1.category_id=@category_id and t1.id=@id and t1.status=1", sp3), GridView1);

            var categoryId = DropDownList2.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;
                TextBox txt1 = (TextBox)e.Row.Cells[e.Row.Cells.Count - 2].FindControl("vatTxt");
                var vat = dbConnection.GetColumnValWithoutParameter("select top 1 cast(amount as decimal(10,2)) as amount from vat where product_id='" + e.Row.Cells[0].Text + "' order by id desc", "amount");
                if (vat.ToString() == "")
                {
                    txt1.Text = "0";
                }
                else
                {
                    txt1.Text = vat.ToString();
                }
                e.Row.Cells[e.Row.Cells.Count - 1].CssClass = "text-center";
            }
        }

        protected void GridView1_PreRender(object sender, EventArgs e)
        {
            GridView gv = (GridView)sender;
            if ((gv.ShowHeader == true && gv.Rows.Count > 0)
                || (gv.ShowHeaderWhenEmpty == true))
            {
                gv.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            if (gv.ShowFooter == true && gv.Rows.Count > 0)
            {
                gv.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }

        protected void btnVATHistory_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            SqlParameter[] sp4 =
            {
                new SqlParameter("@product_id", SqlDbType.BigInt) {Value = grdrow.Cells[0].Text},
            };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select t2.part_no as 'Code',t2.part_name as 'Name',FORMAT(t1.amount,'N2') as 'Amount',CONVERT(varchar, t1.entry_at, 103) as [Entry Date],t1.user_id as [Entered By] from vat t1 join products t2 on t1.product_id = t2.id where t1.product_id=@product_id", sp4), GridView2);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#VATModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);

            var categoryId = DropDownList2.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            int count = 0;
            if (GridView1.Rows.Count > 0)
            {
                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    TextBox txt1 = (TextBox)GridView1.Rows[i].FindControl("vatTxt");
                    strnewrecord = "";
                    strnewrecord = "insert into vat (product_id,amount,user_id) ";
                    strnewrecord = strnewrecord + " values(@product_id,@amount,@user_id)";
                    SqlParameter[] sp4 =
                    {
                        new SqlParameter("@product_id", SqlDbType.BigInt) {Value = GridView1.Rows[i].Cells[0].Text},
                        new SqlParameter("@amount", SqlDbType.Money) {Value = Convert.ToDouble(txt1.Text)},
                        new SqlParameter("@user_id", SqlDbType.BigInt) {Value = Request.Cookies["uid"].Value},
                    };
                    dbConnection.ExecuteQuery(strnewrecord, sp4);
                    count = 1;
                }
                if (count > 0)
                {
                    var alertScript = "alert('VAT Entered Successfully...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    TextBox1.Text = "";
                    if (buttonclick == 1)
                    {
                        Button2_Click(sender, e);
                    }
                    if (buttonclick == 2)
                    {
                        Button3_Click(sender, e);
                    }
                }
                else
                {
                    var alertScript = "alert('Error...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                }
            }
        }
    }
}