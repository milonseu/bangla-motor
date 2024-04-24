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
    public partial class Coupon : System.Web.UI.Page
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
            Button2.Visible = true;
            Button3.Visible = false;
            Button4.Visible = false;
            Button5.Visible = true;

            RadioButton1.Checked = true;

            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter("select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,t1.no_of_coupon,t1.coupon_code,(select top 1 convert(varchar,expired,103) from coupondetails where coupon_id=t1.id) as expired,(case when t1.status=1 then 'Active' else 'Inactive' end) as status,t1.status as status1 from coupons t1"), GridView1);
        }
        //Submit
        protected void Button2_Click(object sender, EventArgs e)
        {
            int check = 0;
            SqlParameter[] sp1 =
            {
                new SqlParameter("@coupon_code", SqlDbType.NVarChar, 8) {Value=TextBox2.Text}
            };
            if (dbConnection.IsExistWithParameter("select * from coupons where coupon_code=@coupon_code", sp1))
            {
                var alertScript = "alert('This coupon code is already exist...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }
            if (check == 0)
            {
                string strconnection = dbConnection.strconnection;
                SqlConnection myConnection = new SqlConnection(strconnection);
                SqlTransaction transaction;
                myConnection.Open();
                transaction = myConnection.BeginTransaction(IsolationLevel.Serializable);

                try
                {
                    strnewrecord = "";
                    strnewrecord = "insert into coupons (no_of_coupon,coupon_code) values(@no_of_coupon,@coupon_code);SELECT CAST(scope_identity() AS bigint)";
                    SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@no_of_coupon", TextBox1.Text);
                    myCommand.Parameters.AddWithValue("@coupon_code", TextBox2.Text);
                    long id = (long)myCommand.ExecuteScalar();

                    for (int i = 0; i < int.Parse(TextBox1.Text); i++)
                    {
                        strnewrecord = "";
                        strnewrecord = "insert into coupondetails (coupon_id,coupon_code,min_purchase,discount,discount_type,max_discount,expired,user_id) " +
                            "values(@coupon_id,@coupon_code,@min_purchase,@discount,@discount_type,@max_discount,@expired,@user_id)";
                        myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                        myCommand.Parameters.AddWithValue("@coupon_id", id);
                        myCommand.Parameters.AddWithValue("@coupon_code", TextBox2.Text);
                        myCommand.Parameters.AddWithValue("@min_purchase", TextBox3.Text);
                        myCommand.Parameters.AddWithValue("@discount", TextBox4.Text);
                        if (RadioButton1.Checked)
                        {
                            myCommand.Parameters.AddWithValue("@discount_type", "1");
                        }
                        else
                        {
                            myCommand.Parameters.AddWithValue("@discount_type", "2");
                        }
                        myCommand.Parameters.AddWithValue("@max_discount", TextBox5.Text);
                        myCommand.Parameters.AddWithValue("@expired", myBaseClass.getdate(TextBox6.Text));
                        myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                        myCommand.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    myConnection.Close();
                    check = 1;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    myConnection.Close();

                    Response.Write(ex.Message);
                }
            }
            if (check > 0)
            {
                string alertScript = "alert('Coupon Submitted Successfully...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                Button5_Click(sender, e);
            }
            else
            {
                string alertScript = "alert('Error...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }
        }
        protected void GridView1_PreRender(object sender, EventArgs e)
        {
            GridView gv = (GridView)sender;
            if ((gv.ShowHeader == true && gv.Rows.Count > 0)
                || (gv.ShowHeaderWhenEmpty == true))
            {
                //Force GridView to use <thead> instead of <tbody>
                gv.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            if (gv.ShowFooter == true && gv.Rows.Count > 0)
            {
                //Force GridView to use <tfoot> instead of <tbody>
                gv.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }
        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;

                if (e.Row.Cells[e.Row.Cells.Count - 1].Text == "1")
                {
                    e.Row.Cells[e.Row.Cells.Count - 2].CssClass = "joniStatus text-center";

                }
                if (e.Row.Cells[e.Row.Cells.Count - 1].Text == "0")
                {
                    e.Row.Cells[e.Row.Cells.Count - 2].CssClass = "joniStatus1 text-center";
                }
            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlParameter[] sp2 =
            {
                new SqlParameter("@coupon_id", SqlDbType.BigInt) {Value=GridView1.SelectedRow.Cells[0].Text}
            };
            if (dbConnection.IsExistWithParameter("select coupon_code from coupondetails where coupon_id = @coupon_id and sale_id is not null", sp2))
            {
                string alertScript = "alert('Already used this coupon in invoice...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                return;
            }

            txtHiddenId.Text = GridView1.SelectedRow.Cells[0].Text;
            TextBox1.Text = GridView1.SelectedRow.Cells[3].Text;
            TextBox2.Text = GridView1.SelectedRow.Cells[4].Text;

            SqlParameter[] sp3 =
            {
                new SqlParameter("@coupon_id", SqlDbType.BigInt) {Value=GridView1.SelectedRow.Cells[0].Text}
            };

            DataSet ds = dbConnection.GetDataSetWithParameter("select top 1 cast(min_purchase as decimal(10,2)) as min_purchase,cast(discount as decimal(10,2)) as discount,(case when discount_type='1' then 'Percentage' else 'Fixed' end) as discount_type,cast(max_discount as decimal(10,2)) as max_discount,convert(varchar,expired,103) as expired from coupondetails where coupon_id=@coupon_id", sp3);
            if (ds.Tables[0].Rows.Count > 0)
            {
                TextBox3.Text = ds.Tables[0].Rows[0]["min_purchase"].ToString();
                TextBox4.Text = ds.Tables[0].Rows[0]["discount"].ToString();
                if (ds.Tables[0].Rows[0]["discount_type"].ToString() == "Percentage")
                {
                    RadioButton1.Checked = true;
                }
                else
                {
                    RadioButton2.Checked = true;
                }
                TextBox5.Text = ds.Tables[0].Rows[0]["max_discount"].ToString();
                TextBox6.Text = ds.Tables[0].Rows[0]["expired"].ToString();
            }

            Button2.Visible = false;
            Button3.Visible = true;
            Button4.Visible = true;
            Button5.Visible = true;
        }
        protected void btnCouponDetails_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            SqlParameter[] sp3 =
            {
                new SqlParameter("@coupon_id", SqlDbType.BigInt) {Value=grdrow.Cells[0].Text }
            };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select t1.coupon_code as 'Coupon Code',cast(min_purchase as decimal(9,2)) as 'Minimum Purchase',cast(discount as decimal(10,2)) as 'Discount',(case when discount_type='1' then 'Percentage' else 'Fixed' end) as 'Type',cast(max_discount as decimal(10,2)) as 'Maximum Discount',convert(varchar,expired,103) as 'Expired Date', '' as 'Invoice No' from coupondetails t1 where t1.coupon_id=@coupon_id", sp3), GridView2);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#CouponDetailsModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }
        //Status Modal
        protected void btnStatus_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            txtStatusId.Text = grdrow.Cells[0].Text;
            if (grdrow.Cells[grdrow.Cells.Count - 1].Text == "1")
            {
                lblStatus.Text = "Active";
            }
            if (grdrow.Cells[grdrow.Cells.Count - 1].Text == "0")
            {
                lblStatus.Text = "Inactive";
            }
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#statusModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }
        //Change Status
        protected void btnChangeStatus_Click(object sender, EventArgs e)
        {
            SqlParameter[] sp4 =
            {
                new SqlParameter("@id", SqlDbType.BigInt) {Value=txtStatusId.Text }
            };
            strnewrecord = "";
            string query = "";
            int check = 0;
            if (lblStatus.Text == "Active")
            {
                strnewrecord = "update coupons set status=0 where id=@id";
                check = 1;
            }
            if (lblStatus.Text == "Inactive")
            {
                strnewrecord = "update coupons set status=1 where id=@id";
                check = 2;
            }
            dbConnection.ExecuteQuery(strnewrecord, sp4);

            if (check == 1)
            {
                query = "update coupondetails set status=0,updated_at=getdate() where coupon_id=@coupon_id and sale_id is null";
            }
            else
            {
                query = "update coupondetails set status=1,updated_at=getdate() where coupon_id=@coupon_id and sale_id is null";
            }
            SqlParameter[] sp5 =
            {
                new SqlParameter("@coupon_id", SqlDbType.BigInt) {Value=txtStatusId.Text }
            };
            dbConnection.ExecuteQuery(query, sp5);

            Button5_Click(sender, e);

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#statusModal').modal('hide');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }
        //Edit
        protected void Button3_Click(object sender, EventArgs e)
        {
            int check = 0;
            SqlParameter[] sp6 =
            {
                new SqlParameter("@coupon_id", SqlDbType.BigInt) {Value=GridView1.SelectedRow.Cells[0].Text }
            };
            if (dbConnection.IsExistWithParameter("select coupon_code from coupondetails where coupon_id = @coupon_id and sale_id is not null", sp6))
            {
                string alertScript = "alert('Already used this coupon in invoice...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                return;
            }
            SqlParameter[] sp7 =
            {
                new SqlParameter("@id", SqlDbType.BigInt) {Value=txtHiddenId.Text }
            };
            if (dbConnection.GetColumnVal("select coupon_code from coupons where id=@id", "coupon_code", sp7).ToString() == TextBox2.Text)
            {

            }
            else
            {
                SqlParameter[] sp8 =
                {
                    new SqlParameter("@coupon_code", SqlDbType.BigInt) {Value=TextBox2.Text }
                };
                if (dbConnection.IsExistWithParameter("select * from coupons where coupon_code=@coupon_code", sp8))
                {
                    string alertScript = "alert('This coupon code already exist...');";
                    ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                    return;
                }
            }

            if (check == 0)
            {
                string strconnection = dbConnection.strconnection;
                SqlConnection myConnection = new SqlConnection(strconnection);
                SqlTransaction transaction;
                myConnection.Open();
                transaction = myConnection.BeginTransaction(IsolationLevel.Serializable);

                try
                {
                    strnewrecord = "";
                    strnewrecord = "update coupons set no_of_coupon=@no_of_coupon,coupon_code=@coupon_code where id=@id";
                    SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@no_of_coupon", TextBox1.Text);
                    myCommand.Parameters.AddWithValue("@coupon_code", TextBox2.Text);
                    myCommand.Parameters.AddWithValue("@id", txtHiddenId.Text);
                    myCommand.ExecuteNonQuery();

                    strnewrecord = "";
                    strnewrecord = "delete from coupondetails where coupon_id=@coupon_id";
                    myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@coupon_id", txtHiddenId.Text);
                    myCommand.ExecuteNonQuery();

                    for (int i = 0; i < int.Parse(TextBox1.Text); i++)
                    {
                        strnewrecord = "";
                        strnewrecord = "insert into coupondetails (coupon_id,coupon_code,min_purchase,discount,discount_type,max_discount,expired,user_id) " +
                            "values(@coupon_id,@coupon_code,@min_purchase,@discount,@discount_type,@max_discount,@expired,@user_id)";
                        myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                        myCommand.Parameters.AddWithValue("@coupon_id", txtHiddenId.Text);
                        myCommand.Parameters.AddWithValue("@coupon_code", TextBox2.Text);
                        myCommand.Parameters.AddWithValue("@min_purchase", TextBox3.Text);
                        myCommand.Parameters.AddWithValue("@discount", TextBox4.Text);
                        if (RadioButton1.Checked)
                        {
                            myCommand.Parameters.AddWithValue("@discount_type", "1");
                        }
                        else
                        {
                            myCommand.Parameters.AddWithValue("@discount_type", "2");
                        }
                        myCommand.Parameters.AddWithValue("@max_discount", TextBox5.Text);
                        myCommand.Parameters.AddWithValue("@expired", myBaseClass.getdate(TextBox6.Text));
                        myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                        myCommand.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    myConnection.Close();
                    check = 1;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    myConnection.Close();

                    Response.Write(ex.Message);
                }
                check = 1;
            }
            if (check > 0)
            {
                string alertScript = "alert('Coupons Updated Successfully...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                Button5_Click(sender, e);
            }
            else
            {
                string alertScript = "alert('Error...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }
        }
        //Delete
        protected void Button4_Click(object sender, EventArgs e)
        {
            SqlParameter[] sp9 =
            {
                new SqlParameter("@coupon_id", SqlDbType.BigInt) {Value=GridView1.SelectedRow.Cells[0].Text }
            };
            if (dbConnection.IsExistWithParameter("select coupon_code from coupondetails where coupon_id = @coupon_id and sale_id is not null", sp9))
            {
                string alertScript = "alert('Already used this coupon in invoice...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                Response.Redirect("Coupon.aspx");
            }
            else
            {
                SqlParameter[] sp10 =
                {
                    new SqlParameter("@id", SqlDbType.BigInt) {Value=txtHiddenId.Text }
                };
                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from coupons where id=@id";
                SqlParameter[] sp11 =
                {
                    new SqlParameter("@coupon_id", SqlDbType.BigInt) {Value=txtHiddenId.Text }
                };
                string query = "";
                query = query + "delete from coupondetails where coupon_id=@coupon_id";
                if (dbConnection.ExecuteQuery(strnewrecord, sp10) && dbConnection.ExecuteQuery(query, sp11))
                {
                    var alertScript = "alert('Delete Successfully...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    Response.Redirect("Coupon.aspx");
                }
                else
                {
                    var alertScript = "alert('Error...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                }
            }
        }
        //Refresh
        protected void Button5_Click(object sender, EventArgs e)
        {
            GetData();
            txtHiddenId.Text = "";
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
        }
    }
}