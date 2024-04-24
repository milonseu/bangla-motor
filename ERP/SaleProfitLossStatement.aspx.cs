using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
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
    public partial class SaleProfitLossStatement : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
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
                        myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from branches where status=1"), DropDownList1, "name", "id");
                        DropDownList1.Items.FindByText("--Select--").Text = "All";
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
                            SqlParameter[] sp147 =
                            {
                                new SqlParameter("@id", SqlDbType.BigInt) { Value = Request.Cookies["uid"].Value },
                            };
                            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithParameter("select t1.id,t1.name from branches t1 join users t2 on t1.id = t2.branch_id where t1.status=1 and t2.id=@id", sp147), DropDownList1, "name", "id");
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
            TextBox1.Text = DateTime.Now.ToString("dd/MM/yyyy");
            TextBox2.Text = DateTime.Now.ToString("dd/MM/yyyy");
            DropDownList3.Items.Clear();
            DropDownList3.Items.Insert(0, new ListItem("PDF", "1"));
            DropDownList3.Items.Insert(1, new ListItem("Excel", "2"));
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            string CompanyName = dbConnection.GetColumnValWithoutParameter("select name from companysetup", "name");

            string BranchName = "Branch: " + DropDownList1.SelectedItem.Text;

            string Info1 = "From: " + TextBox1.Text + " To: " + TextBox2.Text;

            string Info2 = "Sale Profit & Loss Statement";

            SqlParameter[] sp1_1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                    };
            string query = "";
            query = "select sum(vat_amount) as vat_amount,(sum(cash_discount)+sum(product_discount)+sum(coupon_amount)) as discount from sales where bill_date>=@bill_date1 and bill_date<=@bill_date2";

            DataTable zahid = dbConnection.GetDataTableWithParameter(query, sp1_1);

            DataTable dt = new DataTable();

            SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                    };
            strnewrecord = @"select cast(t4.s_inv_no as varchar) as char1,convert(varchar,t3.bill_date,103) as char2,concat(t1.part_no,' (',t1.part_name,')') as char3,t3.quantity as num3,
                t3.quantity * (select top 1 z1.cost_price from purchasedetails z1 where z1.product_id=t1.id and purchase_id<>0 order by z1.id desc) as num1,
                t3.price as num2
                from products t1
                join saledetails t3 on t1.id=t3.product_id
                join sales t4 on t3.sale_id=t4.id
                where t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2";
            dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);

            ReportDocument crystalReport1 = new ReportDocument();

            crystalReport1.Load(Server.MapPath("~/CrystalReports/SaleProfitLoss.rpt"));
            crystalReport1.DataDefinition.FormulaFields["CompanyName"].Text = "'" + CompanyName + "'";
            crystalReport1.DataDefinition.FormulaFields["BranchName"].Text = "'" + BranchName + "'";
            crystalReport1.DataDefinition.FormulaFields["Info1"].Text = "'" + Info1 + "'";
            crystalReport1.DataDefinition.FormulaFields["Info2"].Text = "'" + Info2 + "'";
            crystalReport1.DataDefinition.FormulaFields["VATS"].Text = "'" + zahid.Rows[0]["vat_amount"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["DiscountS"].Text = "'" + zahid.Rows[0]["discount"].ToString() + "'";

            crystalReport1.SetDataSource(dt);

            try
            {
                if (DropDownList3.SelectedValue == "1")
                {
                    string exportPath = Server.MapPath("~/Reports/zahid.pdf");
                    crystalReport1.ExportToDisk(ExportFormatType.PortableDocFormat, exportPath);
                    Response.Write("<script>");
                    Response.Write("window.open('ViewPDF.aspx?reportFile=" + Server.UrlEncode(exportPath) + "','_blank')");
                    Response.Write("<" + "/script>");
                }
                else
                {
                    ExportFormatType formatType = ExportFormatType.Excel;
                    crystalReport1.ExportToHttpResponse(formatType, Response, true, "SaleReport");
                    Response.End();
                }
            }

            catch (Exception ex)
            {
                Response.Write(ex.Message.ToString());
            }
        }
    }
}