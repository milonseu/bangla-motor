using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;
using ERP.App_Code;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class ProductLedger : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        double total1 = 0.00D;
        double total2 = 0.00D;
        double total3 = 0.00D;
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
            TextBox2.Text = DateTime.Now.ToString("dd/MM/yyyy");
            TextBox3.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            GridView1.DataSource = null;
            GridView1.DataBind();
            if (TextBox1.Text != "" & TextBox2.Text !="" & TextBox3.Text !="")
            {
                SqlParameter[] sp1_1 =
                {
                    new SqlParameter("@part_no", SqlDbType.VarChar, 64) { Value = TextBox1.Text },
                    new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox3.Text)) },
                };
                strnewrecord = "";
                strnewrecord = "select t2.NAME,convert(varchar, t1.bill_date, 103) as bill_date, t1.rate, t1.quantity, t1.price,t3.PART_NAME from saledetails t1 JOIN CUSTOMERS t2 on t1.CUSTOMER_ID=t2.Id JOIN PRODUCTS t3 on t3.Id=t1.PRODUCT_ID where product_id = (select id from products where part_no = @part_no) and t1.BILL_DATE>=@bill_date1 and t1.BILL_DATE<=@bill_date2 order by t1.bill_date";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1_1), GridView1);

            }
            else if (TextBox2.Text != "" & TextBox3.Text != "" & TextBox4.Text !="")
            {
                string input = TextBox4.Text;
                Match match = Regex.Match(input, @"^\d+");

                long code = Convert.ToInt64(match.Value); // Convert to Int64

                SqlParameter[] spt2_3 =
                {
                    new SqlParameter("@code", SqlDbType.BigInt) { Value = code }
                };

                strnewrecord = "select id from CUSTOMERS where code=@code";
                string custId = dbConnection.GetColumnVal(strnewrecord, "id", spt2_3);

                SqlParameter[] sp1_1 =
                {
                    new SqlParameter("@Id", SqlDbType.VarChar, 64) { Value = custId },
                    new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox3.Text)) },
                };
                strnewrecord = "";
                strnewrecord = "select t2.NAME,convert(varchar, t1.bill_date, 103) as bill_date, t1.rate, t1.quantity, t1.price,t3.PART_NAME from saledetails t1 JOIN CUSTOMERS t2 on t1.CUSTOMER_ID=t2.Id JOIN PRODUCTS t3 on t3.Id=t1.PRODUCT_ID where t1.CUSTOMER_ID=@Id and t1.BILL_DATE>=@bill_date1 and t1.BILL_DATE<=@bill_date2 order by t1.bill_date";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1_1), GridView1);
            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    e.Row.Cells[2].Text = double.Parse(e.Row.Cells[2].Text).ToString("N2", new CultureInfo("bn-BD"));
            //    e.Row.Cells[4].Text = double.Parse(e.Row.Cells[4].Text).ToString("N2", new CultureInfo("bn-BD"));
            //}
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
    }
}