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
    public partial class CustomerLedgerDetails : System.Web.UI.Page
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
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,(cont_no + '(' + name + ')') as name from customers where status=1"), DropDownList2, "name", "id");
            DropDownList3.Items.Clear();
            DropDownList3.Items.Insert(0, new ListItem("PDF", "1"));
            DropDownList3.Items.Insert(1, new ListItem("Excel", "2"));
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            GridView1.DataSource = null;
            GridView1.DataBind();

            if (DropDownList1.SelectedValue == "")
            {
                if (DropDownList2.SelectedValue != "")
                {
                    SqlParameter[] sp1_1 =
                    {
                        new SqlParameter("@customer_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                    };
                    strnewrecord = "";
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id) as Sl,inv_no,convert(varchar,bill_date,103) as bill_date,reg_no,total,(select sum(amount) from customerpaymentdetails where job_id=t1.job_id) as paid,'' as due from opjobsheets t1 where customer_id=@customer_id and cast(t1.bill_date as date)>=@bill_date1 and cast(t1.bill_date as date)<=@bill_date2";
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1_1), GridView1);
                }
            }
            else
            {
                if (DropDownList2.SelectedValue != "")
                {
                    SqlParameter[] sp1_1 =
                    {
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        new SqlParameter("@customer_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                    };
                    strnewrecord = "";
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id) as Sl,inv_no,convert(varchar,bill_date,103) as bill_date,reg_no,total,(select sum(amount) from customerpaymentdetails where job_id=t1.job_id) as paid,'' as due from opjobsheets t1 where branch_id=@branch_id and customer_id=@customer_id and cast(t1.bill_date as date)>=@bill_date1 and cast(t1.bill_date as date)<=@bill_date2";
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1_1), GridView1);
                }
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

        protected void Button2_Click(object sender, EventArgs e)
        {

        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {

            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.Cells[4].Text == "&nbsp;")
                {
                    e.Row.Cells[4].Text = "0";
                }
                if (e.Row.Cells[5].Text == "&nbsp;")
                {
                    e.Row.Cells[5].Text = "0";
                }
                double total = double.Parse(e.Row.Cells[4].Text);
                total1 = total1 + total;
                double paid = double.Parse(e.Row.Cells[5].Text);
                total2 = total2 + paid;
                double due = total - paid;
                total3 = total3 + due;
                e.Row.Cells[4].Text = total.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[5].Text = paid.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[6].Text = due.ToString("N2", new CultureInfo("bn-BD"));
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[3].Font.Size = 15;
                e.Row.Cells[4].Font.Size = 15;
                e.Row.Cells[5].Font.Size = 15;
                e.Row.Cells[6].Font.Size = 15;

                e.Row.Cells[3].Text = "Total:";
                e.Row.Cells[4].Text = total1.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[5].Text = total2.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[6].Text = total3.ToString("N2", new CultureInfo("bn-BD"));

                e.Row.Cells[6].BackColor = System.Drawing.Color.Red;
                e.Row.Cells[6].ForeColor = System.Drawing.Color.White;
            }
        }
    }
}