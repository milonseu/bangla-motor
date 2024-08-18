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
    public partial class ReturnStockView : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        int totalQuantity = 0;
        double totalValue = 0.00;
        static string buttonclick = "1";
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

                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('You need to check your mental condition...'); window.location='http://" + Request.Url.Authority + Request.ApplicationPath + "/DashBoard.aspx';", true);
                        }
                    }
                    TextBox1.Text = DateTime.Now.ToString("dd/MM/yyyy");
                    TextBox2.Text = DateTime.Now.ToString("dd/MM/yyyy");
                }
            }
        }
        //1st Search
        protected void Button2_Click(object sender, EventArgs e)
        {
            GridView1.SelectedIndex = -1;
            SqlParameter[] sp2 =
                    {
                        new SqlParameter("@return_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@return_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                    };
            strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t1.s_inv_no,t1.product_code,t1.quantity,t1.rate,t1.mobile_no,convert(varchar,t1.return_date,103) as return_date from salereturns t1 where t1.return_date>=@return_date1 and t1.return_date<=@return_date2";
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp2), GridView1);

            buttonclick = "2";
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            GridView1.SelectedIndex = -1;
            SqlParameter[] sp2 =
                    {
                        new SqlParameter("@s_inv_no", SqlDbType.BigInt) { Value = TextBox3.Text },
                    };
            strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t1.s_inv_no,t1.product_code,t1.quantity,t1.rate,t1.mobile_no,convert(varchar,t1.return_date,103) as return_date from salereturns t1 where t1.s_inv_no=@s_inv_no";
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp2), GridView1);

            buttonclick = "3";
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
                totalQuantity = totalQuantity + int.Parse(e.Row.Cells[5].Text);
                totalValue = totalValue + double.Parse(e.Row.Cells[6].Text);
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[0].Visible = false;

                e.Row.Cells[4].Text = "Total: ";
                e.Row.Cells[5].Text = totalQuantity.ToString("N0", new CultureInfo("bn-BD"));
                e.Row.Cells[6].Text = totalValue.ToString("N2", new CultureInfo("bn-BD"));

                e.Row.Cells[4].CssClass = "text-right font-weight-bold";
                e.Row.Cells[5].CssClass = "text-right font-weight-bold";
                e.Row.Cells[6].CssClass = "text-right font-weight-bold";
            }
        }

        protected void GridView1_PreRender(object sender, EventArgs e)
        {
            GridView gv = (GridView)sender;
            if ((gv.ShowHeader == true && gv.Rows.Count > 0))
            {
                gv.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            if (gv.ShowFooter == true && gv.Rows.Count > 0)
            {
                gv.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Request.Cookies["utype"].Value == "Super Admin" || Request.Cookies["utype"].Value == "Admin")
            {
                GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;

                int count = 0;
                string strconnection = dbConnection.strconnection;
                SqlConnection myConnection = new SqlConnection(strconnection);
                SqlTransaction transaction;
                myConnection.Open();
                transaction = myConnection.BeginTransaction();

                try
                {
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "delete from salereturns where id=@id";
                    SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@id", grdrow.Cells[0].Text);
                    myCommand.ExecuteNonQuery();

                    strnewrecord = "";
                    strnewrecord = strnewrecord + "delete from purchasedetails where salereturn_id=@salereturn_id";
                    myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@salereturn_id", grdrow.Cells[0].Text);
                    myCommand.ExecuteNonQuery();

                    transaction.Commit();
                    myConnection.Close();

                    count = 1;
                }
                catch (SqlException sqlError)
                {
                    transaction.Rollback();
                    myConnection.Close();
                    string check = sqlError.Message;
                }
                if (count == 1)
                {
                    var alertScript = "alert('Delete Successfully...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                }
                else
                {
                    var alertScript = "alert('Error...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                }
                if (buttonclick == "2")
                {
                    Button2_Click(sender, e);
                }
                else
                {
                    Button3_Click(sender, e);
                }
            }
            else
            {
                var alertScript = "alert('You dont have permission!...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            //var u = grdrow.Cells[3].Text;
            Print(grdrow.Cells[3].Text);
        }
        public void Print(string invoice)
        {
            DataTable dtZahid = dbConnection.GetDataTableWithoutParameter("select name,address,contact_no,vat_reg_no,license_no,website,email,note1 from companysetup");

            strnewrecord = "";
            strnewrecord = " select t2.NAME as customer_Name,t2.cont_no,t2.address,t2.email_id,t1.s_inv_no, convert(varchar,t1.bill_date,103) as bill_date,t4.name as sr_name,t4.contact_no as sr_contact_no,t5.name as branch_name from sales t1 join customers t2 on t1.customer_id=t2.id  left join sr t4 on t1.sr_id=t4.id  join branches t5 on t1.branch_id=t5.id where t1.S_INV_NO='"+invoice+"' ";

            DataSet myDadaSet = dbConnection.GetDataSetWithoutParameter(strnewrecord);

            string ContactNo = myDadaSet.Tables[0].Rows[0]["cont_no"].ToString();
            string CustomerName = myDadaSet.Tables[0].Rows[0]["customer_name"].ToString();
            string CustomerAddress = myDadaSet.Tables[0].Rows[0]["address"].ToString();
            string Email = myDadaSet.Tables[0].Rows[0]["email_id"].ToString();

            string InvoiceNo = myDadaSet.Tables[0].Rows[0]["s_inv_no"].ToString();
            string InvoiceDate = myDadaSet.Tables[0].Rows[0]["bill_date"].ToString();
            string SRName = myDadaSet.Tables[0].Rows[0]["sr_name"].ToString();
            string SRMobileNo = myDadaSet.Tables[0].Rows[0]["sr_contact_no"].ToString();
            string SalePointName = myDadaSet.Tables[0].Rows[0]["branch_name"].ToString();
            

            

            myDadaSet.Clear();
            myDadaSet.Dispose();
            strnewrecord = "";
            strnewrecord = "select t2.PART_NAME as char1,t1.s_inv_no as num1,t1.product_code as char2,t1.quantity as num2,t1.rate as num3,t1.mobile_no as char3, convert(varchar,t1.return_date,103) as char4 from salereturns t1 join PRODUCTS t2 on t2.PART_NO=t1.PRODUCT_CODE where t1.S_INV_NO='"+ invoice + "'";

            DataTable dt = dbConnection.GetDataTableWithoutParameter(strnewrecord);

            ReportDocument crystalReport1 = new ReportDocument();

                crystalReport1.Load(Server.MapPath("~/CrystalReports/ReturnInReport.rpt"));
            

            crystalReport1.DataDefinition.FormulaFields["CompanyName"].Text = "'" + dtZahid.Rows[0]["name"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Address"].Text = "'" + dtZahid.Rows[0]["address"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Info1"].Text = "'Phone No.: " + dtZahid.Rows[0]["contact_no"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Info2"].Text = "'BIN No.: " + dtZahid.Rows[0]["license_no"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Info3"].Text = "'Email: " + dtZahid.Rows[0]["email"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Info4"].Text = "'Website: " + dtZahid.Rows[0]["website"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Note1"].Text = "'" + dtZahid.Rows[0]["note1"].ToString() + "'";

            crystalReport1.DataDefinition.FormulaFields["ContactNo"].Text = "'" + ContactNo + "'";
            crystalReport1.DataDefinition.FormulaFields["CustomerName"].Text = "'" + CustomerName + "'";
            crystalReport1.DataDefinition.FormulaFields["CustomerAddress"].Text = "'" + CustomerAddress + "'";
            crystalReport1.DataDefinition.FormulaFields["Email"].Text = "'" + Email + "'";
            crystalReport1.DataDefinition.FormulaFields["InvoiceNo"].Text = "'" + InvoiceNo + "'";
            crystalReport1.DataDefinition.FormulaFields["InvoiceDate"].Text = "'" + InvoiceDate + "'";
            crystalReport1.DataDefinition.FormulaFields["SRName"].Text = "'" + SRName + "'";
            crystalReport1.DataDefinition.FormulaFields["SRMobileNo"].Text = "'" + SRMobileNo + "'";
            crystalReport1.DataDefinition.FormulaFields["SalePointName"].Text = "'" + SalePointName + "'";

            

            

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