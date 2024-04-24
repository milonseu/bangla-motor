using DAL;
using ERP.App_Code;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class ReturnStockView : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        int totalQuantity = 0;
        static string buttonclick = "1";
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
                    if (Request.Cookies["utype"].Value == "Super Admin" || Request.Cookies["utype"].Value == "Admin")
                    {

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

                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('You need to check your mental condition...'); window.location='http://" + Request.Url.Authority + Request.ApplicationPath + "/DashBoard.aspx';", true);
                        }
                    }
                    TextBox1.Text = DateTime.Now.ToString("dd/MM/yyyy");
                    TextBox2.Text = DateTime.Now.ToString("dd/MM/yyyy");
                }
            }
        }
        //1st Search
        protected void Button2_Click(object sender, EventArgs e)
        {
            GridView1.SelectedIndex = -1;
            SqlParameter[] sp2 =
                    {
                        new SqlParameter("@return_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@return_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                    };
            strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t1.s_inv_no,t1.product_code,t1.quantity,t1.unit_price,t1.mobile_no,convert(varchar,t1.return_date,103) as return_date from salereturns t1 where t1.return_date>=@return_date1 and t1.return_date<=@return_date2";
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp2), GridView1);

            buttonclick = "2";
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            GridView1.SelectedIndex = -1;
            SqlParameter[] sp2 =
                    {
                        new SqlParameter("@s_inv_no", SqlDbType.BigInt) { Value = TextBox3.Text },
                    };
            strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t1.s_inv_no,t1.product_code,t1.quantity,t1.unit_price,t1.mobile_no,convert(varchar,t1.return_date,103) as return_date from salereturns t1 where t1.s_inv_no=@s_inv_no";
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp2), GridView1);

            buttonclick = "3";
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
                totalQuantity = totalQuantity + int.Parse(e.Row.Cells[5].Text);
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[0].Visible = false;

                e.Row.Cells[4].Text = "Total: ";
                e.Row.Cells[5].Text = totalQuantity.ToString("N0", new CultureInfo("bn-BD"));

                e.Row.Cells[4].CssClass = "text-right font-weight-bold";
                e.Row.Cells[5].CssClass = "text-right font-weight-bold";
            }
        }

        protected void GridView1_PreRender(object sender, EventArgs e)
        {
            GridView gv = (GridView)sender;
            if ((gv.ShowHeader == true && gv.Rows.Count > 0))
            {
                gv.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            if (gv.ShowFooter == true && gv.Rows.Count > 0)
            {
                gv.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Request.Cookies["utype"].Value == "Super Admin" || Request.Cookies["utype"].Value == "Admin")
            {
                GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;

                int count = 0;
                string strconnection = dbConnection.strconnection;
                SqlConnection myConnection = new SqlConnection(strconnection);
                SqlTransaction transaction;
                myConnection.Open();
                transaction = myConnection.BeginTransaction();

                try
                {
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "delete from salereturns where id=@id";
                    SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@id", grdrow.Cells[0].Text);
                    myCommand.ExecuteNonQuery();

                    strnewrecord = "";
                    strnewrecord = strnewrecord + "delete from purchasedetails where salereturn_id=@salereturn_id";
                    myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@salereturn_id", grdrow.Cells[0].Text);
                    myCommand.ExecuteNonQuery();

                    transaction.Commit();
                    myConnection.Close();

                    count = 1;
                }
                catch (SqlException sqlError)
                {
                    transaction.Rollback();
                    myConnection.Close();
                    string check = sqlError.Message;
                }
                if (count == 1)
                {
                    var alertScript = "alert('Delete Successfully...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                }
                else
                {
                    var alertScript = "alert('Error...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                }
                if (buttonclick == "2")
                {
                    Button2_Click(sender, e);
                }
                else
                {
                    Button3_Click(sender, e);
                }
            }
            else
            {
                var alertScript = "alert('You dont have permission!...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
            }
        }
    }
}