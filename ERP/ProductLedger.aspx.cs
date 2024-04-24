using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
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
            //TextBox1.Text = DateTime.Now.ToString("dd/MM/yyyy");
            //TextBox2.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            GridView1.DataSource = null;
            GridView1.DataBind();
            if (TextBox1.Text != "")
            {
                SqlParameter[] sp1_1 =
                {
                    new SqlParameter("@part_no", SqlDbType.VarChar, 64) { Value = TextBox1.Text },
                };
                strnewrecord = "";
                strnewrecord = "select 'Purchase' as type,convert(varchar,bill_date,103) as bill_date,cost_price,quantity,(cost_price*quantity) as  total,0 as job_id from purchasedetails where product_id=(select id from products where part_no=@part_no)";
                strnewrecord = strnewrecord + " union all select 'Sale',convert(varchar,bill_date,103) as bill_date,rate,quantity,price,job_id from saledetails where product_id=(select id from products where part_no=@part_no) order by bill_date";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1_1), GridView1);

            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[2].Text = double.Parse(e.Row.Cells[2].Text).ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[4].Text = double.Parse(e.Row.Cells[4].Text).ToString("N2", new CultureInfo("bn-BD"));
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
    }
}