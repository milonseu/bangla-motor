using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;
using ERP.App_Code;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class TransferReport : System.Web.UI.Page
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
        public void GetData()
        {
            TextBox1.Text = DateTime.Now.ToString("dd/MM/yyyy");
            TextBox2.Text = DateTime.Now.ToString("dd/MM/yyyy");

            DropDownList3.Items.Clear();
            DropDownList3.Items.Insert(0, new ListItem("PDF", "1"));
            DropDownList3.Items.Insert(1, new ListItem("Excel", "2"));

            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from branches where status=1"), DropDownList1, "name", "id");
        }
        //From Branch Change Event
        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from branches where status=1 and id<>'" + DropDownList1.SelectedValue + "'"), DropDownList2, "name", "id");
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            string CompanyName = dbConnection.GetColumnValWithoutParameter("select name from companysetup", "name");

            string BranchName = "Branch: " + DropDownList1.SelectedItem.Text;

            string Info1 = "From: " + TextBox1.Text + " To: " + TextBox2.Text;

            string Info2 = "Transfer Report";

            DataTable dt = new DataTable();

            if (DropDownList2.SelectedValue == "")
            {
                SqlParameter[] sp1 =
                    {
                        new SqlParameter("@challan_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@challan_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@from_branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                    };
                strnewrecord = "select (select t3.name from branches t3 where t3.id=t1.to_branch_id) as char1,convert(varchar,t1.challan_date,103) as char2,t1.folio_no as char3,t1.quantity as num1 from transfers t1 where t1.challan_date>=@challan_date1 and t1.challan_date<=@challan_date2 and t1.from_branch_id=@from_branch_id order by t1.challan_date";
                dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
            }
            else
            {
                SqlParameter[] sp1 =
                    {
                        new SqlParameter("@challan_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@challan_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@from_branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        new SqlParameter("@to_branch_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                    };
                strnewrecord = "select (select t3.name from branches t3 where t3.id=t1.to_branch_id) as char1,convert(varchar,t1.challan_date,103) as char2,t1.folio_no as char3,t1.quantity as num1 from transfers t1 where t1.challan_date>=@challan_date1 and t1.challan_date<=@challan_date2 and t1.from_branch_id=@from_branch_id and t1.to_branch_id=@to_branch_id order by t1.challan_date";
                dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
            }

            ReportDocument crystalReport1 = new ReportDocument();

            crystalReport1.Load(Server.MapPath("~/CrystalReports/TransferReport.rpt"));
            crystalReport1.DataDefinition.FormulaFields["CompanyName"].Text = "'" + CompanyName + "'";
            crystalReport1.DataDefinition.FormulaFields["BranchName"].Text = "'" + BranchName + "'";
            crystalReport1.DataDefinition.FormulaFields["Info1"].Text = "'" + Info1 + "'";
            crystalReport1.DataDefinition.FormulaFields["Info2"].Text = "'" + Info2 + "'";

            if (dt.Rows.Count > 0)
            {
                crystalReport1.SetDataSource(dt);
            }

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