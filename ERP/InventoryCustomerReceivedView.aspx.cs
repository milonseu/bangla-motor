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
    public partial class InventoryCustomerReceivedView : System.Web.UI.Page
    {
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        string strnewrecord = "";
        double total1 = 0D;
        double total2 = 0D;
        double total3 = 0D;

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
                                new SqlParameter("'"+ DropDownList2.SelectedValue +"'", SqlDbType.NVarChar, 64) { Value = Request.Cookies["uid"].Value },
                            };
                            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithParameter("select t1.id,t1.name from branches t1 join users t2 on t1.id = t2.branch_id where t1.status=1 and t2.id='" + DropDownList2.SelectedValue + "'", sp147), DropDownList1, "name", "id");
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
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select distinct t1.id,(t1.cont_no + '(' + t1.name + ')') as name from customers t1 join sales t2 on t1.id=t2.customer_id where t1.status=1 and t2.job_id is null"), DropDownList2, "name", "id");
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            GridView1.SelectedIndex = -1;
            GridView1.DataSource = null;
            GridView1.DataBind();

            strnewrecord = "";
            if (DropDownList1.SelectedItem.Text == "All" && DropDownList2.SelectedItem.Text == "All")
            {
                SqlParameter[] sp1 =
                    {
                        new SqlParameter("@payment_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@payment_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                    };
                strnewrecord = strnewrecord + "select ROW_NUMBER() over (order by t1.id) as sl,t1.id,(case when t1.payment_mode=1 then 'Cash' when t1.payment_mode=2 then concat('MFS (',(case when t1.mfs_type=1 then 'Bkash' when t1.mfs_type=2 then 'Rocket' else 'Nagad' end),')') when t1.payment_mode=3 then concat('Card (',(case when t1.card_type=1 then 'Visa' when t1.card_type=2 then 'Master' when t1.card_type=3 then 'Nexus' else 'AmEx' end),')') when t1.payment_mode=4 then 'Cash On Delivery' else 'Cheque' end) as payment_mode,concat(t2.bank_name,' (',t2.account_no,')') as bank_info,t1.cheque_no,(case when t1.cheque_date is null then null else convert(varchar,t1.cheque_date,103) end) as cheque_date,t1.payment_amount,t1.discount_amount,(t1.payment_amount-t1.discount_amount) as total_amount,t1.customer_id,t1.status,'' as s_inv_no from customerpayments t1 left join bankaccounts t2 on t1.bank_id=t2.id where t1.payment_date>=@payment_date1 and t1.payment_date<=@payment_date2";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1), GridView1);
            }
            else if (DropDownList1.SelectedItem.Text != "All" && DropDownList2.SelectedItem.Text == "All")
            {
                SqlParameter[] sp1 =
                    {
                        new SqlParameter("@payment_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@payment_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                    };
                strnewrecord = strnewrecord + "select ROW_NUMBER() over (order by t1.id) as sl,t1.id,(case when t1.payment_mode=1 then 'Cash' when t1.payment_mode=2 then concat('MFS (',(case when t1.mfs_type=1 then 'Bkash' when t1.mfs_type=2 then 'Rocket' else 'Nagad' end),')') when t1.payment_mode=3 then concat('Card (',(case when t1.card_type=1 then 'Visa' when t1.card_type=2 then 'Master' when t1.card_type=3 then 'Nexus' else 'AmEx' end),')') when t1.payment_mode=4 then 'Cash On Delivery' else 'Cheque' end) as payment_mode,concat(t2.bank_name,' (',t2.account_no,')') as bank_info,t1.cheque_no,(case when t1.cheque_date is null then null else convert(varchar,t1.cheque_date,103) end) as cheque_date,t1.payment_amount,t1.discount_amount,(t1.payment_amount-t1.discount_amount) as total_amount,t1.customer_id,t1.status,'' as s_inv_no from customerpayments t1 left join bankaccounts t2 on t1.bank_id=t2.id where t1.payment_date>=@payment_date1 and t1.payment_date<=@payment_date2 and t1.branch_id=@branch_id";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1), GridView1);
            }
            else if (DropDownList1.SelectedItem.Text == "All" && DropDownList2.SelectedItem.Text != "All")
            {
                SqlParameter[] sp1 =
                    {
                        new SqlParameter("@payment_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@payment_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@customer_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                    };
                strnewrecord = strnewrecord + "select ROW_NUMBER() over (order by t1.id) as sl,t1.id,(case when t1.payment_mode=1 then 'Cash' when t1.payment_mode=2 then concat('MFS (',(case when t1.mfs_type=1 then 'Bkash' when t1.mfs_type=2 then 'Rocket' else 'Nagad' end),')') when t1.payment_mode=3 then concat('Card (',(case when t1.card_type=1 then 'Visa' when t1.card_type=2 then 'Master' when t1.card_type=3 then 'Nexus' else 'AmEx' end),')') when t1.payment_mode=4 then 'Cash On Delivery' else 'Cheque' end) as payment_mode,concat(t2.bank_name,' (',t2.account_no,')') as bank_info,t1.cheque_no,(case when t1.cheque_date is null then null else convert(varchar,t1.cheque_date,103) end) as cheque_date,t1.payment_amount,t1.discount_amount,(t1.payment_amount-t1.discount_amount) as total_amount,t1.customer_id,t1.status,'' as s_inv_no from customerpayments t1 left join bankaccounts t2 on t1.bank_id=t2.id where t1.payment_date>=@payment_date1 and t1.payment_date<=@payment_date2 and t1.customer_id=@customer_id";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1), GridView1);
            }
            else
            {
                SqlParameter[] sp1 =
                    {
                        new SqlParameter("@payment_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@payment_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        new SqlParameter("@customer_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                    };
                strnewrecord = strnewrecord + "select ROW_NUMBER() over (order by t1.id) as sl,t1.id,(case when t1.payment_mode=1 then 'Cash' when t1.payment_mode=2 then concat('MFS (',(case when t1.mfs_type=1 then 'Bkash' when t1.mfs_type=2 then 'Rocket' else 'Nagad' end),')') when t1.payment_mode=3 then concat('Card (',(case when t1.card_type=1 then 'Visa' when t1.card_type=2 then 'Master' when t1.card_type=3 then 'Nexus' else 'AmEx' end),')') when t1.payment_mode=4 then 'Cash On Delivery' else 'Cheque' end) as payment_mode,concat(t2.bank_name,' (',t2.account_no,')') as bank_info,t1.cheque_no,(case when t1.cheque_date is null then null else convert(varchar,t1.cheque_date,103) end) as cheque_date,t1.payment_amount,t1.discount_amount,(t1.payment_amount-t1.discount_amount) as total_amount,t1.customer_id,t1.status,'' as s_inv_no from customerpayments t1 left join bankaccounts t2 on t1.bank_id=t2.id where t1.payment_date>=@payment_date1 and t1.payment_date<=@payment_date2 and t1.branch_id=@branch_id and t1.customer_id=@customer_id";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1), GridView1);
            }
        }
        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 2].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 2].Visible = false;
                if (e.Row.Cells[e.Row.Cells.Count - 1].Text == "1")
                {
                    if (Request.Cookies["utype"].Value == "Super Admin" || Request.Cookies["utype"].Value == "Admin")
                    {
                        if (e.Row.Cells[e.Row.Cells.Count - 2].Text == "1")
                        {
                            LinkButton btnEdit = (LinkButton)e.Row.FindControl("btnEdit");
                            btnEdit.CssClass = "hide";
                        }
                    }
                    else
                    {
                        LinkButton btnEdit = (LinkButton)e.Row.FindControl("btnEdit");
                        LinkButton btnDelete = (LinkButton)e.Row.FindControl("btnDelete");
                        btnEdit.CssClass = "hide";
                        btnDelete.CssClass = "hide";
                    }
                }
                else
                {
                    if (Request.Cookies["utype"].Value == "Super Admin" || Request.Cookies["utype"].Value == "Admin")
                    {
                        if (e.Row.Cells[e.Row.Cells.Count - 2].Text == "1")
                        {
                            LinkButton btnEdit = (LinkButton)e.Row.FindControl("btnEdit");
                            btnEdit.CssClass = "hide";
                        }
                    }
                    else
                    {
                        LinkButton btnEdit = (LinkButton)e.Row.FindControl("btnEdit");
                        LinkButton btnDelete = (LinkButton)e.Row.FindControl("btnDelete");
                        btnEdit.CssClass = "hide";
                        btnDelete.CssClass = "hide";
                    }
                }
                total1 = total1 + double.Parse(e.Row.Cells[8].Text);
                total2 = total2 + double.Parse(e.Row.Cells[9].Text);
                total3 = total3 + double.Parse(e.Row.Cells[10].Text);

                DataTable countSale = dbConnection.GetDataTableWithoutParameter("select count(*) as count,sale_id from customerpaymentdetails where customerpayment_id='" + e.Row.Cells[2].Text + "' group by sale_id");
                string s_inv_no = "";
                for (int i = 0; i < int.Parse(countSale.Rows[0]["count"].ToString()); i++)
                {
                    s_inv_no = s_inv_no + dbConnection.GetColumnValWithoutParameter("select s_inv_no from sales where id='" + countSale.Rows[i]["sale_id"].ToString() + "'", "s_inv_no") + ",";
                }
                e.Row.Cells[3].Text = s_inv_no;
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 2].Visible = false;
                e.Row.Cells[7].Text = "Total: ";
                e.Row.Cells[8].Text = total1.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[9].Text = total2.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[10].Text = total3.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[7].CssClass = "text-right font-weight-bold";
                e.Row.Cells[8].CssClass = "text-right font-weight-bold";
                e.Row.Cells[9].CssClass = "text-right font-weight-bold";
                e.Row.Cells[10].CssClass = "text-right font-weight-bold";
            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["edit_customerreceive_id"] = GridView1.SelectedRow.Cells[2].Text;
            var alertScript = "window.open('CustomerReceivedEdit.aspx');";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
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
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            if (dbConnection.IsExistWithOutParameter("select id from journalposts where customerpayment_id='" + grdrow.Cells[0].Text + "' and status=1"))
            {
                var alertScript = "alert('You can not delete this invoice...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }
            int count = 0;
            string strconnection = dbConnection.strconnection;
            SqlConnection myConnection = new SqlConnection(strconnection);
            SqlTransaction transaction;
            myConnection.Open();
            transaction = myConnection.BeginTransaction();

            try
            {
                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from customerpayments where id=@id";
                SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@id", grdrow.Cells[2].Text);
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from customerpaymentdetails where customerpayment_id=@customerpayment_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@customerpayment_id", grdrow.Cells[2].Text);
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from journalposts where customerpayment_id=@customerpayment_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@customerpayment_id", grdrow.Cells[2].Text);
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from journalpostdetails where customerpayment_id=@customerpayment_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@customerpayment_id", grdrow.Cells[2].Text);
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
            Button2_Click(sender, e);
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            Print(Convert.ToInt64(grdrow.Cells[2].Text));
        }

        protected void btnPaymentDetails_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            SqlParameter[] sp3 =
            {
                new SqlParameter("@customerpayment_id", SqlDbType.BigInt) { Value = grdrow.Cells[2].Text },
            };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select ROW_NUMBER() over (order by t1.id) as 'Sl',t2.s_inv_no as 'Invoice No',FORMAT(t1.amount,'N2') as 'Amount' from customerpaymentdetails t1 join sales t2 on t1.sale_id=t2.id where t1.customerpayment_id=@customerpayment_id and t1.job_id is null", sp3), GridView2);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#SalePaymentModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }
        public void Print(long customerpayment_id)
        {
            string CompanyName = dbConnection.GetColumnValWithoutParameter("select name from companysetup", "name");

            strnewrecord = "";
            strnewrecord = "select t2.name as branch,t3.code,t3.name,t3.address,t3.cont_no,t1.id,convert(varchar,t1.payment_date,103) as payment_date,(case when t1.payment_mode=1 then 'Cash' else 'Cheque' end) as payment_mode,t1.payment_amount,t1.discount_amount from customerpayments t1 join branches t2 on t1.branch_id=t2.id join customers t3 on t1.customer_id=t3.id where t1.id='" + customerpayment_id + "'";

            DataSet myDadaSet = dbConnection.GetDataSetWithoutParameter(strnewrecord);
            string BranchName = myDadaSet.Tables[0].Rows[0]["branch"].ToString();

            string VendorCode = myDadaSet.Tables[0].Rows[0]["code"].ToString();
            string VendorName = myDadaSet.Tables[0].Rows[0]["name"].ToString();
            string VendorAddress = myDadaSet.Tables[0].Rows[0]["address"].ToString();
            string VendorContact = myDadaSet.Tables[0].Rows[0]["cont_no"].ToString();

            string PaymentNo = myDadaSet.Tables[0].Rows[0]["id"].ToString();
            string PaymentDate = myDadaSet.Tables[0].Rows[0]["payment_date"].ToString();
            string PaymentMode = myDadaSet.Tables[0].Rows[0]["payment_mode"].ToString();
            string PaymentAmount = myDadaSet.Tables[0].Rows[0]["payment_amount"].ToString();
            string DiscountAmount = myDadaSet.Tables[0].Rows[0]["discount_amount"].ToString();

            myDadaSet.Clear();
            myDadaSet.Dispose();

            strnewrecord = "";
            strnewrecord = "select cast(t2.job_id as varchar) as char1,convert(varchar,t2.bill_date,103) as char2,t1.amount as num1 from customerpaymentdetails t1 join sales t2 on t1.sale_id=t2.id where t1.customerpayment_id='" + customerpayment_id + "'";

            DataTable dt = dbConnection.GetDataTableWithoutParameter(strnewrecord);

            ReportDocument crystalReport1 = new ReportDocument();

            crystalReport1.Load(Server.MapPath("~/CrystalReports/ReceiveInvoice.rpt"));
            crystalReport1.DataDefinition.FormulaFields["CompanyName"].Text = "'" + CompanyName + "'";
            crystalReport1.DataDefinition.FormulaFields["BranchName"].Text = "'" + BranchName + "'";
            crystalReport1.DataDefinition.FormulaFields["VendorCode"].Text = "'" + VendorCode + "'";
            crystalReport1.DataDefinition.FormulaFields["VendorName"].Text = "'" + VendorName + "'";
            crystalReport1.DataDefinition.FormulaFields["VendorAddress"].Text = "'" + VendorAddress + "'";
            crystalReport1.DataDefinition.FormulaFields["VendorContact"].Text = "'" + VendorContact + "'";
            crystalReport1.DataDefinition.FormulaFields["PaymentNo"].Text = "'" + PaymentNo + "'";
            crystalReport1.DataDefinition.FormulaFields["PaymentDate"].Text = "'" + PaymentDate + "'";
            crystalReport1.DataDefinition.FormulaFields["PaymentMode"].Text = "'" + PaymentMode + "'";
            crystalReport1.DataDefinition.FormulaFields["PaymentAmount"].Text = "'" + PaymentAmount + "'";
            crystalReport1.DataDefinition.FormulaFields["DiscountAmount"].Text = "'" + DiscountAmount + "'";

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