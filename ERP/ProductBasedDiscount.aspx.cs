using DAL;
using ERP.App_Code;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class ProductBasedDiscount : System.Web.UI.Page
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
            dt = dbConnection.GetDataTableWithoutParameter("select t1.id,t1.name as subcategory,t2.name as category from subcategories t1 join categories t2 on t1.category_id=t2.id");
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
                new SqlParameter("@category_id", SqlDbType.BigInt) {Value = DropDownList2.SelectedValue}
            };
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithParameter("select id,concat(part_no,' ## ',part_name) as name from products where category_id=@category_id and status=1", sp1), DropDownList3, "name", "id");

            var categoryId = DropDownList2.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            buttonclick = 1;

            SqlParameter[] sp2 =
            {
                new SqlParameter("@category_id", SqlDbType.BigInt) {Value = DropDownList2.SelectedValue}
            };

            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,(t1.part_no + ' ## ' + ((select name from categories where id = t3.category_id) + ' - ' + t3.name) + ' ## ' + t1.part_name + ' ## ' + t4.name) as product from products t1 join subcategories t3 on t1.category_id=t3.id join units t4 on t1.unit_id=t4.id where t1.category_id=@category_id and t1.status=1", sp2), GridView1);

            var categoryId = DropDownList2.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            buttonclick = 2;

            SqlParameter[] sp3 =
            {
                new SqlParameter("@category_id", SqlDbType.BigInt) {Value = DropDownList2.SelectedValue},
                new SqlParameter("@id", SqlDbType.BigInt) {Value = DropDownList3.SelectedValue}
            };

            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,(t1.part_no + ' ## ' + ((select name from categories where id = t3.category_id) + ' - ' + t3.name) + ' ## ' + t1.part_name + ' ## ' + t4.name) as product from products t1 join subcategories t3 on t1.category_id=t3.id join units t4 on t1.unit_id=t4.id where t1.category_id=@category_id and t1.id=@id and t1.status=1", sp3), GridView1);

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
                TextBox txt1 = (TextBox)e.Row.Cells[e.Row.Cells.Count - 4].FindControl("discountTxt");
                TextBox txt2 = (TextBox)e.Row.Cells[e.Row.Cells.Count - 3].FindControl("fromTxt");
                TextBox txt3 = (TextBox)e.Row.Cells[e.Row.Cells.Count - 2].FindControl("toTxt");
                SqlParameter[] sp4 =
                {
                    new SqlParameter("@product_id", SqlDbType.BigInt) {Value = e.Row.Cells[0].Text}
                };
                var dicount = dbConnection.GetColumnVal("select top 1 cast(discount as decimal(10,2)) as discount from productdiscounts where product_id=@product_id order by id desc", "discount", sp4);
                SqlParameter[] sp5 =
                {
                    new SqlParameter("@product_id", SqlDbType.BigInt) {Value = e.Row.Cells[0].Text}
                };
                var from = dbConnection.GetColumnVal("select top 1 convert(varchar,from_date,103) as from_date from productdiscounts where product_id=@product_id order by id desc", "from_date", sp5);
                SqlParameter[] sp6 =
                {
                    new SqlParameter("@product_id", SqlDbType.BigInt) {Value = e.Row.Cells[0].Text}
                };
                var to = dbConnection.GetColumnVal("select top 1 convert(varchar,to_date,103) as to_date from productdiscounts where product_id=@product_id order by id desc", "to_date", sp6);
                if (dicount.ToString() == "")
                {
                    txt1.Text = "0";
                }
                else
                {
                    txt1.Text = dicount.ToString();
                }
                if (from.ToString() == "")
                {
                    txt2.Text = DateTime.Now.ToString("dd/MM/yyyy");
                }
                else
                {
                    txt2.Text = from.ToString();
                }
                if (to.ToString() == "")
                {
                    txt3.Text = DateTime.Now.ToString("dd/MM/yyyy");
                }
                else
                {
                    txt3.Text = to.ToString();
                }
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

        protected void btnHistory_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            SqlParameter[] sp7 =
                {
                    new SqlParameter("@product_id", SqlDbType.BigInt) {Value = grdrow.Cells[0].Text}
                };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select concat(t2.part_no,' ## ',t2.part_name) as 'Name',FORMAT(t1.discount,'N2') as 'Discount Amount',CONVERT(varchar, t1.from_date, 103) as [From Date],CONVERT(varchar, t1.to_date, 103) as [To Date],CONVERT(varchar, t1.entry_at, 103) as [Entry Date],t1.user_id as [Entered By] from productdiscounts t1 join products t2 on t1.product_id = t2.id where t1.product_id=@product_id order by t1.id desc", sp7), GridView2);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#DiscountModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);

            var categoryId = DropDownList2.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int count = 0;
            string strconnection = dbConnection.strconnection;
            SqlConnection myConnection = new SqlConnection(strconnection);
            SqlTransaction transaction;
            myConnection.Open();
            transaction = myConnection.BeginTransaction(IsolationLevel.Serializable);

            try
            {
                TextBox txt1 = (TextBox)GridView1.SelectedRow.Cells[5].FindControl("discountTxt");
                TextBox txt2 = (TextBox)GridView1.SelectedRow.Cells[6].FindControl("fromTxt");
                TextBox txt3 = (TextBox)GridView1.SelectedRow.Cells[7].FindControl("toTxt");
                strnewrecord = "";
                strnewrecord = "insert into productdiscounts (product_id,discount,from_date,to_date,user_id) values (@product_id,@discount,@from_date,@to_date,@user_id);SELECT CAST(scope_identity() AS bigint)";
                SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@product_id", GridView1.SelectedRow.Cells[0].Text);
                myCommand.Parameters.AddWithValue("@discount", txt1.Text);
                myCommand.Parameters.AddWithValue("@from_date", Convert.ToDateTime(myBaseClass.getdate(txt2.Text)));
                myCommand.Parameters.AddWithValue("@to_date", Convert.ToDateTime(myBaseClass.getdate(txt3.Text)));
                myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                long id = (long)myCommand.ExecuteScalar();

                //strnewrecord = "";
                //strnewrecord = @"spUserLogs";
                //myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                //myCommand.CommandType = CommandType.StoredProcedure;
                //myCommand.Parameters.AddWithValue("@UNIQUE_ID", id);
                //myCommand.Parameters.AddWithValue("@TABLE_ID", "25");
                //myCommand.Parameters.AddWithValue("@USER_ID", Request.Cookies["uid"].Value);
                //myCommand.Parameters.AddWithValue("@ACTION_TYPE", "I");
                //myCommand.ExecuteNonQuery();

                transaction.Commit();
                myConnection.Close();

                count = 1;
            }
            catch (SqlException sqlError)
            {
                transaction.Rollback();
                myConnection.Close();
                Response.Write(sqlError.Message);
                //string alertScript = sqlError.Message;
                //ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }

            if (count > 0)
            {
                var alertScript = "alert('Product Based Entered Successfully...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);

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