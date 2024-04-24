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
    public partial class InventoryCustomerLedger : System.Web.UI.Page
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
                        DropDownList2.Items.FindByText("--Select--").Text = "All";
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
                        if (dbConnection.IsExistWithParameter("select * from accuserpermissions where user_id=@user_id and nurl=@nurl", sp))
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
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,(cont_no + '(' + name + ')') as name from customers where status=1"), DropDownList2, "name", "id");
            DropDownList3.Items.Clear();
            DropDownList3.Items.Insert(0, new ListItem("PDF", "1"));
            DropDownList3.Items.Insert(1, new ListItem("Excel", "2"));
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string CompanyName = dbConnection.GetColumnValWithoutParameter("select name from companysetup", "name");

            string BranchName = "Branch: " + DropDownList1.SelectedItem.Text;

            string Info1 = "From: " + TextBox1.Text + " To: " + TextBox2.Text;

            string Info2 = "Cutomer Ledger";

            if (DropDownList1.SelectedItem.Text == "All" && DropDownList2.SelectedItem.Text == "All")
            {
                strnewrecord = "";
                strnewrecord = "select t1.cont_no as char1,t1.name as char2,t1.address as char3," +
                    "((case when (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.bill_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.bill_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end)" +
                    "-((case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end)" +
                    "+(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end)" +
                    "-(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end))) as num1," +
                    "(case when (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.bill_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t2.bill_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.bill_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t2.bill_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num2," +
                    "(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num3," +
                    "(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num4," +
                    "(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num5" +
                    " from customers t1 where t1.status=1";
            }
            else if (DropDownList1.SelectedItem.Text != "All" && DropDownList2.SelectedItem.Text == "All")
            {
                strnewrecord = "";
                strnewrecord = "select t1.cont_no as char1,t1.name as char2,t1.address as char3," +
                    "((case when (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.bill_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.bill_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end)" +
                    "-((case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end)" +
                    "+(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end)" +
                    "-(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end))) as num1," +
                    "(case when (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.bill_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t2.bill_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.bill_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t2.bill_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num2," +
                    "(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num3," +
                    "(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num4," +
                    "(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num5" +
                    " from customers t1 where t1.id='" + DropDownList2.SelectedValue + "'";
            }
            else if (DropDownList1.SelectedItem.Text == "All" && DropDownList2.SelectedItem.Text != "All")
            {
                strnewrecord = "";
                strnewrecord = "select t1.cont_no as char1,t1.name as char2,t1.address as char3," +
                    "((case when (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.branch_id='" + DropDownList1.SelectedValue + "' and t2.bill_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.branch_id='" + DropDownList1.SelectedValue + "' and t2.bill_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end)" +
                    "-((case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end)" +
                    "+(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end)" +
                    "-(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end))) as num1," +
                    "(case when (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.branch_id='" + DropDownList1.SelectedValue + "' and t2.bill_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t2.bill_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.branch_id='" + DropDownList1.SelectedValue + "' and t2.bill_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t2.bill_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num2," +
                    "(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num3," +
                    "(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num4," +
                    "(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num5" +
                    " from customers t1 where t1.status=1";
            }
            else
            {
                strnewrecord = "";
                strnewrecord = "select t1.cont_no as char1,t1.name as char2,t1.address as char3," +
                    "((case when (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.branch_id='" + DropDownList1.SelectedValue + "' and t2.bill_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.branch_id='" + DropDownList1.SelectedValue + "' and t2.bill_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end)" +
                    "-((case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end)" +
                    "+(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end)" +
                    "-(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date < '" + myBaseClass.getdate(TextBox1.Text) + "') end))) as num1," +
                    "(case when (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.branch_id='" + DropDownList1.SelectedValue + "' and t2.bill_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t2.bill_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t2.total_amount) from sales t2 where t2.job_id is null and t2.customer_id=t1.id and t2.branch_id='" + DropDownList1.SelectedValue + "' and t2.bill_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t2.bill_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num2," +
                    "(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=1 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num3," +
                    "(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=2 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num4," +
                    "(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id and t3.payment_status=3 and t3.branch_id='" + DropDownList1.SelectedValue + "' and t3.payment_date>='" + myBaseClass.getdate(TextBox1.Text) + "' and t3.payment_date<='" + myBaseClass.getdate(TextBox2.Text) + "') end) as num5" +
                    " from customers t1 where t1.id='" + DropDownList2.SelectedValue + "'";
            }

            DataTable dt = dbConnection.GetDataTableWithoutParameter(strnewrecord);

            ReportDocument crystalReport1 = new ReportDocument();

            crystalReport1.Load(Server.MapPath("~/CrystalReports/CustomerLedger.rpt"));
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
                    crystalReport1.ExportToHttpResponse(formatType, Response, true, "CustomerLedger");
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