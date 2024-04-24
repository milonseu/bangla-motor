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
    public partial class AvailabilityReport : System.Web.UI.Page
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
            DropDownList2.Items.Clear();
            DropDownList2.Items.Insert(0, new ListItem("Red", "1"));
            DropDownList2.Items.Insert(1, new ListItem("Yellow", "2"));
            DropDownList2.Items.Insert(2, new ListItem("Green", "3"));

            DropDownList3.Items.Clear();
            DropDownList3.Items.Insert(0, new ListItem("PDF", "1"));
            DropDownList3.Items.Insert(1, new ListItem("Excel", "2"));
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            string CompanyName = dbConnection.GetColumnValWithoutParameter("select name from companysetup", "name");

            string BranchName = "Branch: " + DropDownList1.SelectedItem.Text;

            string Info1 = "As On " + DateTime.Now.ToString("dd/MM/yyyy");

            string Info2 = "";

            DataTable dt = new DataTable();
            if (DropDownList1.SelectedItem.Text == "All")
            {
                if (DropDownList2.SelectedValue == "1")
                {
                    Info2 = "Availability Report (" + DropDownList2.SelectedItem.Text + ")";
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "select t1.part_no as char1,concat(t1.part_name,' (',short_description,')') as char2,t1.red_limit as num1,";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + " as num2";
                    strnewrecord = strnewrecord + " from products t1 where t1.status=1 and ";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + "<=t1.red_limit and t1.product_type=1 order by t1.part_name";

                    //Response.Write(strnewrecord);
                    //return;
                }
                if (DropDownList2.SelectedValue == "2")
                {
                    Info2 = "Availability Report (" + DropDownList2.SelectedItem.Text + ")";
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "select t1.part_no as char1,concat(t1.part_name,' (',short_description,')') as char2,t1.yellow_limit as num1,";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + " as num2";
                    strnewrecord = strnewrecord + " from products t1 where t1.status=1 and ";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + "<t1.green_limit and ";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + ">=t1.yellow_limit and t1.product_type=1 order by t1.part_name";

                }
                if (DropDownList2.SelectedValue == "3")
                {
                    Info2 = "Availability Report (" + DropDownList2.SelectedItem.Text + ")";
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "select t1.part_no as char1,concat(t1.part_name,' (',short_description,')') as char2,t1.green_limit as num1,";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + " as num2";
                    strnewrecord = strnewrecord + " from products t1 where t1.status=1 and ";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + ">=t1.green_limit and t1.product_type=1 order by t1.part_name";
                }
                dt = dbConnection.GetDataTableWithoutParameter(strnewrecord);
            }
            else
            {
                SqlParameter[] sp1 =
                    {
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                    };
                if (DropDownList2.SelectedValue == "1")
                {
                    Info2 = "Availability Report (" + DropDownList2.SelectedItem.Text + ")";
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "select t1.part_no as char1,concat(t1.part_name,' (',short_description,')') as char2,t1.red_limit as num1,";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.branch_id=@branch_id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.branch_id=@branch_id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + " as num2";
                    strnewrecord = strnewrecord + " from products t1 where t1.status=1 and ";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.branch_id=@branch_id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.branch_id=@branch_id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + "<=t1.red_limit and t1.product_type=1 order by t1.part_name";
                }
                if (DropDownList2.SelectedValue == "2")
                {
                    Info2 = "Availability Report (" + DropDownList2.SelectedItem.Text + ")";
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "select t1.part_no as char1,concat(t1.part_name,' (',short_description,')') as char2,t1.yellow_limit as num1,";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.branch_id=@branch_id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.branch_id=@branch_id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + " as num2";
                    strnewrecord = strnewrecord + " from products t1 where t1.status=1 and ";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.branch_id=@branch_id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.branch_id=@branch_id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + ">t1.green_limit and ";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.branch_id=@branch_id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.branch_id=@branch_id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + "<=t1.yellow_limit and t1.product_type=1 order by t1.part_name";

                }
                if (DropDownList2.SelectedValue == "3")
                {
                    Info2 = "Availability Report (" + DropDownList2.SelectedItem.Text + ")";
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "select t1.part_no as char1,concat(t1.part_name,' (',short_description,')') as char2,t1.green_limit as num1,";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.branch_id=@branch_id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.branch_id=@branch_id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + " as num2";
                    strnewrecord = strnewrecord + " from products t1 where t1.status=1 and ";
                    strnewrecord = strnewrecord + "(";
                    strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.branch_id=@branch_id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id and t3.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + "-";
                    strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.branch_id=@branch_id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id and t4.branch_id=@branch_id) end)";
                    strnewrecord = strnewrecord + ")";
                    strnewrecord = strnewrecord + ">=t1.green_limit and t1.product_type=1 order by t1.part_name";
                }
                dt = dbConnection.GetDataTableWithParameter(strnewrecord, sp1);
            }

            ReportDocument crystalReport1 = new ReportDocument();

            crystalReport1.Load(Server.MapPath("~/CrystalReports/AvailabilityReport.rpt"));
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
            //SqlParameter[] spb113 =
            //{
            //    new SqlParameter("fin_date", SqlDbType.Date) {Value=DateTime.Now.ToString("yyyy/MM/dd")},
            //};
            //var finyearId = dbConnection.GetColumnVal("select id from businessyear where @fin_date>=from_date and @fin_date<=to_date", "id", spb113);

            GridView1.DataSource = null;
            GridView1.DataBind();

            string alterPartNo = dbConnection.GetColumnValWithoutParameter("select alter_part_no from products where part_no='"+ txtSearch.Text + "'", "alter_part_no");

            if (alterPartNo == "")
            {
                strnewrecord = "";
                strnewrecord = strnewrecord + "select t1.id,'' as sl,t1.part_no,t1.part_name,t1.short_description,t1.rack_level,";
                strnewrecord = strnewrecord + "(";
                strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) end)";
                strnewrecord = strnewrecord + "-";
                strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) end)";
                strnewrecord = strnewrecord + ")";
                strnewrecord = strnewrecord + " as quantity";
                strnewrecord = strnewrecord + " from products t1 where t1.status=1 and (t1.part_no like '" + txtSearch.Text + "%' or t1.alter_part_no like '" + txtSearch.Text + "%')";
            }
            else
            {
                strnewrecord = "";
                strnewrecord = strnewrecord + "select t1.id,'' as sl,t1.part_no,t1.part_name,t1.short_description,t1.rack_level,";
                strnewrecord = strnewrecord + "(";
                strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) end)";
                strnewrecord = strnewrecord + "-";
                strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) end)";
                strnewrecord = strnewrecord + ")";
                strnewrecord = strnewrecord + " as quantity";
                strnewrecord = strnewrecord + " from products t1 where t1.status=1 and (t1.part_no like '" + txtSearch.Text + "%' or t1.alter_part_no like '" + txtSearch.Text + "%' or t1.part_no like '" + alterPartNo + "%' or t1.alter_part_no like '" + alterPartNo + "%')";
            }

            
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter(strnewrecord), GridView1);

            //Response.Write(strnewrecord);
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
                e.Row.Cells[1].Text = (e.Row.RowIndex + 1).ToString();
                //string product_name = dbConnection.GetColumnValWithoutParameter("select name from productphotos where product_id='" + e.Row.Cells[0].Text + "' and featured=1", "name");
                //e.Row.Cells[2].Text = "<img src='Products/" + product_name + "' width='60px' height='100px'/>";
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

        protected void Button4_Click(object sender, EventArgs e)
        {
            GridView1.DataSource = null;
            GridView1.DataBind();

            if (TextBox1.Text != "")
            {
                strnewrecord = "";
                strnewrecord = strnewrecord + "select t1.id,'' as sl,t1.part_no,t1.part_name,t1.short_description,t1.rack_level,";
                strnewrecord = strnewrecord + "(";
                strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) end)";
                strnewrecord = strnewrecord + "-";
                strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) end)";
                strnewrecord = strnewrecord + ")";
                strnewrecord = strnewrecord + " as quantity";
                strnewrecord = strnewrecord + " from products t1 where t1.status=1 and t1.part_name like '" + TextBox1.Text + "%'";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter(strnewrecord), GridView1);
            }
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            GridView1.DataSource = null;
            GridView1.DataBind();

            if (TextBox2.Text != "")
            {
                strnewrecord = "";
                strnewrecord = strnewrecord + "select t1.id,'' as sl,t1.part_no,t1.part_name,t1.short_description,t1.rack_level,";
                strnewrecord = strnewrecord + "(";
                strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) end)";
                strnewrecord = strnewrecord + "-";
                strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) end)";
                strnewrecord = strnewrecord + ")";
                strnewrecord = strnewrecord + " as quantity";
                strnewrecord = strnewrecord + " from products t1 where t1.status=1 and id in (select product_id from opmodelproductrels where chesis_no='"+ TextBox2.Text  +"')";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter(strnewrecord), GridView1);
            }
        }
    }
}