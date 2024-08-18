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
    public partial class StockReport : System.Web.UI.Page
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

            string Info2 = "Stock Report";

            DataTable dt = new DataTable();
            if (DropDownList1.SelectedItem.Text == "All")
            {
                SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                    };
                strnewrecord = "";
                strnewrecord = strnewrecord + "select t1.part_no as char1,t1.part_name as char2,";
                strnewrecord = strnewrecord + "(";
                strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) end)";
                strnewrecord = strnewrecord + "-";
                strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) end)";
                strnewrecord = strnewrecord + ")";
                strnewrecord = strnewrecord + " as num1,";
                strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) end) as num2,";
                strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) end) as num3 ";
                strnewrecord = strnewrecord + ",(select sum(l1.cost_price)/sum(l1.quantity) from purchasedetails l1 where l1.product_id=t1.id) as num4,(select sum(l1.rate)/sum(l1.quantity) from saledetails l1 where l1.product_id=t1.id) as num5,(select sum(QUANTITY) from SALERETURNS where PRODUCT_CODE=t1.PART_NO) as num6,(select sum(UNIT_PRICE) from SALERETURNS where PRODUCT_CODE=t1.PART_NO) as num7 from products t1 where t1.status=1 and ( ";
                strnewrecord = strnewrecord + "(";
                strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) end)";
                strnewrecord = strnewrecord + "-";
                strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) end)";
                strnewrecord = strnewrecord + ")>0 or ";
                strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) end) > 0 or ";
                strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) end)>0 )";
                dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
            }
            else
            {
                SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                    };
                strnewrecord = "";
                strnewrecord = strnewrecord + "select t1.part_no as char1,t1.part_name as char2,";
                strnewrecord = strnewrecord + "(";
                strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1 and t3.branch_id=@branch_id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1 and t3.branch_id=@branch_id) end)";
                strnewrecord = strnewrecord + "-";
                strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1 and t4.branch_id=@branch_id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1 and t4.branch_id=@branch_id) end)";
                strnewrecord = strnewrecord + ")";
                strnewrecord = strnewrecord + " as num1,";
                strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2 and t3.branch_id=@branch_id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2 and t3.branch_id=@branch_id) end) as num2,";
                strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2 and t4.branch_id=@branch_id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2 and t4.branch_id=@branch_id) end) as num3 ";
                strnewrecord = strnewrecord + ",(select sum(l1.cost_price)/sum(l1.quantity) from purchasedetails l1 where l1.product_id=t1.id) as num4,(select sum(l1.rate)/sum(l1.quantity) from saledetails l1 where l1.product_id=t1.id) as num5,(select sum(QUANTITY) from SALERETURNS where PRODUCT_CODE=t1.PART_NO) as num6,(select sum(UNIT_PRICE) from SALERETURNS where PRODUCT_CODE=t1.PART_NO) as num7 from products t1 where t1.status=1 and ( ";
                strnewrecord = strnewrecord + "(";
                strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) end)";
                strnewrecord = strnewrecord + "-";
                strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) end)";
                strnewrecord = strnewrecord + ")>0 or ";
                strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) end) > 0 or ";
                strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) end)>0 )";
                //Response.Write(strnewrecord);
                //return;
                dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
            }

            ReportDocument crystalReport1 = new ReportDocument();

            crystalReport1.Load(Server.MapPath("~/CrystalReports/StockReport1.rpt"));
            crystalReport1.DataDefinition.FormulaFields["CompanyName"].Text = "'" + CompanyName + "'";
            crystalReport1.DataDefinition.FormulaFields["BranchName"].Text = "'" + BranchName + "'";
            crystalReport1.DataDefinition.FormulaFields["Info1"].Text = "'" + Info1 + "'";
            crystalReport1.DataDefinition.FormulaFields["Info2"].Text = "'" + Info2 + "'";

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
                    crystalReport1.ExportToHttpResponse(formatType, Response, true, "StockReport");
                    Response.End();
                }
            }

            catch (Exception ex)
            {
                Response.Write(ex.Message.ToString());
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (TextBox3.Text != "")
            {
                string CompanyName = dbConnection.GetColumnValWithoutParameter("select name from companysetup", "name");

                string BranchName = "Branch: " + DropDownList1.SelectedItem.Text;

                string Info1 = "From: " + TextBox1.Text + " To: " + TextBox2.Text;

                string Info2 = "Stock Report";

                DataTable dt = new DataTable();
                if (DropDownList1.SelectedItem.Text == "All")
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@SearchText", SqlDbType.VarChar, 64) { Value = TextBox3.Text },
                    };
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "select t1.part_no as char1,t1.part_name as char2,";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + " as num1,";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) end) as num2,";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) end) as num3 ";
                    strnewrecord = strnewrecord + ",(select sum(l1.cost_price)/sum(l1.quantity) from purchasedetails l1 where l1.product_id=t1.id) as num4,(select sum(l1.rate)/sum(l1.quantity) from saledetails l1 where l1.product_id=t1.id) as num5,(select sum(QUANTITY) from SALERETURNS where PRODUCT_CODE='"+TextBox3.Text+"') as num6,(select sum(UNIT_PRICE) from SALERETURNS where PRODUCT_CODE='" + TextBox3.Text+"') as num7 from products t1 where t1.status=1 and (t1.part_no like @SearchText + '%' or t1.alter_part_no like @SearchText + '%') and ( ";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) end)";
                    strnewrecord = strnewrecord + ")>0 or ";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) end) > 0 or ";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) end)>0 )";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }
                else
                {
                    SqlParameter[] sp1 =
                        {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        new SqlParameter("@SearchText", SqlDbType.VarChar, 64) { Value = TextBox3.Text },
                    };
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "select t1.part_no as char1,t1.part_name as char2,";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1 and t3.branch_id=@branch_id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1 and t3.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1 and t4.branch_id=@branch_id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1 and t4.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + " as num1,";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2 and t3.branch_id=@branch_id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2 and t3.branch_id=@branch_id) end) as num2,";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2 and t4.branch_id=@branch_id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2 and t4.branch_id=@branch_id) end) as num3 ";
                    strnewrecord = strnewrecord + ",(select sum(l1.cost_price)/sum(l1.quantity) from purchasedetails l1 where l1.product_id=t1.id) as num4,(select sum(l1.rate)/sum(l1.quantity) from saledetails l1 where l1.product_id=t1.id) as num5 from products t1 where t1.status=1  and (t1.part_no like @SearchText + '%' or t1.alter_part_no like @SearchText + '%') and ( ";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) end)";
                    strnewrecord = strnewrecord + ")>0 or ";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) end) > 0 or ";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) end)>0 )";
                    //Response.Write(strnewrecord);
                    //return;
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }

                ReportDocument crystalReport1 = new ReportDocument();

                crystalReport1.Load(Server.MapPath("~/CrystalReports/StockReport.rpt"));
                crystalReport1.DataDefinition.FormulaFields["CompanyName"].Text = "'" + CompanyName + "'";
                crystalReport1.DataDefinition.FormulaFields["BranchName"].Text = "'" + BranchName + "'";
                crystalReport1.DataDefinition.FormulaFields["Info1"].Text = "'" + Info1 + "'";
                crystalReport1.DataDefinition.FormulaFields["Info2"].Text = "'" + Info2 + "'";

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
                        crystalReport1.ExportToHttpResponse(formatType, Response, true, "StockReport");
                        Response.End();
                    }
                }

                catch (Exception ex)
                {
                    Response.Write(ex.Message.ToString());
                }
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            if (TextBox4.Text != "")
            {
                string CompanyName = dbConnection.GetColumnValWithoutParameter("select name from companysetup", "name");

                string BranchName = "Branch: " + DropDownList1.SelectedItem.Text;

                string Info1 = "From: " + TextBox1.Text + " To: " + TextBox2.Text;

                string Info2 = "Stock Report";

                DataTable dt = new DataTable();
                if (DropDownList1.SelectedItem.Text == "All")
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@SearchText", SqlDbType.NVarChar, 128) { Value = TextBox4.Text },
                    };
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "select t1.part_no as char1,t1.part_name as char2,";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + " as num1,";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) end) as num2,";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) end) as num3 ";
                    strnewrecord = strnewrecord + ",(select sum(l1.cost_price)/sum(l1.quantity) from purchasedetails l1 where l1.product_id=t1.id) as num4,(select sum(l1.rate)/sum(l1.quantity) from saledetails l1 where l1.product_id=t1.id) as num5 from products t1 where t1.status=1 and t1.part_name like @SearchText + '%' and ( ";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) end)";
                    strnewrecord = strnewrecord + ")>0 or ";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) end) > 0 or ";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) end)>0 )";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }
                else
                {
                    SqlParameter[] sp1 =
                        {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        new SqlParameter("@SearchText", SqlDbType.NVarChar, 128) { Value = TextBox4.Text },
                    };
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "select t1.part_no as char1,t1.part_name as char2,";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1 and t3.branch_id=@branch_id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1 and t3.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1 and t4.branch_id=@branch_id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1 and t4.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + " as num1,";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2 and t3.branch_id=@branch_id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2 and t3.branch_id=@branch_id) end) as num2,";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2 and t4.branch_id=@branch_id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2 and t4.branch_id=@branch_id) end) as num3 ";
                    strnewrecord = strnewrecord + ",(select sum(l1.cost_price)/sum(l1.quantity) from purchasedetails l1 where l1.product_id=t1.id) as num4,(select sum(l1.rate)/sum(l1.quantity) from saledetails l1 where l1.product_id=t1.id) as num5 from products t1 where t1.status=1  and t1.part_name like @SearchText + '%' and ( ";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date<@bill_date1) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date<@bill_date1) end)";
                    strnewrecord = strnewrecord + ")>0 or ";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.bill_date>=@bill_date1 and t3.bill_date<=@bill_date2) end) > 0 or ";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.bill_date>=@bill_date1 and t4.bill_date<=@bill_date2) end)>0 )";
                    //Response.Write(strnewrecord);
                    //return;
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }

                ReportDocument crystalReport1 = new ReportDocument();

                crystalReport1.Load(Server.MapPath("~/CrystalReports/StockReport.rpt"));
                crystalReport1.DataDefinition.FormulaFields["CompanyName"].Text = "'" + CompanyName + "'";
                crystalReport1.DataDefinition.FormulaFields["BranchName"].Text = "'" + BranchName + "'";
                crystalReport1.DataDefinition.FormulaFields["Info1"].Text = "'" + Info1 + "'";
                crystalReport1.DataDefinition.FormulaFields["Info2"].Text = "'" + Info2 + "'";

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
                        crystalReport1.ExportToHttpResponse(formatType, Response, true, "StockReport");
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
}