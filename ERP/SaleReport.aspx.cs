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
    public partial class SaleReport : System.Web.UI.Page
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
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from customers where status=1"), DropDownList2, "name", "id");
            DropDownList2.Items.FindByText("--Select--").Text = "All";
            DropDownList3.Items.Clear();
            DropDownList3.Items.Insert(0, new ListItem("PDF", "1"));
            DropDownList3.Items.Insert(1, new ListItem("Excel", "2"));

            DropDownList4.Items.Clear();
            DropDownList4.Items.Insert(0, new ListItem("All", "0"));
            DropDownList4.Items.Insert(1, new ListItem("Job Card", "1"));
            DropDownList4.Items.Insert(2, new ListItem("From Shop", "2"));
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            string CompanyName = dbConnection.GetColumnValWithoutParameter("select name from companysetup", "name");

            string BranchName = "Branch: " + DropDownList1.SelectedItem.Text;

            string Info1 = "From: " + TextBox1.Text + " To: " + TextBox2.Text;

            string Info2 = "Sale Report";

            DataTable dt = new DataTable();
            if (DropDownList1.SelectedItem.Text == "All" && DropDownList2.SelectedItem.Text == "All")
            {
                if (DropDownList4.SelectedValue == "0")
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                    };
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id) as num1,concat(t2.cont_no,' (' ,t2.name,')') as char1,convert(varchar(16),t1.s_inv_no) as char2,convert(varchar,t1.bill_date,103) as char3,t1.bill_amount as num2,t1.vat_amount as num3,t1.cash_discount as num4,t1.product_discount as num5,t1.total_amount as num6,t3.user_name as char4,(select sum(QUANTITY) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num7,(select sum(UNIT_PRICE) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num8 from sales t1 join customers t2 on t1.customer_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 order by t1.bill_date";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }
                if (DropDownList4.SelectedValue == "1")
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                    };
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id) as num1,concat(t2.cont_no,' (' ,t2.name,')') as char1,convert(varchar(16),t1.s_inv_no) as char2,convert(varchar,t1.bill_date,103) as char3,t1.bill_amount as num2,t1.vat_amount as num3,t1.cash_discount as num4,t1.product_discount as num5,t1.total_amount as num6,t3.user_name as char4,(select sum(QUANTITY) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num7,(select sum(UNIT_PRICE) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num8 from sales t1 join customers t2 on t1.customer_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.job_id is not null order by t1.bill_date";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }
                if (DropDownList4.SelectedValue == "2")
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                    };
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id) as num1,concat(t2.cont_no,' (' ,t2.name,')') as char1,convert(varchar(16),t1.s_inv_no) as char2,convert(varchar,t1.bill_date,103) as char3,t1.bill_amount as num2,t1.vat_amount as num3,t1.cash_discount as num4,t1.product_discount as num5,t1.total_amount as num6,t3.user_name as char4,(select sum(QUANTITY) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num7,(select sum(UNIT_PRICE) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num8 from sales t1 join customers t2 on t1.customer_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.job_id is null order by t1.bill_date";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }
            }
            else if (DropDownList1.SelectedItem.Text != "All" && DropDownList2.SelectedItem.Text == "All")
            {
                if (DropDownList4.SelectedValue == "0")
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                    };
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id) as num1,concat(t2.cont_no,' (' ,t2.name,')') as char1,convert(varchar(16),t1.s_inv_no) as char2,convert(varchar,t1.bill_date,103) as char3,t1.bill_amount as num2,t1.vat_amount as num3,t1.cash_discount as num4,t1.product_discount as num5,t1.total_amount as num6,t3.user_name as char4,(select sum(QUANTITY) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num7,(select sum(UNIT_PRICE) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num8 from sales t1 join customers t2 on t1.customer_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.branch_id=@branch_id order by t1.bill_date";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }
                if (DropDownList4.SelectedValue == "1")
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                    };
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id) as num1,concat(t2.cont_no,' (' ,t2.name,')') as char1,convert(varchar(16),t1.s_inv_no) as char2,convert(varchar,t1.bill_date,103) as char3,t1.bill_amount as num2,t1.vat_amount as num3,t1.cash_discount as num4,t1.product_discount as num5,t1.total_amount as num6,t3.user_name as char4,(select sum(QUANTITY) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num7,(select sum(UNIT_PRICE) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num8 from sales t1 join customers t2 on t1.customer_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.branch_id=@branch_id and t1.job_id is not null order by t1.bill_date";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }
                if (DropDownList4.SelectedValue == "2")
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                    };
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id) as num1,concat(t2.cont_no,' (' ,t2.name,')') as char1,convert(varchar(16),t1.s_inv_no) as char2,convert(varchar,t1.bill_date,103) as char3,t1.bill_amount as num2,t1.vat_amount as num3,t1.cash_discount as num4,t1.product_discount as num5,t1.total_amount as num6,t3.user_name as char4,(select sum(QUANTITY) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num7,(select sum(UNIT_PRICE) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num8 from sales t1 join customers t2 on t1.customer_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.branch_id=@branch_id and t1.job_id is null order by t1.bill_date";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }
            }
            else if (DropDownList1.SelectedItem.Text == "All" && DropDownList2.SelectedItem.Text != "All")
            {
                if (DropDownList4.SelectedValue == "0")
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@customer_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                    };
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id) as num1,concat(t2.cont_no,' (' ,t2.name,')') as char1,convert(varchar(16),t1.s_inv_no) as char2,convert(varchar,t1.bill_date,103) as char3,t1.bill_amount as num2,t1.vat_amount as num3,t1.cash_discount as num4,t1.product_discount as num5,t1.total_amount as num6,t3.user_name as char4,(select sum(QUANTITY) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num7,(select sum(UNIT_PRICE) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num8 from sales t1 join customers t2 on t1.customer_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.customer_id=@customer_id order by t1.bill_date";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }
                if (DropDownList4.SelectedValue == "1")
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@customer_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                    };
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id) as num1,concat(t2.cont_no,' (' ,t2.name,')') as char1,convert(varchar(16),t1.s_inv_no) as char2,convert(varchar,t1.bill_date,103) as char3,t1.bill_amount as num2,t1.vat_amount as num3,t1.cash_discount as num4,t1.product_discount as num5,t1.total_amount as num6,t3.user_name as char4,(select sum(QUANTITY) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num7,(select sum(UNIT_PRICE) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num8 from sales t1 join customers t2 on t1.customer_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.customer_id=@customer_id and t1.job_id is not null order by t1.bill_date";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }
                if (DropDownList4.SelectedValue == "2")
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@customer_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                    };
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id) as num1,concat(t2.cont_no,' (' ,t2.name,')') as char1,convert(varchar(16),t1.s_inv_no) as char2,convert(varchar,t1.bill_date,103) as char3,t1.bill_amount as num2,t1.vat_amount as num3,t1.cash_discount as num4,t1.product_discount as num5,t1.total_amount as num6,t3.user_name as char4,(select sum(QUANTITY) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num7,(select sum(UNIT_PRICE) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num8 from sales t1 join customers t2 on t1.customer_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.customer_id=@customer_id and t1.job_id is null order by t1.bill_date";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }
            }
            else
            {
                if (DropDownList4.SelectedValue == "0")
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        new SqlParameter("@customer_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                    };
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id) as num1,concat(t2.cont_no,' (' ,t2.name,')') as char1,convert(varchar(16),t1.s_inv_no) as char2,convert(varchar,t1.bill_date,103) as char3,t1.bill_amount as num2,t1.vat_amount as num3,t1.cash_discount as num4,t1.product_discount as num5,t1.total_amount as num6,t3.user_name as char4,(select sum(QUANTITY) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num7,(select sum(UNIT_PRICE) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num8 from sales t1 join customers t2 on t1.customer_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.branch_id=@branch_id and t1.customer_id=@customer_id order by t1.bill_date";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }
                if (DropDownList4.SelectedValue == "1")
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        new SqlParameter("@customer_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                    };
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id) as num1,concat(t2.cont_no,' (' ,t2.name,')') as char1,convert(varchar(16),t1.s_inv_no) as char2,convert(varchar,t1.bill_date,103) as char3,t1.bill_amount as num2,t1.vat_amount as num3,t1.cash_discount as num4,t1.product_discount as num5,t1.total_amount as num6,t3.user_name as char4,(select sum(QUANTITY) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num7,(select sum(UNIT_PRICE) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num8 from sales t1 join customers t2 on t1.customer_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.branch_id=@branch_id and t1.customer_id=@customer_id and t1.job_id is not null order by t1.bill_date";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }
                if (DropDownList4.SelectedValue == "2")
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        new SqlParameter("@customer_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                    };
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id) as num1,concat(t2.cont_no,' (' ,t2.name,')') as char1,convert(varchar(16),t1.s_inv_no) as char2,convert(varchar,t1.bill_date,103) as char3,t1.bill_amount as num2,t1.vat_amount as num3,t1.cash_discount as num4,t1.product_discount as num5,t1.total_amount as num6,t3.user_name as char4,(select sum(QUANTITY) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num7,(select sum(UNIT_PRICE) from SALERETURNS where S_INV_NO=t1.S_INV_NO) as num8 from sales t1 join customers t2 on t1.customer_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.branch_id=@branch_id and t1.customer_id=@customer_id and t1.job_id is null order by t1.bill_date";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
                }
            }

            ReportDocument crystalReport1 = new ReportDocument();

            crystalReport1.Load(Server.MapPath("~/CrystalReports/SaleReport.rpt"));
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