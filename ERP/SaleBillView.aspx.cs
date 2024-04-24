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
    public partial class SaleBillView : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        public static int buttonclick = 0;
        double total1 = 0.00, total2 = 0.00, total3 = 0.00, total4 = 0.00, total5 = 0.00;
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
                        branchall.Visible = true;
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
                                new SqlParameter("@id", SqlDbType.NVarChar, 64) { Value = Request.Cookies["uid"].Value },
                            };
                            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithParameter("select t1.id,t1.name from branches t1 join users t2 on t1.id = t2.branch_id where t1.status=1 and t2.id=@id", sp147), DropDownList1, "name", "id");
                            branchall.Visible = false;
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
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,concat(cont_no,' (',name,')') as name from customers where status=1"), DropDownList2, "name", "id");

            DropDownList3.Items.Clear();
            DropDownList3.Items.Insert(0, new ListItem("All", "0"));
            DropDownList3.Items.Insert(1, new ListItem("Offline", "1"));
            DropDownList3.Items.Insert(2, new ListItem("Online", "2"));
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            GridView1.SelectedIndex = -1;
            GridView1.DataSource = null;
            GridView1.DataBind();

            strnewrecord = "";
            if (CheckBox1.Checked || DropDownList1.SelectedValue == "")
            {
                if (DropDownList2.SelectedValue == "")
                {
                    if (DropDownList3.SelectedValue == "0")
                    {
                        SqlParameter[] sp1_1 =
                        {
                            new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                            new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        };
                        strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,concat(t2.name,' -' ,t2.cont_no) as customer,t1.s_inv_no,convert(varchar,t1.bill_date,103) as bill_date,t1.bill_amount,t1.vat_amount,t1.cash_discount,t1.product_discount,t1.total_amount,t1.status from sales t1 join customers t2 on t1.customer_id=t2.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.job_id is null";
                        myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1_1), GridView1);
                    }
                    else
                    {
                        SqlParameter[] sp1_2 =
                        {
                            new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                            new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                            new SqlParameter("@sale_from", SqlDbType.Int) { Value = DropDownList3.SelectedValue },
                        };
                        strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,concat(t2.name,' -' ,t2.cont_no) as customer,t1.s_inv_no,convert(varchar,t1.bill_date,103) as bill_date,t1.bill_amount,t1.vat_amount,t1.cash_discount,t1.product_discount,t1.total_amount,t1.status from sales t1 join customers t2 on t1.customer_id=t2.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.sale_from=@sale_from and t1.job_id is null";
                        myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1_2), GridView1);
                    }
                }
                else
                {
                    if (DropDownList3.SelectedValue == "0")
                    {
                        SqlParameter[] sp2_2 =
                        {
                            new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                            new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                            new SqlParameter("@customer_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue }
                        };
                        strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,concat(t2.name,' -' ,t2.cont_no) as customer,t1.s_inv_no,convert(varchar,t1.bill_date,103) as bill_date,t1.bill_amount,t1.vat_amount,t1.cash_discount,t1.product_discount,t1.total_amount,t1.status from sales t1 join customers t2 on t1.customer_id=t2.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.customer_id=@customer_id and t1.job_id is null";
                        myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp2_2), GridView1);
                    }
                    else
                    {
                        SqlParameter[] sp2_2 =
                        {
                            new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                            new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                            new SqlParameter("@customer_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                            new SqlParameter("@sale_from", SqlDbType.Int) { Value = DropDownList3.SelectedValue },
                        };
                        strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,concat(t2.name,' -' ,t2.cont_no) as customer,t1.s_inv_no,convert(varchar,t1.bill_date,103) as bill_date,t1.bill_amount,t1.vat_amount,t1.cash_discount,t1.product_discount,t1.total_amount,t1.status from sales t1 join customers t2 on t1.customer_id=t2.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.customer_id=@customer_id and t1.sale_from=@sale_from and t1.job_id is null";
                        myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp2_2), GridView1);
                    }
                }
            }
            else
            {
                if (DropDownList2.SelectedValue == "")
                {
                    if (DropDownList3.SelectedValue == "0")
                    {
                        SqlParameter[] sp3 =
                        {
                            new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                            new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                            new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        };
                        strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,concat(t2.name,' -' ,t2.cont_no) as customer,t1.s_inv_no,convert(varchar,t1.bill_date,103) as bill_date,t1.bill_amount,t1.vat_amount,t1.cash_discount,t1.product_discount,t1.total_amount,t1.status from sales t1 join customers t2 on t1.customer_id=t2.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.branch_id=@branch_id and t1.job_id is null";
                        myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp3), GridView1);
                    }
                    else
                    {
                        SqlParameter[] sp3 =
                        {
                            new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                            new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                            new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                            new SqlParameter("@sale_from", SqlDbType.Int) { Value = DropDownList3.SelectedValue },
                        };
                        strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,concat(t2.name,' -' ,t2.cont_no) as customer,t1.s_inv_no,convert(varchar,t1.bill_date,103) as bill_date,t1.bill_amount,t1.vat_amount,t1.cash_discount,t1.product_discount,t1.total_amount,t1.status from sales t1 join customers t2 on t1.customer_id=t2.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.branch_id=@branch_id and t1.sale_from=@sale_from and t1.job_id is null";
                        myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp3), GridView1);
                    }
                }
                else
                {
                    if (DropDownList3.SelectedValue == "0")
                    {
                        SqlParameter[] sp4 =
                        {
                            new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                            new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                            new SqlParameter("@customer_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                            new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        };
                        strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,concat(t2.name,' -' ,t2.cont_no) as customer,t1.s_inv_no,convert(varchar,t1.bill_date,103) as bill_date,t1.bill_amount,t1.vat_amount,t1.cash_discount,t1.product_discount,t1.total_amount,t1.status from sales t1 join customers t2 on t1.customer_id=t2.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.customer_id=@customer_id and t1.branch_id=@branch_id and t1.job_id is null";
                        myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp4), GridView1);
                    }
                    else
                    {
                        SqlParameter[] sp4 =
                        {
                            new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                            new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                            new SqlParameter("@customer_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                            new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                            new SqlParameter("@sale_from", SqlDbType.Int) { Value = DropDownList3.SelectedValue },
                        };
                        strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,concat(t2.name,' -' ,t2.cont_no) as customer,t1.s_inv_no,convert(varchar,t1.bill_date,103) as bill_date,t1.bill_amount,t1.vat_amount,t1.cash_discount,t1.product_discount,t1.total_amount,t1.status from sales t1 join customers t2 on t1.customer_id=t2.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.customer_id=@customer_id and t1.branch_id=@branch_id and t1.sale_from=@sale_from and t1.job_id is null";
                        myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp4), GridView1);
                    }
                }
            }
            buttonclick = 1;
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
        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["edit_sale_bill_id"] = GridView1.SelectedRow.Cells[0].Text;
            var alertScript = "window.open('SaleBillEdit.aspx');";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
        }
        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                if (e.Row.Cells[e.Row.Cells.Count - 1].Text == "1")
                {
                    if (Request.Cookies["utype"].Value == "Super Admin" || Request.Cookies["utype"].Value == "Admin")
                    {

                    }
                    else
                    {
                        e.Row.Cells[1].Text = "";
                        LinkButton btnEdit = (LinkButton)e.Row.FindControl("btnEdit");
                        LinkButton btnDelete = (LinkButton)e.Row.FindControl("btnDelete");
                        btnEdit.CssClass = "hide";
                        btnDelete.CssClass = "hide";
                    }
                }
                total1 = total1 + double.Parse(e.Row.Cells[7].Text);
                total2 = total2 + double.Parse(e.Row.Cells[8].Text);
                total3 = total3 + double.Parse(e.Row.Cells[9].Text);
                total4 = total4 + double.Parse(e.Row.Cells[10].Text);
                total5 = total5 + double.Parse(e.Row.Cells[11].Text);
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;

                e.Row.Cells[6].Text = "Total: ";
                e.Row.Cells[7].Text = total1.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[8].Text = total2.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[9].Text = total3.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[10].Text = total4.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[11].Text = total5.ToString("N2", new CultureInfo("bn-BD"));

                e.Row.Cells[6].CssClass = "text-right font-weight-bold";

                e.Row.Cells[7].CssClass = "text-right font-weight-bold";
                e.Row.Cells[8].CssClass = "text-right font-weight-bold";
                e.Row.Cells[9].CssClass = "text-right font-weight-bold";
                e.Row.Cells[10].CssClass = "text-right font-weight-bold";
                e.Row.Cells[11].CssClass = "text-right font-weight-bold";
            }
        }
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            Print(Convert.ToInt64(grdrow.Cells[0].Text));
        }

        //Gridview Delete Link
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            if (dbConnection.IsExistWithOutParameter("select * from customerpaymentdetails where sale_id='" + grdrow.Cells[0].Text + "'"))
            {
                var alertScript = "alert('Customer already payment for this purchase!...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }
            if (dbConnection.IsExistWithOutParameter("select id from journalposts where sale_id='" + grdrow.Cells[0].Text + "' and status=1"))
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
                strnewrecord = strnewrecord + "delete from sales where id=@id";
                SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@id", grdrow.Cells[0].Text);
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from saledetails where sale_id=@sale_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@sale_id", grdrow.Cells[0].Text);
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from journalposts where sale_id=@sale_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@sale_id", grdrow.Cells[0].Text);
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from journalpostdetails where sale_id=@sale_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@sale_id", grdrow.Cells[0].Text);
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
            if (buttonclick == 1)
            {
                Button2_Click(sender, e);
            }
        }
        protected void btnProductList_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            SqlParameter[] sp3 =
            {
                new SqlParameter("@sale_id", SqlDbType.BigInt) { Value = grdrow.Cells[0].Text },
            };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select ROW_NUMBER() over (order by t1.id) as 'Sl',t2.part_no as 'Part No',t2.part_name as 'Name'," +
                "t1.quantity as 'Quantity',FORMAT(t1.rate,'N2') as 'Price'," +
                "FORMAT((t1.rate*t1.quantity),'N2') as 'Total Price' from saledetails t1 join products t2 on t1.product_id=t2.id where t1.sale_id=@sale_id", sp3), GridView2);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#SaleProductModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }
        public void Print(long sale_id)
        {
            DataTable dtZahid = dbConnection.GetDataTableWithoutParameter("select name,address,contact_no,vat_reg_no,license_no,website,email,note1 from companysetup");

            strnewrecord = "";
            strnewrecord = "select t2.id as customer_id,t1.id as sale_id,t2.cont_no,t2.name as customer_name,t2.address,t2.email_id,t1.s_inv_no," +
                "convert(varchar,t1.bill_date,103) as bill_date,t4.name as sr_name,t4.contact_no as sr_contact_no,t5.name as branch_name," +
                "t1.bill_amount,t1.cash_discount,t1.product_discount,t1.coupon_amount,(t1.bill_amount - (t1.cash_discount + t1.product_discount + t1.coupon_amount)) as net_amount," +
                "t1.vat_amount,(t1.total_amount+t1.transport_cost) as total_amount,(t1.receive_amount + transport_cost) as receive_amount,t1.change_amount,(t1.total_amount-t1.net_receive) as due_amount,t1.net_receive,t1.transport_cost from sales t1 join customers t2 on t1.customer_id=t2.id left join sr t4 on t1.sr_id=t4.id join branches t5 on t1.branch_id=t5.id where t1.id='" + sale_id + "'";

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

            string GrossAmount = myDadaSet.Tables[0].Rows[0]["bill_amount"].ToString();
            string CashDiscount = myDadaSet.Tables[0].Rows[0]["cash_discount"].ToString();
            string ProductDiscount = myDadaSet.Tables[0].Rows[0]["product_discount"].ToString();
            string CouponAmount = myDadaSet.Tables[0].Rows[0]["coupon_amount"].ToString();
            string NetAmount = myDadaSet.Tables[0].Rows[0]["net_amount"].ToString();
            string VATAmount = myDadaSet.Tables[0].Rows[0]["vat_amount"].ToString();
            string TransportCost = myDadaSet.Tables[0].Rows[0]["transport_cost"].ToString();
            string GrandTotal = myDadaSet.Tables[0].Rows[0]["total_amount"].ToString();
            string PaidAmount = myDadaSet.Tables[0].Rows[0]["receive_amount"].ToString();
            string ChangeAmount = myDadaSet.Tables[0].Rows[0]["change_amount"].ToString();
            string NetReceived = myDadaSet.Tables[0].Rows[0]["net_receive"].ToString();
            string DueAmount = myDadaSet.Tables[0].Rows[0]["due_amount"].ToString();

            string SaleAmount = dbConnection.GetColumnValWithoutParameter("select sum(total_amount) as total_amount from sales where customer_id='" + myDadaSet.Tables[0].Rows[0]["customer_id"].ToString() + "' and id<" + myDadaSet.Tables[0].Rows[0]["sale_id"].ToString() + "", "total_amount");
            string ReceivedAmount = dbConnection.GetColumnValWithoutParameter("select sum(t1.amount) as amount from customerpaymentdetails t1 join customerpayments t2 on t1.customerpayment_id=t2.id where t1.sale_id<" + myDadaSet.Tables[0].Rows[0]["sale_id"].ToString() + " and t1.status=1 and t2.customer_id='" + myDadaSet.Tables[0].Rows[0]["customer_id"].ToString() + "'", "amount");

            if (SaleAmount == "")
            {
                SaleAmount = "0";
            }
            if (ReceivedAmount == "")
            {
                ReceivedAmount = "0";
            }

            string PreviousDue = (double.Parse(SaleAmount) - double.Parse(ReceivedAmount)).ToString();

            string TotalDue = (double.Parse(PreviousDue) + double.Parse(DueAmount)).ToString();

            AmountInWords amountInWords = new AmountInWords();
            string AmountInWords = amountInWords.DecimalToWords(Convert.ToDecimal(NetReceived));

            myDadaSet.Clear();
            myDadaSet.Dispose();

            //strnewrecord = "";
            //strnewrecord = "select concat(t2.part_name,' ',t2.short_description) as char1,t1.quantity as num3,t1.rate as num1,(t1.quantity*t1.rate) as num2 from saledetails t1 join products t2 on t1.product_id=t2.id where t1.sale_id='" + sale_id + "'";
            strnewrecord = "";
            strnewrecord = "select concat(t2.part_name,' ',t2.short_description) as char1,t1.quantity as num3,t1.rate as num1,(t1.quantity*t1.rate) as num2,'Office Copy' as char2 from saledetails t1 join products t2 on t1.product_id=t2.id where t1.sale_id='" + sale_id + "' union all ";
            strnewrecord = strnewrecord + "select concat(t2.part_name,' ',t2.short_description) as char1,t1.quantity as num3,t1.rate as num1,(t1.quantity*t1.rate) as num2,'Customer Copy' as char2 from saledetails t1 join products t2 on t1.product_id=t2.id where t1.sale_id='" + sale_id + "'";

            DataTable dt = dbConnection.GetDataTableWithoutParameter(strnewrecord);

            ReportDocument crystalReport1 = new ReportDocument();

            if (double.Parse(CashDiscount) > 0 && double.Parse(TransportCost) > 0)
            {
                crystalReport1.Load(Server.MapPath("~/CrystalReports/SaleInvoice.rpt"));
            }
            else if (double.Parse(CashDiscount) > 0)
            {
                crystalReport1.Load(Server.MapPath("~/CrystalReports/SaleInvoiceCash.rpt"));
            }
            else if (double.Parse(TransportCost) > 0)
            {
                crystalReport1.Load(Server.MapPath("~/CrystalReports/SaleInvoiceTC.rpt"));
            }
            else
            {
                crystalReport1.Load(Server.MapPath("~/CrystalReports/SaleInvoiceNone.rpt"));
            }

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

            crystalReport1.DataDefinition.FormulaFields["GrossAmount"].Text = "" + GrossAmount + "";
            crystalReport1.DataDefinition.FormulaFields["CashDiscount"].Text = "" + CashDiscount + "";
            crystalReport1.DataDefinition.FormulaFields["ProductDiscount"].Text = "" + ProductDiscount + "";
            crystalReport1.DataDefinition.FormulaFields["CouponAmount"].Text = "" + CouponAmount + "";
            crystalReport1.DataDefinition.FormulaFields["NetAmount"].Text = "" + NetAmount + "";
            crystalReport1.DataDefinition.FormulaFields["VATAmount"].Text = "" + VATAmount + "";
            crystalReport1.DataDefinition.FormulaFields["TransportCost"].Text = "" + TransportCost + "";
            crystalReport1.DataDefinition.FormulaFields["GrandTotal"].Text = "" + GrandTotal + "";
            crystalReport1.DataDefinition.FormulaFields["PaidAmount"].Text = "" + PaidAmount + "";
            crystalReport1.DataDefinition.FormulaFields["ChangeAmount"].Text = "" + ChangeAmount + "";
            crystalReport1.DataDefinition.FormulaFields["NetReceived"].Text = "" + NetReceived + "";
            crystalReport1.DataDefinition.FormulaFields["DueAmount"].Text = "" + DueAmount + "";

            crystalReport1.DataDefinition.FormulaFields["PreviousDue"].Text = "" + PreviousDue + "";
            crystalReport1.DataDefinition.FormulaFields["CurrentDue"].Text = "" + DueAmount + "";
            crystalReport1.DataDefinition.FormulaFields["TotalDue"].Text = "" + TotalDue + "";
            crystalReport1.DataDefinition.FormulaFields["AmountInWords"].Text = "'In Words: " + AmountInWords + " Taka Only'";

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