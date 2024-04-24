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

namespace ERP
{
    public partial class BankBook : System.Web.UI.Page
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

            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,('('+accno+') ' + name) as name from chartofaccounts where status=1 and alevel>2 and groupby=0 and whereto=2 order by name"), DropDownList2, "name", "id");

        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            string CompanyName = dbConnection.GetColumnValWithoutParameter("select name from companysetup", "name");
            string BranchName = "Branch: " + DropDownList1.SelectedItem.Text;
            string Info1 = "From: " + TextBox1.Text + " To: " + TextBox2.Text;
            string Info2 = "Bank Book";

            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();

            int startYear = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)).Year;

            double opndebit = 0;
            double opncredit = 0;
            double opnbalance = 0;

            if (DropDownList1.SelectedItem.Text == "All")
            {
                if (TextBox1.Text == "01/01/" + startYear)
                {
                    SqlParameter[] spb2_1 =
                        {
                            new SqlParameter("@vchdate", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                            new SqlParameter("@vchdate1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                            new SqlParameter("@chartofaccount_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                        };
                    strnewrecord = "";
                    strnewrecord = "select convert(varchar,t1.vchdate,103) as char1,t1.vchno as num1,t1.chqno as char2,convert(varchar,t1.chqdate,103) as char3,t1.remarks as char4,t2.accno as char5,t1.debit as num2,t1.credit as num3 from journalpostdetails t1 join chartofaccounts t2 on t1.chartofaccount_id=t2.id where t1.vchdate>=@vchdate and t1.vchdate<=@vchdate1 and chartofaccount_id=@chartofaccount_id and t2.whereto=2";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, spb2_1);

                    strnewrecord = "";
                    strnewrecord = "select opndebit, opncredit from openingbalances where chartofaccount_id='" + DropDownList2.SelectedValue + "'";
                    dt2 = dbConnection.GetDataTableWithoutParameter(strnewrecord);
                    if (dt2.Rows.Count > 0)
                    {
                        opndebit = double.Parse(dt2.Rows[0]["opndebit"].ToString());
                        opncredit = double.Parse(dt2.Rows[0]["opncredit"].ToString());
                        opnbalance = opndebit - opncredit;
                    }
                }
                else
                {
                    SqlParameter[] spb2_1 =
                        {
                            new SqlParameter("@vchdate", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                            new SqlParameter("@vchdate1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                            new SqlParameter("@chartofaccount_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                        };
                    strnewrecord = "";
                    strnewrecord = "select convert(varchar,t1.vchdate,103) as char1,t1.vchno as num1,t1.chqno as char2,convert(varchar,t1.chqdate,103) as char3,t1.remarks as char4,t2.accno as char5,t1.debit as num2,t1.credit as num3 from journalpostdetails t1 join chartofaccounts t2 on t1.chartofaccount_id=t2.id where t1.vchdate>=@vchdate and t1.vchdate<=@vchdate1 and t1.chartofaccount_id=@chartofaccount_id and t2.whereto=2";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, spb2_1);

                    SqlParameter[] spb2_1_1 =
                        {
                            new SqlParameter("@vchdate", SqlDbType.Date) { Value = myBaseClass.getdate("01/01/" + startYear) },
                            new SqlParameter("@vchdate1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                            new SqlParameter("@chartofaccount_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                        };
                    strnewrecord = "";
                    strnewrecord = "select sum(t1.debit) as debit,sum(t1.credit) as credit from journalpostdetails t1 where t1.vchdate>=@vchdate and t1.vchdate<@vchdate1 and chartofaccount_id=@chartofaccount_id";
                    dt1 = dbConnection.GetDataTableWithParameter(strnewrecord, spb2_1_1);

                    if (dt1.Rows.Count > 0)
                    {
                        opndebit = double.Parse(dt1.Rows[0]["debit"].ToString());
                        opncredit = double.Parse(dt1.Rows[0]["credit"].ToString());
                        opnbalance = opndebit - opncredit;
                    }

                    strnewrecord = "";
                    strnewrecord = "select opndebit, opncredit from openingbalances where chartofaccount_id='" + DropDownList2.SelectedValue + "'";
                    dt2 = dbConnection.GetDataTableWithoutParameter(strnewrecord);
                    if (dt2.Rows.Count > 0)
                    {
                        opndebit = opndebit + double.Parse(dt2.Rows[0]["opndebit"].ToString());
                        opncredit = opncredit + double.Parse(dt2.Rows[0]["opncredit"].ToString());
                        opnbalance = opnbalance + (opndebit - opncredit);
                    }

                }
            }
            else
            {
                if (TextBox1.Text == "01/01/" + startYear)
                {
                    SqlParameter[] spb2_2_1 =
                        {
                            new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                            new SqlParameter("@vchdate", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                            new SqlParameter("@vchdate1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                            new SqlParameter("@chartofaccount_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                        };
                    strnewrecord = "";
                    strnewrecord = "select convert(varchar,t1.vchdate,103) as char1,t1.vchno as num1,t1.chqno as char2,convert(varchar,t1.chqdate,103) as char3,t1.remarks as char4,t2.accno as char5,t1.debit as num2,t1.credit as num3 from journalpostdetails t1 join chartofaccounts t2 on t1.chartofaccount_id=t2.id where t1.vchdate>=@vchdate and t1.vchdate<=@vchdate1 and chartofaccount_id=@chartofaccount_id and branch_id=@branch_id and t2.whereto=2";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, spb2_2_1);

                    strnewrecord = "";
                    strnewrecord = "select opndebit, opncredit from openingbalances where chartofaccount_id='" + DropDownList2.SelectedValue + "'";
                    dt2 = dbConnection.GetDataTableWithoutParameter(strnewrecord);
                    if (dt2.Rows.Count > 0)
                    {
                        opndebit = double.Parse(dt2.Rows[0]["opndebit"].ToString());
                        opncredit = double.Parse(dt2.Rows[0]["opncredit"].ToString());
                        opnbalance = opndebit - opncredit;
                    }
                }
                else
                {
                    SqlParameter[] spb2_2_2 =
                        {
                            new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                            new SqlParameter("@vchdate", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                            new SqlParameter("@vchdate1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                            new SqlParameter("@chartofaccount_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                        };
                    strnewrecord = "";
                    strnewrecord = "select convert(varchar,t1.vchdate,103) as char1,t1.vchno as num1,t1.chqno as char2,convert(varchar,t1.chqdate,103) as char3,t1.remarks as char4,t2.accno as char5,t1.debit as num2,t1.credit as num3 from journalpostdetails t1 join chartofaccounts t2 on t1.chartofaccount_id=t2.id where t1.vchdate>=@vchdate and t1.vchdate<=@vchdate1 and chartofaccount_id=@chartofaccount_id and branch_id=@branch_id and t2.whereto=2";
                    dt = dbConnection.GetDataTableWithParameter(strnewrecord, spb2_2_2);

                    SqlParameter[] spb2_1_1 =
                        {
                            new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                            new SqlParameter("@vchdate", SqlDbType.Date) { Value = myBaseClass.getdate("01/01/" + startYear) },
                            new SqlParameter("@vchdate1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                            new SqlParameter("@chartofaccount_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                        };
                    strnewrecord = "";
                    strnewrecord = "select isnull(sum(t1.debit),0) as debit,isnull(sum(t1.credit),0) as credit from journalpostdetails t1 where t1.vchdate>=@vchdate and t1.vchdate<@vchdate1 and chartofaccount_id=@chartofaccount_id and branch_id=@branch_id";
                    dt1 = dbConnection.GetDataTableWithParameter(strnewrecord, spb2_1_1);

                    if (dt1.Rows.Count > 0)
                    {
                        opndebit = double.Parse(dt1.Rows[0]["debit"].ToString());
                        opncredit = double.Parse(dt1.Rows[0]["credit"].ToString());
                        opnbalance = opndebit - opncredit;
                    }

                    strnewrecord = "";
                    strnewrecord = "select opndebit, opncredit from openingbalances where chartofaccount_id='" + DropDownList2.SelectedValue + "'";
                    dt2 = dbConnection.GetDataTableWithoutParameter(strnewrecord);
                    if (dt2.Rows.Count > 0)
                    {
                        opndebit = opndebit + double.Parse(dt2.Rows[0]["opndebit"].ToString());
                        opncredit = opncredit + double.Parse(dt2.Rows[0]["opncredit"].ToString());
                        opnbalance = opnbalance + (opndebit - opncredit);
                    }
                }
            }




            ReportDocument crystalReport1 = new ReportDocument();

            crystalReport1.Load(Server.MapPath("~/CrystalReports/Ledger.rpt"));
            crystalReport1.DataDefinition.FormulaFields["CompanyName"].Text = "'" + CompanyName + "'";
            crystalReport1.DataDefinition.FormulaFields["BranchName"].Text = "'" + BranchName + "'";
            crystalReport1.DataDefinition.FormulaFields["Info1"].Text = "'" + Info1 + "'";
            crystalReport1.DataDefinition.FormulaFields["Info2"].Text = "'" + Info2 + "'";
            crystalReport1.DataDefinition.FormulaFields["AccNo"].Text = "'Acc No. : " + DropDownList2.SelectedItem.Text + "'";
            crystalReport1.DataDefinition.FormulaFields["SODebit"].Text = "'" + opndebit + "'";
            crystalReport1.DataDefinition.FormulaFields["SOCredit"].Text = "'" + opncredit + "'";
            crystalReport1.DataDefinition.FormulaFields["SOBalance"].Text = "'" + opnbalance + "'";

            crystalReport1.SetDataSource(dt);

            try
            {
                string exportPath = Server.MapPath("~/Reports/zahid.pdf");
                crystalReport1.ExportToDisk(ExportFormatType.PortableDocFormat, exportPath);
                Response.Write("<script>");
                Response.Write("window.open('ViewPDF.aspx?reportFile=" + Server.UrlEncode(exportPath) + "','_blank')");
                Response.Write("<" + "/script>");
            }

            catch (Exception ex)
            {
                Response.Write(ex.Message.ToString());
            }
        }
    }
}