using DAL;
using ERP.App_Code;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class ReceivedChequeManagement : System.Web.UI.Page
    {
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        string strnewrecord = "";
        double total1 = 0D;
        double total2 = 0D;
        double total3 = 0D;
        static readonly string debitDiscountOnSale = "3-03-004";
        static readonly string creditAccountReveivable = "1-06-002-001";
        static readonly long vchtype = 1;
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
                        //DropDownList1.Items.FindByText("--Select--").Text = "All";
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
                        if (dbConnection.IsExistWithParameter("select * from userpermissions where user_id=@user_id and nurl=@nurl", sp))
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
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,(cont_no + '(' + name + ')') as name from customers where status=1"), DropDownList2, "name", "id");

            DropDownList3.Items.Clear();
            DropDownList3.Items.Insert(0, new ListItem("Floating", "2"));
            DropDownList3.Items.Insert(1, new ListItem("Confirmed", "1"));
            DropDownList3.Items.Insert(2, new ListItem("Bounced", "3"));
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            GridView1.SelectedIndex = -1;
            GridView1.DataSource = null;
            GridView1.DataBind();
            if (DropDownList1.SelectedValue == "")
            {
                var alertScript = "alert('Select Branch!...')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }
            strnewrecord = "";
            if (DropDownList2.SelectedItem.Text == "All")
            {
                SqlParameter[] sp1 =
                    {
                        new SqlParameter("@payment_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@payment_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        new SqlParameter("@payment_status", SqlDbType.Int) { Value = DropDownList3.SelectedValue },
                    };
                strnewrecord = strnewrecord + "select (case when t1.payment_status=1 then 'Confirmed' when t1.payment_status=2 then 'Float' else 'Bounced' end) as payment_status,t1.id, iif(t1.payment_mode=1,'Cash','Cheque') as payment_mode,concat(t2.bank_name,' (',t2.account_no,')') as bank_info,t1.cheque_no,(case when t1.cheque_date is null then null else convert(varchar,t1.cheque_date,103) end) as cheque_date,t1.payment_amount,t1.discount_amount,(t1.payment_amount-t1.discount_amount) as total_amount,t1.status,t2.accno from customerpayments t1 left join bankaccounts t2 on t1.bank_id=t2.id where t1.payment_date>=@payment_date1 and t1.payment_date<=@payment_date2 and t1.branch_id=@branch_id and payment_mode='5' and payment_status=@payment_status";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1), GridView1);
                DropDownList1.Enabled = false;
            }
            else
            {
                SqlParameter[] sp1 =
                    {
                        new SqlParameter("@payment_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@payment_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        new SqlParameter("@customer_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                        new SqlParameter("@payment_status", SqlDbType.Int) { Value = DropDownList3.SelectedValue },
                    };
                strnewrecord = strnewrecord + "select (case when t1.payment_status=1 then 'Confirmed' when t1.payment_status=2 then 'Float' else 'Bounced' end) as payment_status,t1.id, iif(t1.payment_mode=1,'Cash','Cheque') as payment_mode,concat(t2.bank_name,' (',t2.account_no,')') as bank_info,t1.cheque_no,(case when t1.cheque_date is null then null else convert(varchar,t1.cheque_date,103) end) as cheque_date,t1.payment_amount,t1.discount_amount,(t1.payment_amount-t1.discount_amount) as total_amount,t1.status,t2.accno from customerpayments t1 left join bankaccounts t2 on t1.bank_id=t2.id where t1.payment_date>=@payment_date1 and t1.payment_date<=@payment_date2 and t1.branch_id=@branch_id and t1.customer_id=@customer_id and payment_mode='5' and payment_status=@payment_status";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1), GridView1);
                DropDownList1.Enabled = false;
            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 2].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chk1 = (CheckBox)e.Row.FindControl("CheckBox12");
                CheckBox chk2 = (CheckBox)e.Row.FindControl("CheckBox14");
                CheckBox chk3 = (CheckBox)e.Row.FindControl("CheckBox16");

                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 2].Visible = false;
                if (e.Row.Cells[e.Row.Cells.Count - 2].Text == "1")
                {
                    if (Request.Cookies["utype"].Value == "Super Admin" || Request.Cookies["utype"].Value == "Admin")
                    {
                        if (e.Row.Cells[0].Text == "Float")
                        {
                            e.Row.Cells[0].BackColor = Color.Yellow;
                            e.Row.Cells[0].ForeColor = Color.Black;
                        }
                        if (e.Row.Cells[0].Text == "Confirmed")
                        {
                            e.Row.Cells[0].BackColor = Color.Green;
                            e.Row.Cells[0].ForeColor = Color.White;
                        }
                        if (e.Row.Cells[0].Text == "Bounced")
                        {
                            e.Row.Cells[0].BackColor = Color.Red;
                            e.Row.Cells[0].ForeColor = Color.White;
                        }
                    }
                    else
                    {
                        if (e.Row.Cells[0].Text == "Float")
                        {
                            chk1.Enabled = false;
                            e.Row.Cells[0].BackColor = Color.Yellow;
                            e.Row.Cells[0].ForeColor = Color.Black;
                        }
                        if (e.Row.Cells[0].Text == "Confirmed")
                        {
                            chk2.Enabled = false;
                            e.Row.Cells[2].BackColor = Color.Green;
                            e.Row.Cells[2].ForeColor = Color.White;
                        }
                        if (e.Row.Cells[0].Text == "Bounced")
                        {
                            chk3.Enabled = false;
                            e.Row.Cells[3].BackColor = Color.Red;
                            e.Row.Cells[3].ForeColor = Color.White;
                        }
                    }
                }
                else
                {
                    if (e.Row.Cells[0].Text == "Float")
                    {
                        e.Row.Cells[0].BackColor = Color.Yellow;
                        e.Row.Cells[0].ForeColor = Color.Black;
                    }
                    if (e.Row.Cells[0].Text == "Confirmed")
                    {
                        e.Row.Cells[0].BackColor = Color.Green;
                        e.Row.Cells[0].ForeColor = Color.White;
                    }
                    if (e.Row.Cells[0].Text == "Bounced")
                    {
                        e.Row.Cells[0].BackColor = Color.Red;
                        e.Row.Cells[0].ForeColor = Color.White;
                    }
                }
                total1 = total1 + double.Parse(e.Row.Cells[9].Text);
                total2 = total2 + double.Parse(e.Row.Cells[10].Text);
                total3 = total3 + double.Parse(e.Row.Cells[11].Text);
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 2].Visible = false;

                e.Row.Cells[8].Text = "Total: ";
                e.Row.Cells[9].Text = total1.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[10].Text = total2.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[11].Text = total3.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[8].CssClass = "text-right font-weight-bold";
                e.Row.Cells[9].CssClass = "text-right font-weight-bold";
                e.Row.Cells[10].CssClass = "text-right font-weight-bold";
                e.Row.Cells[11].CssClass = "text-right font-weight-bold";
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

        protected void btnPaymentDetails_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            SqlParameter[] sp3 =
            {
                new SqlParameter("@customerpayment_id", SqlDbType.BigInt) { Value = grdrow.Cells[4].Text },
            };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select ROW_NUMBER() over (order by t1.id) as 'Sl',t2.s_inv_no as 'Invoice No',FORMAT(t1.amount,'N2') as 'Amount' from customerpaymentdetails t1 join sales t2 on t1.sale_id=t2.id where t1.customerpayment_id=@customerpayment_id", sp3), GridView2);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#SalePaymentModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }
        //Submit Button
        protected void Button3_Click(object sender, EventArgs e)
        {
            SqlParameter[] sp113 =
            {
                new SqlParameter("fin_date", SqlDbType.Date) {Value=Convert.ToDateTime(myBaseClass.getdate(TextBox3.Text))},
            };
            var finyearId = dbConnection.GetColumnVal("select id from businessyear where @fin_date>=from_date and @fin_date<=to_date", "id", sp113);
            if (finyearId.ToString() == "")
            {
                var alertScript = "alert('Bill Date must be in business year!...')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }
            int count = 0;

            //Jouranl Entry

            long journalpost_id = 0;

            if (GridView1.Rows.Count > 0)
            {
                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    string vchno = "";
                    SqlParameter[] sp21 =
                    {
                        new SqlParameter("customerpayment_id", SqlDbType.BigInt) {Value=GridView1.Rows[i].Cells[4].Text},
                    };
                    string vchno1 = dbConnection.GetColumnVal("select vchno as vchno from journalposts where customerpayment_id=@customerpayment_id", "vchno", sp21);
                    if (vchno1 == "")
                    {
                        SqlParameter[] sp112 =
                        {
                            new SqlParameter("fyear_id", SqlDbType.BigInt) {Value=finyearId},
                            new SqlParameter("branch_id", SqlDbType.BigInt) {Value=DropDownList1.SelectedValue},
                        };
                        vchno = dbConnection.GetColumnVal("select max(vchno) as vchno from journalposts where fyear_id=@fyear_id and branch_id=@branch_id", "vchno", sp112);
                        if (vchno == "")
                        {
                            if (DropDownList2.SelectedValue.Length > 1)
                            {
                                vchno = Convert.ToDateTime(myBaseClass.getdate(TextBox3.Text)).ToString("yy") + "0" + DropDownList1.SelectedValue + "00001";
                            }
                            else if (DropDownList2.SelectedValue.Length > 2)
                            {
                                vchno = Convert.ToDateTime(myBaseClass.getdate(TextBox3.Text)).ToString("yy") + DropDownList1.SelectedValue + "00001";
                            }
                            else
                            {
                                vchno = Convert.ToDateTime(myBaseClass.getdate(TextBox3.Text)).ToString("yy") + "00" + DropDownList1.SelectedValue + "00001";
                            }
                        }
                        else
                        {
                            vchno = (Int64.Parse(vchno) + 1).ToString();
                        }
                    }
                    else
                    {
                        vchno = vchno1;
                    }
                    string strconnection = dbConnection.strconnection;
                    SqlConnection myConnection = new SqlConnection(strconnection);
                    SqlTransaction transaction;
                    myConnection.Open();
                    transaction = myConnection.BeginTransaction();
                    try
                    {
                        CheckBox chk1 = (CheckBox)GridView1.Rows[i].FindControl("CheckBox12");
                        CheckBox chk2 = (CheckBox)GridView1.Rows[i].FindControl("CheckBox14");
                        CheckBox chk3 = (CheckBox)GridView1.Rows[i].FindControl("CheckBox16");

                        if (vchno1 != "")
                        {
                            strnewrecord = "";
                            strnewrecord = strnewrecord + "delete from journalposts where customerpayment_id=@customerpayment_id";
                            SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@customerpayment_id", GridView1.Rows[i].Cells[4].Text);
                            myCommand.ExecuteNonQuery();

                            strnewrecord = "";
                            strnewrecord = strnewrecord + "delete from journalpostdetails where customerpayment_id=@customerpayment_id";
                            myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@customerpayment_id", GridView1.Rows[i].Cells[4].Text);
                            myCommand.ExecuteNonQuery();
                        }

                        if (chk1.Checked)
                        {
                            strnewrecord = "";
                            strnewrecord = "update customerpayments set c_action=@c_action,c_action_date=@c_action_date,payment_status=@payment_status where id=@id";
                            SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@c_action", "1");
                            myCommand.Parameters.AddWithValue("@c_action_date", myBaseClass.getdate(TextBox3.Text));
                            myCommand.Parameters.AddWithValue("@payment_status", "2");
                            myCommand.Parameters.AddWithValue("@id", GridView1.Rows[i].Cells[4].Text);
                            myCommand.ExecuteNonQuery();
                            strnewrecord = "";
                            strnewrecord = "update customerpaymentdetails set status=@status where customerpayment_id=@customerpayment_id";
                            myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@status", "2");
                            myCommand.Parameters.AddWithValue("@customerpayment_id", GridView1.Rows[i].Cells[4].Text);
                            myCommand.ExecuteNonQuery();
                        }
                        if (chk3.Checked)
                        {
                            strnewrecord = "";
                            strnewrecord = "update customerpayments set c_action=@c_action,c_action_date=@c_action_date,payment_status=@payment_status where id=@id";
                            SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@c_action", "1");
                            myCommand.Parameters.AddWithValue("@c_action_date", myBaseClass.getdate(TextBox3.Text));
                            myCommand.Parameters.AddWithValue("@payment_status", "3");
                            myCommand.Parameters.AddWithValue("@id", GridView1.Rows[i].Cells[4].Text);
                            myCommand.ExecuteNonQuery();
                            strnewrecord = "";
                            strnewrecord = "update customerpaymentdetails set status=@status where customerpayment_id=@customerpayment_id";
                            myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@status", "3");
                            myCommand.Parameters.AddWithValue("@customerpayment_id", GridView1.Rows[i].Cells[4].Text);
                            myCommand.ExecuteNonQuery();
                        }
                        if (chk2.Checked)
                        {
                            string debitBank = GridView1.Rows[i].Cells[GridView1.Rows[i].Cells.Count - 1].Text;
                            strnewrecord = "";
                            strnewrecord = "update customerpayments set c_action=@c_action,c_action_date=@c_action_date,payment_status=@payment_status where id=@id";
                            SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@c_action", "1");
                            myCommand.Parameters.AddWithValue("@c_action_date", myBaseClass.getdate(TextBox3.Text));
                            myCommand.Parameters.AddWithValue("@payment_status", "1");
                            myCommand.Parameters.AddWithValue("@id", GridView1.Rows[i].Cells[4].Text);
                            myCommand.ExecuteNonQuery();
                            strnewrecord = "";
                            strnewrecord = "update customerpaymentdetails set status=@status where customerpayment_id=@customerpayment_id";
                            myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@status", "1");
                            myCommand.Parameters.AddWithValue("@customerpayment_id", GridView1.Rows[i].Cells[4].Text);
                            myCommand.ExecuteNonQuery();
                            //Jounal Entry

                            strnewrecord = "";
                            strnewrecord = @"insert into journalposts (fyear_id,branch_id,vchno,vchdate,vchtype_id,debit,credit,fromwhere,customerpayment_id,user_id) 
                                values (@fyear_id,@branch_id,@vchno,@vchdate,@vchtype_id,@debit,@credit,@fromwhere,@customerpayment_id,@user_id);SELECT CAST(scope_identity() AS bigint)";
                            myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@fyear_id", finyearId);
                            myCommand.Parameters.AddWithValue("@branch_id", DropDownList1.SelectedValue);
                            myCommand.Parameters.AddWithValue("@vchno", vchno);
                            myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox3.Text));
                            myCommand.Parameters.AddWithValue("@vchtype_id", vchtype);
                            myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(GridView1.Rows[i].Cells[9].Text));
                            myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(GridView1.Rows[i].Cells[9].Text));
                            myCommand.Parameters.AddWithValue("@fromwhere", "4");
                            myCommand.Parameters.AddWithValue("@customerpayment_id", GridView1.Rows[i].Cells[4].Text);
                            myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                            journalpost_id = (long)myCommand.ExecuteScalar();

                            List<string> _list = new List<string>();
                            _list.Clear();
                            if (BaseClass.NumericHelper.Val(GridView1.Rows[i].Cells[10].Text) > 0)
                            {
                                _list.Add(debitBank);
                                _list.Add(debitDiscountOnSale);
                                _list.Add(creditAccountReveivable);
                            }
                            else
                            {
                                _list.Add(debitBank);
                                _list.Add(creditAccountReveivable);
                            }
                            int loop = 0;
                            foreach (var item in _list)
                            {
                                loop = loop + 1;

                                string ditype = dbConnection.GetColumnValWithoutParameter("select ditype from chartofaccounts where accno=" + item + "", "ditype");
                                string whereto = dbConnection.GetColumnValWithoutParameter("select whereto from chartofaccounts where accno=" + item + "", "whereto");
                                string accId = dbConnection.GetColumnValWithoutParameter("select id from chartofaccounts where accno='" + item + "'", "id");

                                strnewrecord = "";
                                strnewrecord = @"insert into journalpostdetails (fyear_id,branch_id,journalpost_id,chartofaccount_id,vchno,vchdate,vchtype_id,debit,credit,ditype,whereto,fromwhere,customerpayment_id) 
                                values (@fyear_id,@branch_id,@journalpost_id,@chartofaccount_id,@vchno,@vchdate,@vchtype_id,@debit,@credit,@ditype,@whereto,@fromwhere,@customerpayment_id)";
                                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                                myCommand.Parameters.AddWithValue("@fyear_id", finyearId);
                                myCommand.Parameters.AddWithValue("@branch_id", DropDownList1.SelectedValue);
                                myCommand.Parameters.AddWithValue("@journalpost_id", journalpost_id);
                                myCommand.Parameters.AddWithValue("@chartofaccount_id", accId);
                                myCommand.Parameters.AddWithValue("@vchno", vchno);
                                myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox3.Text));
                                myCommand.Parameters.AddWithValue("@vchtype_id", vchtype);
                                if (_list.Count > 2)
                                {
                                    if (loop == 1)
                                    {
                                        myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(GridView1.Rows[i].Cells[11].Text));
                                        myCommand.Parameters.AddWithValue("@credit", 0);
                                    }
                                    else if (loop == 2)
                                    {
                                        myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(GridView1.Rows[i].Cells[10].Text));
                                        myCommand.Parameters.AddWithValue("@credit", 0);
                                    }
                                    else
                                    {
                                        myCommand.Parameters.AddWithValue("@debit", 0);
                                        myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(GridView1.Rows[i].Cells[9].Text));
                                    }
                                }
                                else
                                {
                                    if (loop == 1)
                                    {
                                        myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(GridView1.Rows[i].Cells[11].Text));
                                        myCommand.Parameters.AddWithValue("@credit", 0);
                                    }
                                    else
                                    {
                                        myCommand.Parameters.AddWithValue("@debit", 0);
                                        myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(GridView1.Rows[i].Cells[9].Text));
                                    }
                                }
                                myCommand.Parameters.AddWithValue("@ditype", ditype);
                                myCommand.Parameters.AddWithValue("@whereto", whereto);
                                myCommand.Parameters.AddWithValue("@fromwhere", "4");
                                myCommand.Parameters.AddWithValue("@customerpayment_id", GridView1.Rows[i].Cells[4].Text);
                                myCommand.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        myConnection.Close();

                        count = 1;
                    }
                    catch (SqlException sqlError)
                    {
                        transaction.Rollback();
                        myConnection.Close();
                        string alertScript = sqlError.Message;
                        ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                    }
                }
                if (count > 0)
                {
                    var alertScript = "alert('Updated Successfully...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    Button2_Click(sender, e);
                }

            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            DropDownList1.Enabled = true;
            GridView1.DataSource = null;
            GridView1.DataBind();
        }
    }
}