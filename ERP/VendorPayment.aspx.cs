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
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class VendorPayment : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        public static int buttonclick = 0;
        double total1 = 0, total2 = 0;
        static readonly string debitAccountsPaybale = "2-02-003-001";
        static readonly string debitDiscountIncomeFromVendor = "4-01-001-002";
        static readonly string creditCashInHand = "1-06-005-002";
        static readonly long vchtype = 2;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Button1.Visible)
            {
                Button1.Visible = false;
                hide.Visible = false;
                Button5.Visible = false;
                if (Request.Cookies["uid"] == null)
                {
                    Response.Redirect("login.aspx");
                }
                else
                {
                    if (Request.Cookies["utype"].Value == "Super Admin" || Request.Cookies["utype"].Value == "Admin")
                    {
                        GetData();
                        myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from branches where status=1"), DropDownList4, "name", "id");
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
                                new SqlParameter("@id", SqlDbType.NVarChar, 64) { Value = Request.Cookies["uid"].Value },
                            };
                            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithParameter("select t1.id,t1.name from branches t1 join users t2 on t1.id = t2.branch_id where t1.status=1 and t2.id=@id", sp147), DropDownList4, "name", "id");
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
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,(name + '(' + code + ')') as name from vendors where status=1"), DropDownList1, "name", "id");
            DropDownList2.Items.Clear();
            DropDownList2.Items.Insert(0, new ListItem("Cash", "1"));
            DropDownList2.Items.Insert(1, new ListItem("MFS", "2"));
            DropDownList2.Items.Insert(2, new ListItem("Card", "3"));
            DropDownList2.Items.Insert(3, new ListItem("Cash on Delivery", "4"));
            DropDownList2.Items.Insert(4, new ListItem("Cheque", "5"));

            DropDownList8.Items.Clear();
            DropDownList8.Items.Insert(0, new ListItem("Bkash", "1"));
            DropDownList8.Items.Insert(1, new ListItem("Rocket", "2"));
            DropDownList8.Items.Insert(2, new ListItem("Nagad", "3"));

            DropDownList9.Items.Clear();
            DropDownList9.Items.Insert(0, new ListItem("Visa", "1"));
            DropDownList9.Items.Insert(1, new ListItem("Master", "2"));
            DropDownList9.Items.Insert(2, new ListItem("Nexus", "3"));
            DropDownList9.Items.Insert(3, new ListItem("AmEx", "4"));
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,(bank_name + '(' + account_no + ')') as name from bankaccounts where status=1"), DropDownList3, "name", "id");
            DropDownList3.SelectedIndex = 0;

            ChequeHide1.Visible = false;
            ChequeHide2.Visible = false;
            ChequeHide3.Visible = false;
            MFSHide.Visible = false;
            CardHide.Visible = false;

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            GridView1.DataSource = null;
            GridView1.DataBind();
            strnewrecord = "";
            SqlParameter[] sp1 =
            {
                new SqlParameter("@id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
            };
            strnewrecord = "select t1.id,t1.code,t1.name,t1.address,t1.cont_no,t1.cont_person," +
                "(case when (select sum(t2.gross_amount) from purchases t2 where t2.vendor_id=t1.id) is null then 0 else (select sum(t2.gross_amount) from purchases t2 where t2.vendor_id=t1.id) end) as net_amount," +
                "(case when (select sum(t3.payment_amount) from vendorpayments t3 where t3.vendor_id=t1.id and t3.payment_status=1) is null then 0 else (select sum(t3.payment_amount) from vendorpayments t3 where t3.vendor_id=t1.id and t3.payment_status=1) end) as confirmed_payment," +
                "(case when (select sum(t3.payment_amount) from vendorpayments t3 where t3.vendor_id=t1.id and t3.payment_status=2) is null then 0 else (select sum(t3.payment_amount) from vendorpayments t3 where t3.vendor_id=t1.id and t3.payment_status=2) end) as float_payment," +
                "(case when (select sum(t3.payment_amount) from vendorpayments t3 where t3.vendor_id=t1.id and t3.payment_status=3) is null then 0 else (select sum(t3.payment_amount) from vendorpayments t3 where t3.vendor_id=t1.id and t3.payment_status=3) end) as bounced_payment," +
                "'' as due_payment from vendors t1 where t1.id=@id";
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1), GridView1);

            SqlParameter[] sp2 =
            {
                new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                new SqlParameter("@vendor_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
            };
            strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t1.p_inv_no,concat(t2.name,' -' ,t2.cont_no) as vendor,t1.bill_no,convert(varchar,t1.bill_date,103) as bill_date,convert(varchar,t1.grn_date,103) as grn_date,t1.gross_amount,(t1.gross_amount-(case when (select sum(t3.amount) from vendorpaymentdetails t3 where t3.purchase_id=t1.id and t3.status<>3) is null then 0 else (select sum(t3.amount) from vendorpaymentdetails t3 where t3.purchase_id=t1.id and t3.status<>3) end)) as due_amount from purchases t1 join vendors t2 on t1.vendor_id=t2.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.vendor_id=@vendor_id and (t1.gross_amount-(case when (select sum(t3.amount) from vendorpaymentdetails t3 where t3.purchase_id=t1.id and t3.status<>3) is null then 0 else (select sum(t3.amount) from vendorpaymentdetails t3 where t3.purchase_id=t1.id and t3.status<>3) end))>0";
            //Response.Write(strnewrecord);
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp2), GridView2);

            if (GridView2.Rows.Count > 0)
            {
                hide.Visible = true;
                Button5.Visible = true;
            }

            buttonclick = 1;
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            GridView1.DataSource = null;
            GridView1.DataBind();
            strnewrecord = "";
            SqlParameter[] sp1 =
            {
                new SqlParameter("@id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
            };
            strnewrecord = "select t1.id,t1.code,t1.name,t1.address,t1.cont_no,t1.cont_person," +
                "(case when (select sum(t2.gross_amount) from purchases t2 where t2.vendor_id=t1.id) is null then 0 else (select sum(t2.gross_amount) from purchases t2 where t2.vendor_id=t1.id) end) as net_amount," +
                "(case when (select sum(t3.payment_amount) from vendorpayments t3 where t3.vendor_id=t1.id and t3.payment_status=1) is null then 0 else (select sum(t3.payment_amount) from vendorpayments t3 where t3.vendor_id=t1.id and t3.payment_status=1) end) as confirmed_payment," +
                "(case when (select sum(t3.payment_amount) from vendorpayments t3 where t3.vendor_id=t1.id and t3.payment_status=2) is null then 0 else (select sum(t3.payment_amount) from vendorpayments t3 where t3.vendor_id=t1.id and t3.payment_status=2) end) as float_payment," +
                "(case when (select sum(t3.payment_amount) from vendorpayments t3 where t3.vendor_id=t1.id and t3.payment_status=3) is null then 0 else (select sum(t3.payment_amount) from vendorpayments t3 where t3.vendor_id=t1.id and t3.payment_status=3) end) as bounced_payment," +
                "'' as due_payment from vendors t1 where t1.id=@id";
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1), GridView1);

            SqlParameter[] sp2 =
            {
                new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                new SqlParameter("@vendor_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
            };
            strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t1.p_inv_no,concat(t2.name,' -' ,t2.cont_no) as vendor,t1.bill_no,convert(varchar,t1.bill_date,103) as bill_date,convert(varchar,t1.grn_date,103) as grn_date,t1.gross_amount,(t1.gross_amount-(case when (select sum(t3.amount) from vendorpaymentdetails t3 where t3.purchase_id=t1.id and t3.status<>3) is null then 0 else (select sum(t3.amount) from vendorpaymentdetails t3 where t3.purchase_id=t1.id and t3.status<>3) end)) as due_amount from purchases t1 join vendors t2 on t1.vendor_id=t2.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.vendor_id=@vendor_id and (t1.gross_amount-(case when (select sum(t3.amount) from vendorpaymentdetails t3 where t3.purchase_id=t1.id and t3.status<>3) is null then 0 else (select sum(t3.amount) from vendorpaymentdetails t3 where t3.purchase_id=t1.id and t3.status<>3) end))>0";
            //Response.Write(strnewrecord);
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp2), GridView2);

            if (GridView2.Rows.Count > 0)
            {
                hide.Visible = true;
                Button5.Visible = true;
            }

            buttonclick = 1;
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
                e.Row.Cells[e.Row.Cells.Count - 1].Text = ((Convert.ToDecimal(e.Row.Cells[e.Row.Cells.Count - 5].Text) + Convert.ToDecimal(e.Row.Cells[e.Row.Cells.Count - 3].Text) + Convert.ToDecimal(e.Row.Cells[e.Row.Cells.Count - 2].Text)) - Convert.ToDecimal(e.Row.Cells[e.Row.Cells.Count - 4].Text)).ToString();
                e.Row.Cells[6].Text = double.Parse(e.Row.Cells[6].Text).ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[7].Text = double.Parse(e.Row.Cells[7].Text).ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[8].Text = double.Parse(e.Row.Cells[8].Text).ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[9].Text = double.Parse(e.Row.Cells[9].Text).ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[10].Text = double.Parse(e.Row.Cells[10].Text).ToString("N2", new CultureInfo("bn-BD"));
            }
        }
        protected void GridView2_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;
                total1 = total1 + double.Parse(e.Row.Cells[e.Row.Cells.Count - 3].Text);
                total2 = total2 + double.Parse(e.Row.Cells[e.Row.Cells.Count - 2].Text);
                e.Row.Cells[e.Row.Cells.Count - 3].Text = double.Parse(e.Row.Cells[e.Row.Cells.Count - 3].Text).ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[e.Row.Cells.Count - 2].Text = double.Parse(e.Row.Cells[e.Row.Cells.Count - 2].Text).ToString("N2", new CultureInfo("bn-BD"));
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 4].Text = "Total: ";
                e.Row.Cells[e.Row.Cells.Count - 3].Text = total1.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[e.Row.Cells.Count - 2].Text = total2.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[e.Row.Cells.Count - 3].CssClass = "text-right font-weight-bold";
                e.Row.Cells[e.Row.Cells.Count - 2].CssClass = "text-right font-weight-bold";
            }
        }
        protected void GridView2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void amountTxt_TextChanged(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((TextBox)sender).NamingContainer;
            TextBox txt1 = (TextBox)grdrow.Cells[9].FindControl("amountTxt");
            if (txt1.Text != "")
            {
                if (Convert.ToDecimal(grdrow.Cells[8].Text) < Convert.ToDecimal(txt1.Text))
                {
                    txt1.Text = "0";
                    Label14.Text = "0";
                }
            }
            else
            {
                txt1.Text = "0";
                Label14.Text = "0";
            }
        }
        //Calculate Button
        protected void Button4_Click(object sender, EventArgs e)
        {
            decimal totaldueamount = 0;
            for (int i = 0; i < GridView2.Rows.Count; i++)
            {
                TextBox txt1 = (TextBox)GridView2.Rows[i].Cells[9].FindControl("amountTxt");
                if (txt1.Text != "")
                {
                    totaldueamount = totaldueamount + Convert.ToDecimal(txt1.Text);
                }
            }
            Label14.Text = totaldueamount.ToString();
        }
        //Submit
        protected void Button5_Click(object sender, EventArgs e)
        {
            SqlParameter[] sp113 =
            {
                new SqlParameter("fin_date", SqlDbType.Date) {Value=Convert.ToDateTime(myBaseClass.getdate(TextBox5.Text))},
            };
            var finyearId = dbConnection.GetColumnVal("select id from businessyear where @fin_date>=from_date and @fin_date<=to_date and status=1 and closing_status=0", "id", sp113);
            if (finyearId.ToString() == "")
            {
                var alertScript = "alert('Bill Date must be in business year!...')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }
            int count = 0;
            long vendorpayment_id = 0;

            //Jouranl Entry

            SqlParameter[] sp112 =
            {
                new SqlParameter("fyear_id", SqlDbType.BigInt) {Value=finyearId},
                new SqlParameter("branch_id", SqlDbType.BigInt) {Value=DropDownList4.SelectedValue},
            };
            string vchno = dbConnection.GetColumnVal("select max(vchno) as vchno from journalposts where fyear_id=@fyear_id and branch_id=@branch_id", "vchno", sp112);
            if (vchno == "")
            {
                if (DropDownList2.SelectedValue.Length > 1)
                {
                    vchno = Convert.ToDateTime(myBaseClass.getdate(TextBox5.Text)).ToString("yy") + "0" + DropDownList4.SelectedValue + "00001";
                }
                else if (DropDownList2.SelectedValue.Length > 2)
                {
                    vchno = Convert.ToDateTime(myBaseClass.getdate(TextBox5.Text)).ToString("yy") + DropDownList4.SelectedValue + "00001";
                }
                else
                {
                    vchno = Convert.ToDateTime(myBaseClass.getdate(TextBox5.Text)).ToString("yy") + "00" + DropDownList4.SelectedValue + "00001";
                }
            }
            else
            {
                vchno = (Int64.Parse(vchno) + 1).ToString();
            }

            long journalpost_id = 0;

            if (GridView1.Rows.Count < 1 || GridView2.Rows.Count < 1)
            {
                return;
            }
            string strconnection = dbConnection.strconnection;
            SqlConnection myConnection = new SqlConnection(strconnection);
            SqlTransaction transaction;
            myConnection.Open();
            transaction = myConnection.BeginTransaction();

            try
            {
                strnewrecord = "";
                strnewrecord = @"insert into vendorpayments (vendor_id,branch_id,payment_mode,payment_amount,discount_amount,payment_date,bank_id,cheque_no,cheque_date,payment_status,fin_year,remarks,user_id) 
                                values (@vendor_id,@branch_id,@payment_mode,@payment_amount,@discount_amount,@payment_date,@bank_id,@cheque_no,@cheque_date,@payment_status,@fin_year,@remarks,@user_id);SELECT CAST(scope_identity() AS bigint)";
                SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@vendor_id", GridView1.Rows[0].Cells[0].Text);
                myCommand.Parameters.AddWithValue("@branch_id", DropDownList4.SelectedValue);
                myCommand.Parameters.AddWithValue("@payment_mode", DropDownList2.SelectedValue);
                myCommand.Parameters.AddWithValue("@payment_amount", BaseClass.NumericHelper.Val(Label14.Text));
                if (TextBox8.Text == "")
                {
                    TextBox8.Text = "0";
                }
                myCommand.Parameters.AddWithValue("@discount_amount", BaseClass.NumericHelper.Val(TextBox8.Text));
                myCommand.Parameters.AddWithValue("@payment_date", Convert.ToDateTime(myBaseClass.getdate(TextBox5.Text)));
                myCommand.Parameters.AddWithValue("@bank_id", DropDownList3.SelectedValue);
                myCommand.Parameters.AddWithValue("@cheque_no", TextBox6.Text);
                if (TextBox7.Text == "")
                {
                    myCommand.Parameters.AddWithValue("@cheque_date", DBNull.Value);
                }
                else
                {
                    myCommand.Parameters.AddWithValue("@cheque_date", Convert.ToDateTime(myBaseClass.getdate(TextBox7.Text)));
                }
                if (DropDownList2.SelectedValue != "5")
                {
                    myCommand.Parameters.AddWithValue("@payment_status", 1);
                }
                else
                {
                    myCommand.Parameters.AddWithValue("@payment_status", 2);
                }
                myCommand.Parameters.AddWithValue("@fin_year", finyearId);
                myCommand.Parameters.AddWithValue("@remarks", TextBox9.Text);
                myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                vendorpayment_id = (long)myCommand.ExecuteScalar();

                for (int i = 0; i < GridView2.Rows.Count; i++)
                {
                    TextBox txt1 = (TextBox)GridView2.Rows[i].Cells[9].FindControl("amountTxt");
                    if (txt1.Text != "")
                    {
                        strnewrecord = "";
                        strnewrecord = @"insert into vendorpaymentdetails (vendorpayment_id,purchase_id,amount,status) 
                                values (@vendorpayment_id,@purchase_id,@amount,@status)";
                        myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                        myCommand.Parameters.AddWithValue("@vendorpayment_id", vendorpayment_id);
                        myCommand.Parameters.AddWithValue("@purchase_id", GridView2.Rows[i].Cells[0].Text);
                        myCommand.Parameters.AddWithValue("@amount", txt1.Text);
                        if (DropDownList2.SelectedValue != "5")
                        {
                            myCommand.Parameters.AddWithValue("@status", 1);
                        }
                        else
                        {
                            myCommand.Parameters.AddWithValue("@status", 2);
                        }
                        myCommand.ExecuteNonQuery();
                    }
                }

                //Journal Entry
                if (DropDownList2.SelectedValue != "5")
                {
                    strnewrecord = "";
                    strnewrecord = @"insert into journalposts (fyear_id,branch_id,vchno,vchdate,vchtype_id,debit,credit,fromwhere,vendorpayment_id,user_id) 
                                values (@fyear_id,@branch_id,@vchno,@vchdate,@vchtype_id,@debit,@credit,@fromwhere,@vendorpayment_id,@user_id);SELECT CAST(scope_identity() AS bigint)";
                    myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@fyear_id", finyearId);
                    myCommand.Parameters.AddWithValue("@branch_id", DropDownList4.SelectedValue);
                    myCommand.Parameters.AddWithValue("@vchno", vchno);
                    myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox5.Text));
                    myCommand.Parameters.AddWithValue("@vchtype_id", vchtype);
                    myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(Label14.Text));
                    myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(Label14.Text));
                    myCommand.Parameters.AddWithValue("@fromwhere", "2");
                    myCommand.Parameters.AddWithValue("@vendorpayment_id", vendorpayment_id);
                    myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                    journalpost_id = (long)myCommand.ExecuteScalar();

                    List<string> _list = new List<string>();
                    _list.Clear();
                    if (BaseClass.NumericHelper.Val(TextBox8.Text) > 0)
                    {
                        _list.Add(debitAccountsPaybale);
                        _list.Add(debitDiscountIncomeFromVendor);
                        _list.Add(creditCashInHand);
                    }
                    else
                    {
                        _list.Add(debitAccountsPaybale);
                        _list.Add(creditCashInHand);
                    }
                    int loop = 0;
                    foreach (var item in _list)
                    {
                        loop = loop + 1;

                        string ditype = dbConnection.GetColumnValWithoutParameter("select ditype from chartofaccounts where id=" + item + "", "ditype");
                        string whereto = dbConnection.GetColumnValWithoutParameter("select whereto from chartofaccounts where id=" + item + "", "whereto");
                        string accid = dbConnection.GetColumnValWithoutParameter("select id from chartofaccounts where accno='" + item + "'", "id");

                        strnewrecord = "";
                        strnewrecord = @"insert into journalpostdetails (fyear_id,branch_id,journalpost_id,chartofaccount_id,vchno,vchdate,vchtype_id,debit,credit,ditype,whereto,fromwhere,vendorpayment_id) 
                                values (@fyear_id,@branch_id,@journalpost_id,@chartofaccount_id,@vchno,@vchdate,@vchtype_id,@debit,@credit,@ditype,@whereto,@fromwhere,@vendorpayment_id)";
                        myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                        myCommand.Parameters.AddWithValue("@fyear_id", finyearId);
                        myCommand.Parameters.AddWithValue("@branch_id", DropDownList4.SelectedValue);
                        myCommand.Parameters.AddWithValue("@journalpost_id", journalpost_id);
                        myCommand.Parameters.AddWithValue("@chartofaccount_id", accid);
                        myCommand.Parameters.AddWithValue("@vchno", vchno);
                        myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox5.Text));
                        myCommand.Parameters.AddWithValue("@vchtype_id", vchtype);
                        if (_list.Count > 2)
                        {
                            if (loop == 1)
                            {
                                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(Label14.Text));
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            else if (loop == 2)
                            {
                                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(TextBox7.Text));
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            else
                            {
                                myCommand.Parameters.AddWithValue("@debit", 0);
                                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(Label14.Text) + BaseClass.NumericHelper.Val(TextBox7.Text));
                            }
                        }
                        else
                        {
                            if (loop == 1)
                            {
                                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(Label14.Text));
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            else
                            {
                                myCommand.Parameters.AddWithValue("@debit", 0);
                                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(Label14.Text));
                            }
                        }
                        myCommand.Parameters.AddWithValue("@ditype", ditype);
                        myCommand.Parameters.AddWithValue("@whereto", whereto);
                        myCommand.Parameters.AddWithValue("@fromwhere", "2");
                        myCommand.Parameters.AddWithValue("@vendorpayment_id", vendorpayment_id);
                        myCommand.ExecuteNonQuery();
                    }
                }

                //strnewrecord = "";
                //strnewrecord = @"spUserLogs";
                //myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                //myCommand.CommandType = CommandType.StoredProcedure;
                //myCommand.Parameters.AddWithValue("@UNIQUE_ID", purchase_id);
                //myCommand.Parameters.AddWithValue("@TABLE_ID", "31");
                //myCommand.Parameters.AddWithValue("@USER_ID", Request.Cookies["uid"].Value);
                //myCommand.Parameters.AddWithValue("@ACTION_TYPE", "I");
                //myCommand.ExecuteNonQuery();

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
            if (count > 0)
            {
                Refresh();
                //var alertScript = "alert('Purchase Bill Submitted Successfully...');window.open('PurchaseInvoice.aspx','_blank')";
                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                Print(vendorpayment_id);
            }
        }
        public void Refresh()
        {
            DropDownList1.SelectedValue = "";
            DropDownList2.SelectedValue = "1";
            DropDownList3.SelectedValue = "";
            DropDownList4.SelectedValue = "";
            //TextBox1.Text = "";
            //TextBox2.Text = "";
            TextBox3.Text = "";
            Label14.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
            TextBox7.Text = "";
            TextBox8.Text = "";
            TextBox9.Text = "";

            GridView1.DataSource = null;
            GridView1.DataBind();
            GridView2.DataSource = null;
            GridView2.DataBind();
        }
        public void Print(long vendorpayment_id)
        {
            string CompanyName = dbConnection.GetColumnValWithoutParameter("select name from companysetup", "name");

            strnewrecord = "";
            strnewrecord = "select t2.name as branch,t3.code,t3.name,t3.address,t3.cont_no,t1.id,convert(varchar,t1.payment_date,103) as payment_date,(case when t1.payment_mode=1 then 'Cash' else 'Cheque' end) as payment_mode,t1.payment_amount,t1.discount_amount from vendorpayments t1 join branches t2 on t1.branch_id=t2.id join vendors t3 on t1.vendor_id=t3.id where t1.id='" + vendorpayment_id + "'";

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
            strnewrecord = "select cast(t2.p_inv_no as varchar) as char1,t2.bill_no as char2,convert(varchar,t2.bill_date,103) as char3,convert(varchar,t2.grn_date,103) as char4,t1.amount as num1 from vendorpaymentdetails t1 join purchases t2 on t1.purchase_id=t2.id where t1.vendorpayment_id='" + vendorpayment_id + "'";

            DataTable dt = dbConnection.GetDataTableWithoutParameter(strnewrecord);

            ReportDocument crystalReport1 = new ReportDocument();

            crystalReport1.Load(Server.MapPath("~/CrystalReports/PaymentInvoice.rpt"));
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
        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList2.SelectedValue == "2")
            {
                MFSHide.Visible = true;
                CardHide.Visible = false;
                ChequeHide1.Visible = false;
                ChequeHide2.Visible = false;
                ChequeHide3.Visible = false;
                DropDownList8.Focus();
            }
            else if (DropDownList2.SelectedValue == "3")
            {
                MFSHide.Visible = false;
                CardHide.Visible = true;
                ChequeHide1.Visible = false;
                ChequeHide2.Visible = false;
                ChequeHide3.Visible = false;
                DropDownList9.Focus();
            }
            else if (DropDownList2.SelectedValue == "5")
            {
                MFSHide.Visible = false;
                CardHide.Visible = false;
                ChequeHide1.Visible = true;
                ChequeHide2.Visible = true;
                ChequeHide3.Visible = true;
                DropDownList3.Focus();
            }
            else
            {
                MFSHide.Visible = false;
                CardHide.Visible = false;
                ChequeHide1.Visible = false;
                ChequeHide2.Visible = false;
                ChequeHide3.Visible = false;
            }
        }
        protected void GridView2_PreRender(object sender, EventArgs e)
        {
            //GridView gv = (GridView)sender;
            //if ((gv.ShowHeader == true && gv.Rows.Count > 0))
            //{
            //    gv.HeaderRow.TableSection = TableRowSection.TableHeader;
            //}
            //if (gv.ShowFooter == true && gv.Rows.Count > 0)
            //{
            //    gv.FooterRow.TableSection = TableRowSection.TableFooter;
            //}
        }
    }
}