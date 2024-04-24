using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;
using ERP.App_Code;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class SaleBillEdit : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        double totalQuantity = 0.00, totalPrice = 0.00, vatAmount = 0.00, discountAmount = 0.00;
        static readonly string debitCashInHand = "1-01-002";
        static readonly string debitDiscountOnSale = "4-02-001";
        static readonly string debitAccountReceivable = "1-01-001";
        static readonly string creditPartSale = "3-01-001";
        static readonly string creditVATonPartSale = "3-02-001";
        static readonly long vchtype = 3;
        static string product_id = "";
        static string branch_id = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Button1.Visible)
            {
                Button1.Visible = false;
                if (Request.Cookies["uid"] == null)
                {
                    Response.Redirect("login.aspx");
                }
                else if (Session["edit_sale_bill_id"] == null)
                {
                    Response.Redirect("SaleBillView.aspx");
                }
                else
                {
                    if (Request.Cookies["utype"].Value == "Super Admin" || Request.Cookies["utype"].Value == "Admin")
                    {
                        myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from branches where status=1"), DropDownList3, "name", "id");
                    }
                    else
                    {
                        SqlParameter[] sp147 =
                        {
                                new SqlParameter("@id", SqlDbType.NVarChar, 64) { Value = Request.Cookies["uid"].Value },
                            };
                        myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithParameter("select t1.id,t1.name from branches t1 join users t2 on t1.id = t2.branch_id where t1.status=1 and t2.id=@id", sp147), DropDownList3, "name", "id");
                    }
                    DataTable dt = new DataTable();
                    DataColumn dc1 = new DataColumn("sl");
                    DataColumn dc2 = new DataColumn("prodcut_info");
                    DataColumn dc3 = new DataColumn("rate");
                    DataColumn dc4 = new DataColumn("quantity");
                    DataColumn dc5 = new DataColumn("total_price");
                    DataColumn dc6 = new DataColumn("vat");
                    DataColumn dc7 = new DataColumn("vat_amt");
                    DataColumn dc8 = new DataColumn("discount_amt");
                    DataColumn dc9 = new DataColumn("product_id");

                    dt.Columns.Add(dc1);
                    dt.Columns.Add(dc2);
                    dt.Columns.Add(dc3);
                    dt.Columns.Add(dc4);
                    dt.Columns.Add(dc5);
                    dt.Columns.Add(dc6);
                    dt.Columns.Add(dc7);
                    dt.Columns.Add(dc8);
                    dt.Columns.Add(dc9);

                    ViewState["dt"] = dt;

                    TextBox1.Text = DateTime.Now.ToString("dd/MM/yyyy");

                    myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from businessyear where status=1 and closing_status=0"), DropDownList2, "name", "id");

                    DropDownList4.Items.Clear();
                    DropDownList4.Items.Insert(0, new ListItem("Cash", "1"));
                    DropDownList4.Items.Insert(1, new ListItem("MFS", "2"));
                    DropDownList4.Items.Insert(2, new ListItem("Card", "3"));
                    DropDownList4.Items.Insert(3, new ListItem("Cash on Delivery", "4"));
                    DropDownList4.Items.Insert(4, new ListItem("Cheque", "5"));

                    DropDownList8.Items.Clear();
                    DropDownList8.Items.Insert(0, new ListItem("Bkash", "1"));
                    DropDownList8.Items.Insert(1, new ListItem("Rocket", "2"));
                    DropDownList8.Items.Insert(2, new ListItem("Nagad", "3"));

                    DropDownList9.Items.Clear();
                    DropDownList9.Items.Insert(0, new ListItem("Visa", "1"));
                    DropDownList9.Items.Insert(1, new ListItem("Master", "2"));
                    DropDownList9.Items.Insert(2, new ListItem("Nexus", "3"));
                    DropDownList9.Items.Insert(3, new ListItem("AmEx", "4"));

                    DropDownList11.Items.Clear();
                    DropDownList11.Items.Insert(0, new ListItem("From Shop", "1"));
                    DropDownList11.Items.Insert(1, new ListItem("Redx", "2"));
                    DropDownList11.Items.Insert(2, new ListItem("Others", "3"));

                    DropDownList12.Items.Clear();
                    DropDownList12.Items.Insert(0, new ListItem("Offline", "1"));
                    DropDownList12.Items.Insert(1, new ListItem("Online", "2"));

                    CouponCode.Visible = false;
                    CouponAmount.Visible = false;

                    ChequeHide1.Visible = false;
                    ChequeHide2.Visible = false;
                    ChequeHide3.Visible = false;
                    MFSHide.Visible = false;
                    CardHide.Visible = false;

                    myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,(bank_name + '(' + account_no + ')') as name from bankaccounts where status=1 order by bank_name"), DropDownList5, "name", "id");
                    DropDownList5.SelectedIndex = 0;
                    myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,concat(name,' (',contact_no,')') as name from sr where status=1 order by name"), DropDownList7, "name", "id");
                    //Edit Data
                    DataTable dt11 = dbConnection.GetDataTableWithoutParameter("select t1.s_inv_no,t1.customer_id,t1.fyear_id,convert(varchar,t1.bill_date,103) as bill_date,t1.branch_id,cast(t1.bill_amount as decimal(16,2)) as bill_amount,cast(t1.cash_discount as decimal(16,2)) as cash_discount,cast(t1.product_discount as decimal(16,2)) as product_discount,cast((t1.bill_amount-t1.cash_discount-t1.product_discount) as decimal(16,2)) as net_amount,cast(t1.vat_amount as decimal(16,2)) as vat_amount,t1.coupon_code,cast(t1.coupon_amount as decimal(16,2)) as coupon_amount,cast(t1.total_amount as decimal(16,2)) as total_amount,cast(t1.net_receive as decimal(16,2)) as receive_amount,cast(t1.transport_cost as decimal(16,2)) as transport_cost,t2.payment_mode,t2.mfs_type,t2.card_type,t2.bank_id,t2.cheque_no,(case when t2.cheque_date is null then '' else convert(varchar,t2.cheque_date,103) end) as cheque_date,t2.payment_remarks,t2.delivered_by,t1.sr_id,t1.sale_from,t1.exchange_status,t1.exchange_details from sales t1 join customerpaymentdetails t3 on t1.id=t3.sale_id join customerpayments t2 on t3.customerpayment_id=t2.id where t1.id='" + Session["edit_sale_bill_id"].ToString() + "'");

                    Label40.Text = "Sale Invoice No.: " + dt11.Rows[0]["s_inv_no"].ToString();
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter("select t1.id,t1.cont_no,t1.name,t1.address,t1.email_id,((case when (select sum(total_amount) from sales t2 where t2.customer_id=t1.id) is null then 0 else (select sum(t2.total_amount) from sales t2 where t2.customer_id=t1.id) end)-(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id) is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id) end)) as previous_due from customers t1 where t1.id='" + dt11.Rows[0]["customer_id"].ToString() + "'"), GridView1);
                    
                    for (int i = 0; i < DropDownList2.Items.Count; i++)
                    {
                        if (DropDownList2.Items[i].Value == dt11.Rows[0]["fyear_id"].ToString())
                        {
                            DropDownList2.SelectedIndex = i;
                        }
                    }
                    TextBox1.Text = dt11.Rows[0]["bill_date"].ToString();
                    for (int i = 0; i < DropDownList3.Items.Count; i++)
                    {
                        if (DropDownList3.Items[i].Value == dt11.Rows[0]["branch_id"].ToString())
                        {
                            DropDownList3.SelectedIndex = i;
                        }
                    }
                    DropDownList3.Enabled = false;

                    DataTable dt123 = new DataTable();
                    dt123 = dbConnection.GetDataTableWithoutParameter("select '' as sl,concat(t2.part_no,' # ',t2.part_name) as prodcut_info,cast(t1.rate as decimal(16,2)) as rate,t1.quantity,cast(price as decimal(16,2)) as total_price,cast(vat as decimal(16,2)) as vat,cast(vat_amount as decimal(16,2)) as vat_amt,cast(discount as decimal(16,2)) as discount_amt,t1.product_id from saledetails t1 join products t2 on t1.product_id=t2.id join subcategories t3 on t2.category_id=t3.id where t1.sale_id='" + Session["edit_sale_bill_id"].ToString() + "'");
                    ViewState["dt"] = dt123;
                    BindGrid();

                    TextBox6.Text = dt11.Rows[0]["bill_amount"].ToString();
                    TextBox7.Text = dt11.Rows[0]["cash_discount"].ToString();
                    TextBox8.Text = dt11.Rows[0]["product_discount"].ToString();
                    TextBox9.Text = dt11.Rows[0]["net_amount"].ToString();
                    Label34.Text = dt11.Rows[0]["vat_amount"].ToString();
                    if (dt11.Rows[0]["coupon_code"].ToString() != "")
                    {
                        CheckBox1.Checked = true;
                        TextBox11.Text = dt11.Rows[0]["coupon_code"].ToString();
                        TextBox12.Text = dt11.Rows[0]["coupon_amount"].ToString();
                    }

                    Label31.Text = dt11.Rows[0]["total_amount"].ToString();
                    TextBox14.Text = dt11.Rows[0]["receive_amount"].ToString();

                    for (int i = 0; i < DropDownList4.Items.Count; i++)
                    {
                        if (DropDownList4.Items[i].Value == dt11.Rows[0]["payment_mode"].ToString())
                        {
                            DropDownList4.SelectedIndex = i;
                        }
                    }
                    DropDownList4_SelectedIndexChanged(sender, e);
                    for (int i = 0; i < DropDownList8.Items.Count; i++)
                    {
                        if (DropDownList8.Items[i].Value == dt11.Rows[0]["mfs_type"].ToString())
                        {
                            DropDownList8.SelectedIndex = i;
                        }
                    }
                    for (int i = 0; i < DropDownList9.Items.Count; i++)
                    {
                        if (DropDownList9.Items[i].Value == dt11.Rows[0]["card_type"].ToString())
                        {
                            DropDownList9.SelectedIndex = i;
                        }
                    }
                    for (int i = 0; i < DropDownList5.Items.Count; i++)
                    {
                        if (DropDownList5.Items[i].Value == dt11.Rows[0]["bank_id"].ToString())
                        {
                            DropDownList5.SelectedIndex = i;
                        }
                    }

                    TextBox15.Text = dt11.Rows[0]["cheque_no"].ToString();
                    TextBox16.Text = dt11.Rows[0]["cheque_date"].ToString();
                    TextBox26.Text = dt11.Rows[0]["payment_remarks"].ToString();

                    for (int i = 0; i < DropDownList11.Items.Count; i++)
                    {
                        if (DropDownList11.Items[i].Value == dt11.Rows[0]["delivered_by"].ToString())
                        {
                            DropDownList11.SelectedIndex = i;
                        }
                    }
                    for (int i = 0; i < DropDownList7.Items.Count; i++)
                    {
                        if (DropDownList7.Items[i].Value == dt11.Rows[0]["sr_id"].ToString())
                        {
                            DropDownList7.SelectedIndex = i;
                        }
                    }
                    for (int i = 0; i < DropDownList12.Items.Count; i++)
                    {
                        if (DropDownList12.Items[i].Value == dt11.Rows[0]["sale_from"].ToString())
                        {
                            DropDownList12.SelectedIndex = i;
                        }
                    }
                    if (dt11.Rows[0]["exchange_status"].ToString() == "1")
                    {
                        CheckBox2.Checked = true;
                    }
                    TextBox22.Text = dt11.Rows[0]["exchange_details"].ToString();
                    TextBox10.Text = dt11.Rows[0]["transport_cost"].ToString();
                }
            }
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

                e.Row.Cells[e.Row.Cells.Count - 1].BackColor = System.Drawing.Color.Red;
                e.Row.Cells[e.Row.Cells.Count - 1].ForeColor = System.Drawing.Color.White;
                e.Row.Cells[e.Row.Cells.Count - 1].Font.Size = 15;
            }
        }
        //Add Customer Modal
        protected void Button2_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#customerModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "customerModalScript", sb.ToString(), false);
        }
        //Save Customer
        protected void Button4_Click(object sender, EventArgs e)
        {
            SqlParameter[] spb4_1 =
            {
                new SqlParameter("@cont_no", SqlDbType.NVarChar, 16) {Value = HiddenField1.Value},
            };
            if (dbConnection.IsExistWithParameter("select id from customers where cont_no=@cont_no", spb4_1))
            {
                string alertScript = "alert('Customer already exists...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                StringBuilder sb = new StringBuilder();
                sb.Append(@"<script type='text/javascript'>");
                sb.Append("$('#customerModal').modal('hide');");
                sb.Append(@"</script>");
                ScriptManager.RegisterStartupScript(Page, GetType(), "customerModalScript", sb.ToString(), false);

                return;
            }
            string code = dbConnection.GetColumnValWithoutParameter("select max(convert(int,code)) as code from customers where status=1 and year(entry_at)=year(getdate())", "code");
            if (code == "")
            {
                code = DateTime.Now.Year + "0001";
            }
            else
            {
                code = (Int64.Parse(code) + 1).ToString();
            }
            long customer_id = 0;
            int check = 0;
            if (check == 0)
            {
                strnewrecord = "";
                strnewrecord = "insert into customers (code,cont_no,name,address,email_id,customer_type,user_id) values(@code,@cont_no,@name,@address,@email_id,1,@user_id);SELECT CAST(scope_identity() AS bigint)";

                SqlParameter[] spb4_2 =
                {
                    new SqlParameter("code", SqlDbType.NVarChar, 8) {Value = code},
                    new SqlParameter("cont_no", SqlDbType.NVarChar, 16) {Value = HiddenField1.Value},
                    new SqlParameter("name", SqlDbType.NVarChar, 128) {Value = HiddenField2.Value},
                    new SqlParameter("address", SqlDbType.NVarChar, 255) {Value = HiddenField4.Value},
                    new SqlParameter("email_id", SqlDbType.NVarChar, 64) {Value = HiddenField5.Value},
                    new SqlParameter("user_id", SqlDbType.BigInt) {Value = Request.Cookies["uid"].Value},
                };
                customer_id = dbConnection.ExecuteQueryGetIdentityNumber(strnewrecord, spb4_2);
                check = 1;
            }
            if (check > 0)
            {
                string alertScript = "alert('Customer Submitted Successfully...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                ClearData();
                hfCustomerId.Value = customer_id.ToString();
                Button6_Click(sender, e);
                StringBuilder sb = new StringBuilder();
                sb.Append(@"<script type='text/javascript'>");
                sb.Append("$('#customerModal').modal('hide');");
                sb.Append(@"</script>");
                ScriptManager.RegisterStartupScript(Page, GetType(), "VendorModalScript", sb.ToString(), false);
            }
            else
            {
                string alertScript = "alert('Error...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }
        }
        //Product Code Change Event
        protected void TextBox2_TextChanged(object sender, EventArgs e)
        {
            if (TextBox2.Text == "0")
            {
                if (GridView2.Rows.Count > 0)
                {
                    TextBox2.Text = "";
                    TextBox7.Text = "";
                    TextBox7.Focus();
                }
                else
                {
                    TextBox2.Text = "";
                    TextBox2.Focus();
                }
                return;
            }

            if (TextBox2.Text != "")
            {
                if (DropDownList3.SelectedValue == "")
                {
                    var alertScript = "alert('Please, select branch!...')";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    DropDownList3.Focus();
                    TextBox2.Text = "";
                    return;
                }
                else
                {
                    branch_id = DropDownList3.SelectedValue;
                    DropDownList3.Enabled = false;
                }

                SqlParameter[] spt2_1 =
                {
                    new SqlParameter("@id", SqlDbType.BigInt) { Value = int.Parse(TextBox2.Text) },
                };
                strnewrecord = "";
                strnewrecord = "select cast(t1.mrp as decimal(10,2)) as mrp,product_id from purchasedetails t1 where t1.id=@id";
                DataTable dt = dbConnection.GetDataTableWithParameter(strnewrecord, spt2_1);
                if (dt.Rows.Count > 0)
                {
                    TextBox3.Text = dt.Rows[0]["mrp"].ToString();
                    product_id = dt.Rows[0]["product_id"].ToString();

                    SqlParameter[] spt2_2 =
                    {
                        new SqlParameter("@product_id",SqlDbType.BigInt) {Value=product_id},
                        new SqlParameter("@branch_id",SqlDbType.BigInt) {Value=branch_id},
                    };
                    strnewrecord = "";
                    strnewrecord = "select sum(quantity) as quantity from purchasedetails where product_id=@product_id and branch_id=@branch_id";
                    string purchaseQuantity = dbConnection.GetColumnVal(strnewrecord, "quantity", spt2_2);
                    if (purchaseQuantity == "")
                    {
                        purchaseQuantity = "0";
                    }
                    SqlParameter[] spt2_3 =
                    {
                        new SqlParameter("@product_id",SqlDbType.BigInt) {Value=product_id},
                        new SqlParameter("@branch_id",SqlDbType.BigInt) {Value=branch_id},
                    };
                    strnewrecord = "";
                    strnewrecord = "select sum(quantity) as quantity from saledetails where product_id=@product_id and branch_id=@branch_id";
                    string saleQuantity = dbConnection.GetColumnVal(strnewrecord, "quantity", spt2_3);
                    if (saleQuantity == "")
                    {
                        saleQuantity = "0";
                    }

                    TextBox4.Text = (int.Parse(purchaseQuantity) - int.Parse(saleQuantity)).ToString();
                    TextBox5.Text = "1";
                    if (CheckBox2.Checked)
                    {
                        //Label5.Visible = true;
                        //TextBox3.Visible = true;
                        Button3.Visible = true;
                    }
                    else
                    {
                        Button3_Click(sender, e);
                    }
                    TextBox2.Focus();
                    TextBox2.Focus();
                }
                else
                {
                    var alertScript = "alert('Not found!...')";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    TextBox2.Focus();
                    TextBox2.Text = "";
                }
            }
        }
        //Add More
        protected void Button3_Click(object sender, EventArgs e)
        {
            if (TextBox2.Text != "" && TextBox3.Text != "" && TextBox5.Text != "")
            {
                SqlParameter[] spb2_1 =
                {
                    new SqlParameter("@id", SqlDbType.BigInt) { Value = product_id },
                };
                strnewrecord = "";
                //strnewrecord = "select t1.id as product_id,(concat(t1.code,' - ',t1.name)) as product_info,(case when (select top 1 cast(t2.amount as decimal(10,2)) from vat t2 where t2.product_id=t1.id order by t2.id desc) is null then 0 else (select top 1 cast(t2.amount as decimal(10,2)) from vat t2 where t2.product_id=t1.id order by t2.id desc) end) as vat,(case when (select cast(t3.discount as decimal(10,2)) from productdiscounts t3 where t3.product_id=t1.id and CAST(GETDATE() AS date) >= t3.from_date and CAST(GETDATE() AS date) <= t3.to_date) is null then 0 else (select cast(t3.discount as decimal(10,2)) from productdiscounts t3 where t3.product_id=t1.id and CAST(GETDATE() AS date) >= t3.from_date and CAST(GETDATE() AS date) <= t3.to_date) end) as discount from products t1 where t1.code=@code";
                strnewrecord = "select t1.id as product_id,(concat(t1.part_no,' # ',t1.part_name)) as product_info,(case when (select top 1 cast(t2.amount as decimal(10,2)) from vat t2 where t2.product_id=t1.id order by t2.id desc) is null then 0 else (select top 1 cast(t2.amount as decimal(10,2)) from vat t2 where t2.product_id=t1.id order by t2.id desc) end) as vat,(case when (select cast(t3.discount as decimal(10,2)) from productdiscounts t3 where t3.product_id=t1.id and CAST(GETDATE() AS date) >= t3.from_date and CAST(GETDATE() AS date) <= t3.to_date) is null then 0 else (select cast(t3.discount as decimal(10,2)) from productdiscounts t3 where t3.product_id=t1.id and CAST(GETDATE() AS date) >= t3.from_date and CAST(GETDATE() AS date) <= t3.to_date) end) as discount from products t1 where t1.id=@id";
                DataTable dt1 = dbConnection.GetDataTableWithParameter(strnewrecord, spb2_1);
                if (dt1.Rows.Count > 0)
                {
                    string indexPos = "";
                    int indexQuantity = 0;
                    if (GridView2.Rows.Count > 0)
                    {
                        for (int i = 0; i < GridView2.Rows.Count; i++)
                        {
                            if (GridView2.Rows[i].Cells[GridView2.Rows[i].Cells.Count - 1].Text == dt1.Rows[0]["product_id"].ToString())
                            {
                                indexPos = i.ToString();
                                indexQuantity = int.Parse(GridView2.Rows[i].Cells[4].Text);
                            }
                        }
                    }
                    if ((int.Parse(TextBox5.Text) + indexQuantity) > int.Parse(TextBox4.Text))
                    {
                        var alertScript = "alert('Out of stock...')";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                        TextBox2.Focus();
                        TextBox2.Text = "";
                        TextBox3.Text = "";
                        TextBox4.Text = "";
                        TextBox5.Text = "";
                        return;
                    }
                    if (indexPos == "")
                    {
                        DataTable dt = ViewState["dt"] as DataTable;
                        dt.Rows.Add("", dt1.Rows[0]["product_info"].ToString(), TextBox3.Text, TextBox5.Text, (double.Parse(TextBox3.Text) * int.Parse(TextBox5.Text)), dt1.Rows[0]["vat"].ToString(), "", dt1.Rows[0]["discount"].ToString(), dt1.Rows[0]["product_id"].ToString());
                        ViewState["dt"] = dt;
                        BindGrid();
                    }
                    else
                    {
                        DataTable dt = ViewState["dt"] as DataTable;
                        dt.Rows.RemoveAt(int.Parse(indexPos));
                        ViewState["dt"] = dt;
                        BindGrid();

                        DataRow dr = dt.NewRow();
                        dr[0] = "";
                        dr[1] = dt1.Rows[0]["product_info"].ToString();
                        dr[2] = TextBox3.Text;
                        dr[3] = int.Parse(TextBox5.Text) + indexQuantity;
                        dr[4] = double.Parse(TextBox3.Text) * (int.Parse(TextBox5.Text) + indexQuantity);
                        dr[5] = dt1.Rows[0]["vat"].ToString();
                        dr[6] = "";
                        dr[7] = dt1.Rows[0]["discount"].ToString();
                        dr[8] = dt1.Rows[0]["product_id"].ToString();

                        dt.Rows.InsertAt(dr, int.Parse(indexPos));
                        ViewState["dt"] = dt;
                        BindGrid();
                    }

                    TextBox6.Text = "";
                    TextBox7.Text = "";
                    TextBox8.Text = "";
                    TextBox9.Text = "";
                    Label34.Text = "";
                    TextBox11.Text = "";
                    TextBox12.Text = "";
                    Label31.Text = "";
                    TextBox14.Text = "";

                    TextBox6.Text = GridView2.FooterRow.Cells[5].Text;
                    TextBox7.Text = "0";
                    TextBox8.Text = GridView2.FooterRow.Cells[8].Text;
                    TextBox9.Text = (double.Parse(GridView2.FooterRow.Cells[5].Text) - double.Parse(GridView2.FooterRow.Cells[8].Text)).ToString("N2", new CultureInfo("bn-BD"));
                    Label34.Text = GridView2.FooterRow.Cells[7].Text;
                    TextBox12.Text = "0";
                    Label31.Text = Math.Round((double.Parse(GridView2.FooterRow.Cells[5].Text) + double.Parse(Label34.Text) - double.Parse(GridView2.FooterRow.Cells[8].Text)), 0).ToString();
                    TextBox14.Text = Label31.Text;
                    Label31.Text = double.Parse(Label31.Text).ToString("N2", new CultureInfo("bn-BD"));

                    TextBox2.Focus();
                    TextBox2.Text = "";
                    TextBox3.Text = "";
                    TextBox4.Text = "";
                    TextBox5.Text = "";
                }
                else
                {
                    var alertScript = "alert('Not found!...')";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    TextBox2.Focus();
                    TextBox2.Text = "";
                    TextBox3.Text = "";
                    TextBox4.Text = "";
                    TextBox5.Text = "";
                }
            }
        }
        protected void TextBox25_TextChanged(object sender, EventArgs e)
        {
            if (TextBox25.Text == "0" || TextBox25.Text == "")
            {
                TextBox25.Text = "0";
                TextBox7.Focus();
                return;
            }
            if (GridView2.Rows.Count > 0)
            {
                TextBox6.Text = GridView2.FooterRow.Cells[5].Text;
                TextBox7.Text = (double.Parse(TextBox6.Text) * (double.Parse(TextBox25.Text) / 100)).ToString("N2", new CultureInfo("bn-BD"));
                TextBox8.Text = GridView2.FooterRow.Cells[8].Text;
                TextBox9.Text = (double.Parse(GridView2.FooterRow.Cells[5].Text) - double.Parse(GridView2.FooterRow.Cells[8].Text) - double.Parse(TextBox7.Text)).ToString("N2", new CultureInfo("bn-BD"));
                TextBox13.Text = "0";
                Label34.Text = GridView2.FooterRow.Cells[7].Text;
                TextBox12.Text = "0";
                Label31.Text = Math.Round(double.Parse(GridView2.FooterRow.Cells[5].Text) + double.Parse(Label34.Text) - double.Parse(GridView2.FooterRow.Cells[8].Text) - double.Parse(TextBox7.Text) - double.Parse(TextBox12.Text), 0).ToString("N2", new CultureInfo("bn-BD"));
                TextBox14.Text = Math.Round(double.Parse(GridView2.FooterRow.Cells[5].Text) + double.Parse(Label34.Text) - double.Parse(GridView2.FooterRow.Cells[8].Text) - double.Parse(TextBox7.Text) - double.Parse(TextBox12.Text), 0).ToString();
                Label31.Text = double.Parse(Label31.Text).ToString("N2", new CultureInfo("bn-BD"));
                TextBox14.Focus();
            }
        }
        protected void BindGrid()
        {
            totalQuantity = 0;
            totalPrice = 0.00;
            vatAmount = 0.00;
            discountAmount = 0.00;
            GridView2.DataSource = ViewState["dt"] as DataTable;
            GridView2.DataBind();
        }
        protected void GridView2_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Text = (e.Row.RowIndex + 1).ToString();
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;

                e.Row.Cells[7].Text = Math.Round((double.Parse(e.Row.Cells[5].Text) * (double.Parse(e.Row.Cells[6].Text) / 100)), 2).ToString();

                totalQuantity = totalQuantity + Convert.ToDouble(e.Row.Cells[4].Text);
                totalPrice = totalPrice + Convert.ToDouble(e.Row.Cells[5].Text);
                vatAmount = vatAmount + Convert.ToDouble(e.Row.Cells[7].Text);
                discountAmount = discountAmount + Convert.ToDouble(e.Row.Cells[8].Text);
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;

                e.Row.Cells[3].Text = "Total: ";
                e.Row.Cells[4].Text = totalQuantity.ToString();
                e.Row.Cells[5].Text = totalPrice.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[7].Text = vatAmount.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[8].Text = discountAmount.ToString("N2", new CultureInfo("bn-BD"));

                e.Row.Cells[3].CssClass = "text-right font-weight-bold";
                e.Row.Cells[4].CssClass = "text-right font-weight-bold";
                e.Row.Cells[5].CssClass = "text-right font-weight-bold";
                e.Row.Cells[7].CssClass = "text-right font-weight-bold";
                e.Row.Cells[8].CssClass = "text-right font-weight-bold";
            }
        }
        protected void GridView2_PreRender(object sender, EventArgs e)
        {
            GridView gv = (GridView)sender;
            if ((gv.ShowHeader == true && gv.Rows.Count > 0)
                || (gv.ShowHeaderWhenEmpty == true))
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
            GridViewRow row = (sender as LinkButton).NamingContainer as GridViewRow;
            DataTable dt = ViewState["dt"] as DataTable;
            dt.Rows.RemoveAt(row.RowIndex);
            ViewState["dt"] = dt;
            BindGrid();
        }
        //Cash Discount Chnage Event
        protected void TextBox7_TextChanged(object sender, EventArgs e)
        {
            if (TextBox7.Text == "0")
            {
                TextBox7.Text = "0";
                TextBox14.Focus();
                return;
            }
            if (GridView2.Rows.Count > 0)
            {
                TextBox6.Text = GridView2.FooterRow.Cells[5].Text;
                TextBox8.Text = GridView2.FooterRow.Cells[8].Text;
                TextBox9.Text = (double.Parse(GridView2.FooterRow.Cells[5].Text) - double.Parse(GridView2.FooterRow.Cells[8].Text) - double.Parse(TextBox7.Text)).ToString("N2", new CultureInfo("bn-BD"));
                Label34.Text = GridView2.FooterRow.Cells[7].Text;
                TextBox12.Text = "0";
                TextBox13.Text = "0";
                Label31.Text = Math.Round(double.Parse(GridView2.FooterRow.Cells[5].Text) + double.Parse(Label34.Text) - double.Parse(GridView2.FooterRow.Cells[8].Text) - double.Parse(TextBox7.Text), 0).ToString();
                TextBox14.Text = Label31.Text;
                Label31.Text = double.Parse(Label31.Text).ToString("N2", new CultureInfo("bn-BD"));
                TextBox14.Focus();
            }
        }
        //Receive Amount Change Event
        protected void TextBox14_TextChanged(object sender, EventArgs e)
        {
            if (BaseClass.NumericHelper.Val(TextBox14.Text) > 0 && BaseClass.NumericHelper.Val(TextBox14.Text) >= BaseClass.NumericHelper.Val(Label31.Text))
            {
                Label24.Text = (double.Parse(TextBox14.Text) - double.Parse(Label31.Text)).ToString();
                Label24.Text = double.Parse(Label24.Text).ToString("N2", new CultureInfo("bn-BD"));
                DropDownList4.Focus();
            }
            else
            {
                Label24.Text = "0";
                TextBox14.Focus();
            }
        }
        //Payment Mode Change Event
        protected void DropDownList4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList4.SelectedValue == "2")
            {
                MFSHide.Visible = true;
                CardHide.Visible = false;
                ChequeHide1.Visible = false;
                ChequeHide2.Visible = false;
                ChequeHide3.Visible = false;
                DropDownList8.Focus();
            }
            else if (DropDownList4.SelectedValue == "3")
            {
                MFSHide.Visible = false;
                CardHide.Visible = true;
                ChequeHide1.Visible = false;
                ChequeHide2.Visible = false;
                ChequeHide3.Visible = false;
                DropDownList9.Focus();
            }
            else if (DropDownList4.SelectedValue == "5")
            {
                MFSHide.Visible = false;
                CardHide.Visible = false;
                ChequeHide1.Visible = true;
                ChequeHide2.Visible = true;
                ChequeHide3.Visible = true;
                DropDownList5.Focus();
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
        //Save Sale Bill
        protected void Button5_Click(object sender, EventArgs e)
        {
            if (GridView1.Rows[0].Cells[0].Text == "1")
            {
                if (double.Parse(Label31.Text) != double.Parse(TextBox14.Text))
                {
                    var alertScript = "alert('Grand Total & Receive Amount must be equal for Cash Customer...')";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    return;
                }
            }
            if (DropDownList2.SelectedItem.Text != (Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)).Year).ToString())
            {
                var alertScript = "alert('Bill Date must be in business year!...')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }
            SqlParameter[] sp111 =
            {
                new SqlParameter("id", SqlDbType.BigInt) {Value= Session["edit_sale_bill_id"].ToString()},
            };
            string s_inv_no = dbConnection.GetColumnVal("select s_inv_no from sales where id=@id", "s_inv_no", sp111);
            int count = 0;

            //Customer Payments

            long customerpayment_id = 0;
            if (BaseClass.NumericHelper.Val(TextBox14.Text) > 0)
            {
                SqlParameter[] spz111 =
                {
                    new SqlParameter("sale_id", SqlDbType.BigInt) {Value= Session["edit_sale_bill_id"].ToString()},
                };
                customerpayment_id = long.Parse(dbConnection.GetColumnVal("select top 1 customerpayment_id from customerpaymentdetails where sale_id=@sale_id", "customerpayment_id", spz111));
            }

            //Jouranl Entry

            SqlParameter[] sp112 =
            {
                new SqlParameter("sale_id", SqlDbType.BigInt) {Value=Session["edit_sale_bill_id"].ToString()},
            };
            string vchno = dbConnection.GetColumnVal("select vchno as vchno from journalposts where sale_id=@sale_id", "vchno", sp112);

            SqlParameter[] sp112_1 =
             {
                new SqlParameter("sale_id", SqlDbType.BigInt) {Value=Session["edit_sale_bill_id"].ToString()},
            };
            string journalpost_id = dbConnection.GetColumnVal("select id from journalposts where sale_id=@sale_id", "id", sp112_1);

            if (GridView1.Rows.Count < 1 && GridView2.Rows.Count < 1)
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
                strnewrecord = @"update sales set s_inv_no=@s_inv_no,customer_id=@customer_id,fyear_id=@fyear_id,branch_id=@branch_id,bill_date=@bill_date,bill_amount=@bill_amount,vat_amount=@vat_amount,cash_discount=@cash_discount,product_discount=@product_discount,coupon_code=@coupon_code,coupon_amount=@coupon_amount,total_amount=@total_amount,receive_amount=@receive_amount,fin_year=@fin_year,fin_year_month=@fin_year_month,sr_id=@sr_id,sale_from=@sale_from,exchange_status=@exchange_status,exchange_details=@exchange_details,transport_cost=@transport_cost,user_id=@user_id,updated_at=getdate() where id=@id";
                SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@s_inv_no", s_inv_no);
                myCommand.Parameters.AddWithValue("@customer_id", GridView1.Rows[0].Cells[0].Text);
                myCommand.Parameters.AddWithValue("@fyear_id", DropDownList2.SelectedValue);
                myCommand.Parameters.AddWithValue("@branch_id", DropDownList3.SelectedValue);
                myCommand.Parameters.AddWithValue("@bill_date", Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)));
                myCommand.Parameters.AddWithValue("@bill_amount", GridView2.FooterRow.Cells[5].Text);
                myCommand.Parameters.AddWithValue("@vat_amount", BaseClass.NumericHelper.Val(Label34.Text));
                myCommand.Parameters.AddWithValue("@cash_discount", BaseClass.NumericHelper.Val(TextBox7.Text));
                myCommand.Parameters.AddWithValue("@product_discount", GridView2.FooterRow.Cells[8].Text);
                myCommand.Parameters.AddWithValue("@coupon_code", TextBox11.Text);
                myCommand.Parameters.AddWithValue("@coupon_amount", BaseClass.NumericHelper.Val(TextBox12.Text));
                myCommand.Parameters.AddWithValue("@total_amount", BaseClass.NumericHelper.Val(Label31.Text));
                myCommand.Parameters.AddWithValue("@receive_amount", BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text));
                myCommand.Parameters.AddWithValue("@fin_year", (Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)).Year).ToString());
                myCommand.Parameters.AddWithValue("@fin_year_month", (Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)).Month).ToString());
                myCommand.Parameters.AddWithValue("@sr_id", DropDownList7.SelectedValue);
                myCommand.Parameters.AddWithValue("@sale_from", DropDownList12.SelectedValue);
                if (CheckBox2.Checked)
                {
                    myCommand.Parameters.AddWithValue("@exchange_status", "1");
                }
                else
                {
                    myCommand.Parameters.AddWithValue("@exchange_status", "0");
                }
                myCommand.Parameters.AddWithValue("@exchange_details", TextBox22.Text);
                myCommand.Parameters.AddWithValue("@transport_cost", BaseClass.NumericHelper.Val(TextBox10.Text));
                myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                myCommand.Parameters.AddWithValue("@id", Session["edit_sale_bill_id"].ToString());
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from saledetails where sale_id=@sale_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@sale_id", Session["edit_sale_bill_id"].ToString());
                myCommand.ExecuteNonQuery();

                for (int i = 0; i < GridView2.Rows.Count; i++)
                {
                    strnewrecord = "";
                    strnewrecord = @"insert into saledetails (sale_id,branch_id,customer_id,bill_date,product_id,quantity,rate,price,vat,vat_amount,discount,from_where) 
                                values (@sale_id,@branch_id,@customer_id,@bill_date,@product_id,@quantity,@rate,@price,@vat,@vat_amount,@discount,@from_where)";
                    myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@sale_id", Session["edit_sale_bill_id"].ToString());
                    myCommand.Parameters.AddWithValue("@branch_id", branch_id);
                    myCommand.Parameters.AddWithValue("@customer_id", GridView1.Rows[0].Cells[0].Text);
                    myCommand.Parameters.AddWithValue("@bill_date", Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)));
                    myCommand.Parameters.AddWithValue("@product_id", GridView2.Rows[i].Cells[9].Text);
                    myCommand.Parameters.AddWithValue("@quantity", GridView2.Rows[i].Cells[4].Text);
                    myCommand.Parameters.AddWithValue("@rate", GridView2.Rows[i].Cells[3].Text);
                    myCommand.Parameters.AddWithValue("@price", GridView2.Rows[i].Cells[5].Text);
                    myCommand.Parameters.AddWithValue("@vat", GridView2.Rows[i].Cells[6].Text);
                    myCommand.Parameters.AddWithValue("@vat_amount", GridView2.Rows[i].Cells[7].Text);
                    myCommand.Parameters.AddWithValue("@discount", GridView2.Rows[i].Cells[8].Text);
                    myCommand.Parameters.AddWithValue("@from_where", "1");
                    myCommand.ExecuteNonQuery();
                }
                //Customer Payment Entry
                if (BaseClass.NumericHelper.Val(TextBox14.Text) > 0)
                {
                    strnewrecord = "";
                    strnewrecord = @"update customerpayments set customer_id=@customer_id,branch_id=@branch_id,payment_mode=@payment_mode,payment_amount=@payment_amount,discount_amount=@discount_amount,payment_date=@payment_date,mfs_type=@mfs_type,card_type=@card_type,bank_id=@bank_id,cheque_no=@cheque_no,cheque_date=@cheque_date,payment_remarks=@payment_remarks,delivered_by=@delivered_by,payment_status=@payment_status,fin_year=@fin_year,remarks=@remarks,user_id=@user_id where id=@id";
                    myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@customer_id", GridView1.Rows[0].Cells[0].Text);
                    myCommand.Parameters.AddWithValue("@branch_id", DropDownList3.SelectedValue);
                    myCommand.Parameters.AddWithValue("@payment_mode", DropDownList4.SelectedValue);
                    myCommand.Parameters.AddWithValue("@payment_amount", BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text));
                    myCommand.Parameters.AddWithValue("@discount_amount", "0");
                    myCommand.Parameters.AddWithValue("@payment_date", Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)));
                    if (MFSHide.Visible == false)
                    {
                        myCommand.Parameters.AddWithValue("@mfs_type", "0");
                    }
                    else
                    {
                        myCommand.Parameters.AddWithValue("@mfs_type", DropDownList8.SelectedValue);
                    }
                    if (CardHide.Visible == false)
                    {
                        myCommand.Parameters.AddWithValue("@card_type", "0");
                    }
                    else
                    {
                        myCommand.Parameters.AddWithValue("@card_type", DropDownList9.SelectedValue);
                    }
                    myCommand.Parameters.AddWithValue("@bank_id", DropDownList5.SelectedValue);
                    myCommand.Parameters.AddWithValue("@cheque_no", TextBox15.Text);
                    if (TextBox16.Text == "")
                    {
                        myCommand.Parameters.AddWithValue("@cheque_date", DBNull.Value);
                    }
                    else
                    {
                        myCommand.Parameters.AddWithValue("@cheque_date", Convert.ToDateTime(myBaseClass.getdate(TextBox16.Text)));
                    }
                    myCommand.Parameters.AddWithValue("@payment_remarks", TextBox26.Text);
                    myCommand.Parameters.AddWithValue("@delivered_by", DropDownList11.SelectedValue);
                    if (DropDownList4.SelectedValue == "1" || DropDownList4.SelectedValue == "2" || DropDownList4.SelectedValue == "3" || DropDownList4.SelectedValue == "4")
                    {
                        myCommand.Parameters.AddWithValue("@payment_status", 1);
                    }
                    else
                    {
                        myCommand.Parameters.AddWithValue("@payment_status", 2);
                    }
                    myCommand.Parameters.AddWithValue("@fin_year", DropDownList2.SelectedValue);
                    myCommand.Parameters.AddWithValue("@remarks", DBNull.Value);
                    myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                    myCommand.Parameters.AddWithValue("@id", customerpayment_id);
                    myCommand.ExecuteNonQuery();

                    strnewrecord = "";
                    strnewrecord = strnewrecord + "delete from customerpaymentdetails where sale_id=@sale_id";
                    myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@sale_id", Session["edit_sale_bill_id"].ToString());
                    myCommand.ExecuteNonQuery();

                    strnewrecord = "";
                    strnewrecord = @"insert into customerpaymentdetails (customerpayment_id,sale_id,amount,status) 
                                values (@vendorpayment_id,@sale_id,@amount,@status)";
                    myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@vendorpayment_id", customerpayment_id);
                    myCommand.Parameters.AddWithValue("@sale_id", Session["edit_sale_bill_id"].ToString());
                    myCommand.Parameters.AddWithValue("@amount", BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text));
                    if (DropDownList4.SelectedValue == "1" || DropDownList4.SelectedValue == "2" || DropDownList4.SelectedValue == "3" || DropDownList4.SelectedValue == "4")
                    {
                        myCommand.Parameters.AddWithValue("@status", 1);
                    }
                    else
                    {
                        myCommand.Parameters.AddWithValue("@status", 2);
                    }
                    myCommand.ExecuteNonQuery();
                }

                //Journal Entry

                double discount = BaseClass.NumericHelper.Val(TextBox7.Text) + BaseClass.NumericHelper.Val(GridView2.FooterRow.Cells[8].Text) + BaseClass.NumericHelper.Val(TextBox12.Text);
                double vat = BaseClass.NumericHelper.Val(Label34.Text);

                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from journalpostdetails where journalpost_id=@journalpost_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@journalpost_id", journalpost_id);
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = @"update journalposts set fyear_id=@fyear_id,branch_id=@branch_id,vchno=@vchno,vchdate=@vchdate,vchtype_id=@vchtype_id,debit=@debit,credit=@credit,fromwhere=@fromwhere,sale_id=@sale_id,user_id=@user_id where id=@id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@fyear_id", DropDownList2.SelectedValue);
                myCommand.Parameters.AddWithValue("@branch_id", DropDownList3.SelectedValue);
                myCommand.Parameters.AddWithValue("@vchno", vchno);
                myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox1.Text));
                myCommand.Parameters.AddWithValue("@vchtype_id", vchtype);
                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(Label31.Text));
                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(Label31.Text));
                myCommand.Parameters.AddWithValue("@fromwhere", "3");
                myCommand.Parameters.AddWithValue("@sale_id", Session["edit_sale_bill_id"].ToString());
                myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                myCommand.Parameters.AddWithValue("@id", journalpost_id);
                myCommand.ExecuteNonQuery();

                List<string> _list = new List<string>();
                _list.Clear();

                if (BaseClass.NumericHelper.Val(Label31.Text) > (BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text)))
                {
                    if (discount > 0 && vat > 0)
                    {
                        _list.Add(debitCashInHand);
                        _list.Add(debitDiscountOnSale);
                        _list.Add(debitAccountReceivable);
                        _list.Add(creditPartSale);
                        _list.Add(creditVATonPartSale);
                        int loop = 0;
                        foreach (var item in _list)
                        {
                            loop = loop + 1;

                            string ditype = dbConnection.GetColumnValWithoutParameter("select ditype from chartofaccounts where accno='" + item + "'", "ditype");
                            string whereto = dbConnection.GetColumnValWithoutParameter("select whereto from chartofaccounts where accno='" + item + "'", "whereto");
                            string accid = dbConnection.GetColumnValWithoutParameter("select id from chartofaccounts where accno='" + item + "'", "id");

                            strnewrecord = "";
                            strnewrecord = @"insert into journalpostdetails (fyear_id,branch_id,journalpost_id,chartofaccount_id,vchno,vchdate,vchtype_id,debit,credit,ditype,whereto,fromwhere,sale_id) 
                                values (@fyear_id,@branch_id,@journalpost_id,@chartofaccount_id,@vchno,@vchdate,@vchtype_id,@debit,@credit,@ditype,@whereto,@fromwhere,@sale_id)";
                            myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@fyear_id", DropDownList2.SelectedValue);
                            myCommand.Parameters.AddWithValue("@branch_id", branch_id);
                            myCommand.Parameters.AddWithValue("@journalpost_id", journalpost_id);
                            myCommand.Parameters.AddWithValue("@chartofaccount_id", accid);
                            myCommand.Parameters.AddWithValue("@vchno", vchno);
                            myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox1.Text));
                            myCommand.Parameters.AddWithValue("@vchtype_id", vchtype);
                            //Cash In Hand
                            if (loop == 1)
                            {
                                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text));
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Discount
                            else if (loop == 2)
                            {
                                myCommand.Parameters.AddWithValue("@debit", discount);
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Account Receivable
                            else if (loop == 3)
                            {
                                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(Label31.Text) - (BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text)));
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Spare Parts Sale
                            else if (loop == 4)
                            {
                                myCommand.Parameters.AddWithValue("@debit", "0");
                                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(GridView2.FooterRow.Cells[5].Text));
                            }
                            //VAT on Spare Parts
                            else
                            {
                                myCommand.Parameters.AddWithValue("@debit", 0);
                                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(Label34.Text));
                            }
                            myCommand.Parameters.AddWithValue("@ditype", ditype);
                            myCommand.Parameters.AddWithValue("@whereto", whereto);
                            myCommand.Parameters.AddWithValue("@fromwhere", "3");
                            myCommand.Parameters.AddWithValue("@sale_id", Session["edit_sale_bill_id"].ToString());
                            myCommand.ExecuteNonQuery();
                        }
                    }
                    else if (discount > 0)
                    {
                        _list.Add(debitCashInHand);
                        _list.Add(debitDiscountOnSale);
                        _list.Add(debitAccountReceivable);
                        _list.Add(creditPartSale);
                        int loop = 0;
                        foreach (var item in _list)
                        {
                            loop = loop + 1;

                            string ditype = dbConnection.GetColumnValWithoutParameter("select ditype from chartofaccounts where accno='" + item + "'", "ditype");
                            string whereto = dbConnection.GetColumnValWithoutParameter("select whereto from chartofaccounts where accno='" + item + "'", "whereto");
                            string accid = dbConnection.GetColumnValWithoutParameter("select id from chartofaccounts where accno='" + item + "'", "id");

                            strnewrecord = "";
                            strnewrecord = @"insert into journalpostdetails (fyear_id,branch_id,journalpost_id,chartofaccount_id,vchno,vchdate,vchtype_id,debit,credit,ditype,whereto,fromwhere,sale_id) 
                                values (@fyear_id,@branch_id,@journalpost_id,@chartofaccount_id,@vchno,@vchdate,@vchtype_id,@debit,@credit,@ditype,@whereto,@fromwhere,@sale_id)";
                            myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@fyear_id", DropDownList2.SelectedValue);
                            myCommand.Parameters.AddWithValue("@branch_id", branch_id);
                            myCommand.Parameters.AddWithValue("@journalpost_id", journalpost_id);
                            myCommand.Parameters.AddWithValue("@chartofaccount_id", accid);
                            myCommand.Parameters.AddWithValue("@vchno", vchno);
                            myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox1.Text));
                            myCommand.Parameters.AddWithValue("@vchtype_id", vchtype);
                            //Cash In Hand
                            if (loop == 1)
                            {
                                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text));
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Discount
                            else if (loop == 2)
                            {
                                myCommand.Parameters.AddWithValue("@debit", discount);
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Account Receivable
                            else if (loop == 3)
                            {
                                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(Label31.Text) - (BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text)));
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Spare Parts Sale
                            else
                            {
                                myCommand.Parameters.AddWithValue("@debit", "0");
                                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(GridView2.FooterRow.Cells[5].Text));
                            }
                            myCommand.Parameters.AddWithValue("@ditype", ditype);
                            myCommand.Parameters.AddWithValue("@whereto", whereto);
                            myCommand.Parameters.AddWithValue("@fromwhere", "3");
                            myCommand.Parameters.AddWithValue("@sale_id", Session["edit_sale_bill_id"].ToString());
                            myCommand.ExecuteNonQuery();
                        }
                    }
                    else if (vat > 0)
                    {
                        _list.Add(debitCashInHand);
                        _list.Add(debitAccountReceivable);
                        _list.Add(creditPartSale);
                        _list.Add(creditVATonPartSale);
                        int loop = 0;
                        foreach (var item in _list)
                        {
                            loop = loop + 1;

                            string ditype = dbConnection.GetColumnValWithoutParameter("select ditype from chartofaccounts where accno='" + item + "'", "ditype");
                            string whereto = dbConnection.GetColumnValWithoutParameter("select whereto from chartofaccounts where accno='" + item + "'", "whereto");
                            string accid = dbConnection.GetColumnValWithoutParameter("select id from chartofaccounts where accno='" + item + "'", "id");

                            strnewrecord = "";
                            strnewrecord = @"insert into journalpostdetails (fyear_id,branch_id,journalpost_id,chartofaccount_id,vchno,vchdate,vchtype_id,debit,credit,ditype,whereto,fromwhere,sale_id) 
                                values (@fyear_id,@branch_id,@journalpost_id,@chartofaccount_id,@vchno,@vchdate,@vchtype_id,@debit,@credit,@ditype,@whereto,@fromwhere,@sale_id)";
                            myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@fyear_id", DropDownList2.SelectedValue);
                            myCommand.Parameters.AddWithValue("@branch_id", branch_id);
                            myCommand.Parameters.AddWithValue("@journalpost_id", journalpost_id);
                            myCommand.Parameters.AddWithValue("@chartofaccount_id", accid);
                            myCommand.Parameters.AddWithValue("@vchno", vchno);
                            myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox1.Text));
                            myCommand.Parameters.AddWithValue("@vchtype_id", vchtype);
                            //Cash In Hand
                            if (loop == 1)
                            {
                                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text));
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Account Receivable
                            else if (loop == 2)
                            {
                                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(Label31.Text) - (BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text)));
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Spare Parts Sale
                            else if (loop == 3)
                            {
                                myCommand.Parameters.AddWithValue("@debit", "0");
                                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(GridView2.FooterRow.Cells[5].Text));
                            }
                            //VAT on Spare Parts
                            else
                            {
                                myCommand.Parameters.AddWithValue("@debit", 0);
                                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(Label34.Text));
                            }
                            myCommand.Parameters.AddWithValue("@ditype", ditype);
                            myCommand.Parameters.AddWithValue("@whereto", whereto);
                            myCommand.Parameters.AddWithValue("@fromwhere", "3");
                            myCommand.Parameters.AddWithValue("@sale_id", Session["edit_sale_bill_id"].ToString());
                            myCommand.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        _list.Add(debitCashInHand);
                        _list.Add(debitAccountReceivable);
                        _list.Add(creditPartSale);
                        int loop = 0;
                        foreach (var item in _list)
                        {
                            loop = loop + 1;

                            string ditype = dbConnection.GetColumnValWithoutParameter("select ditype from chartofaccounts where accno='" + item + "'", "ditype");
                            string whereto = dbConnection.GetColumnValWithoutParameter("select whereto from chartofaccounts where accno='" + item + "'", "whereto");
                            string accid = dbConnection.GetColumnValWithoutParameter("select id from chartofaccounts where accno='" + item + "'", "id");

                            strnewrecord = "";
                            strnewrecord = @"insert into journalpostdetails (fyear_id,branch_id,journalpost_id,chartofaccount_id,vchno,vchdate,vchtype_id,debit,credit,ditype,whereto,fromwhere,sale_id) 
                                values (@fyear_id,@branch_id,@journalpost_id,@chartofaccount_id,@vchno,@vchdate,@vchtype_id,@debit,@credit,@ditype,@whereto,@fromwhere,@sale_id)";
                            myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@fyear_id", DropDownList2.SelectedValue);
                            myCommand.Parameters.AddWithValue("@branch_id", branch_id);
                            myCommand.Parameters.AddWithValue("@journalpost_id", journalpost_id);
                            myCommand.Parameters.AddWithValue("@chartofaccount_id", accid);
                            myCommand.Parameters.AddWithValue("@vchno", vchno);
                            myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox1.Text));
                            myCommand.Parameters.AddWithValue("@vchtype_id", vchtype);
                            //Cash In Hand
                            if (loop == 1)
                            {
                                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text));
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Account Receivable
                            else if (loop == 2)
                            {
                                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(Label31.Text) - (BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text)));
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Spare Parts Sale
                            else
                            {
                                myCommand.Parameters.AddWithValue("@debit", "0");
                                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(GridView2.FooterRow.Cells[5].Text));
                            }
                            myCommand.Parameters.AddWithValue("@ditype", ditype);
                            myCommand.Parameters.AddWithValue("@whereto", whereto);
                            myCommand.Parameters.AddWithValue("@fromwhere", "3");
                            myCommand.Parameters.AddWithValue("@sale_id", Session["edit_sale_bill_id"].ToString());
                            myCommand.ExecuteNonQuery();
                        }
                    }
                }
                else
                {
                    if (discount > 0 && vat > 0)
                    {
                        _list.Add(debitCashInHand);
                        _list.Add(debitDiscountOnSale);
                        _list.Add(creditPartSale);
                        _list.Add(creditVATonPartSale);
                        int loop = 0;
                        foreach (var item in _list)
                        {
                            loop = loop + 1;

                            string ditype = dbConnection.GetColumnValWithoutParameter("select ditype from chartofaccounts where accno='" + item + "'", "ditype");
                            string whereto = dbConnection.GetColumnValWithoutParameter("select whereto from chartofaccounts where accno='" + item + "'", "whereto");
                            string accid = dbConnection.GetColumnValWithoutParameter("select id from chartofaccounts where accno='" + item + "'", "id");

                            strnewrecord = "";
                            strnewrecord = @"insert into journalpostdetails (fyear_id,branch_id,journalpost_id,chartofaccount_id,vchno,vchdate,vchtype_id,debit,credit,ditype,whereto,fromwhere,sale_id) 
                                values (@fyear_id,@branch_id,@journalpost_id,@chartofaccount_id,@vchno,@vchdate,@vchtype_id,@debit,@credit,@ditype,@whereto,@fromwhere,@sale_id)";
                            myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@fyear_id", DropDownList2.SelectedValue);
                            myCommand.Parameters.AddWithValue("@branch_id", branch_id);
                            myCommand.Parameters.AddWithValue("@journalpost_id", journalpost_id);
                            myCommand.Parameters.AddWithValue("@chartofaccount_id", accid);
                            myCommand.Parameters.AddWithValue("@vchno", vchno);
                            myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox1.Text));
                            myCommand.Parameters.AddWithValue("@vchtype_id", vchtype);
                            //Cash In Hand
                            if (loop == 1)
                            {
                                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text));
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Discount
                            else if (loop == 2)
                            {
                                myCommand.Parameters.AddWithValue("@debit", discount);
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Spare Parts Sale
                            else if (loop == 3)
                            {
                                myCommand.Parameters.AddWithValue("@debit", "0");
                                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(GridView2.FooterRow.Cells[5].Text));
                            }
                            //VAT on Spare Parts
                            else
                            {
                                myCommand.Parameters.AddWithValue("@debit", 0);
                                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(Label34.Text));
                            }
                            myCommand.Parameters.AddWithValue("@ditype", ditype);
                            myCommand.Parameters.AddWithValue("@whereto", whereto);
                            myCommand.Parameters.AddWithValue("@fromwhere", "3");
                            myCommand.Parameters.AddWithValue("@sale_id", Session["edit_sale_bill_id"].ToString());
                            myCommand.ExecuteNonQuery();
                        }
                    }
                    else if (discount > 0)
                    {
                        _list.Add(debitCashInHand);
                        _list.Add(debitDiscountOnSale);
                        _list.Add(creditPartSale);
                        int loop = 0;
                        foreach (var item in _list)
                        {
                            loop = loop + 1;

                            string ditype = dbConnection.GetColumnValWithoutParameter("select ditype from chartofaccounts where accno='" + item + "'", "ditype");
                            string whereto = dbConnection.GetColumnValWithoutParameter("select whereto from chartofaccounts where accno='" + item + "'", "whereto");
                            string accid = dbConnection.GetColumnValWithoutParameter("select id from chartofaccounts where accno='" + item + "'", "id");

                            strnewrecord = "";
                            strnewrecord = @"insert into journalpostdetails (fyear_id,branch_id,journalpost_id,chartofaccount_id,vchno,vchdate,vchtype_id,debit,credit,ditype,whereto,fromwhere,sale_id) 
                                values (@fyear_id,@branch_id,@journalpost_id,@chartofaccount_id,@vchno,@vchdate,@vchtype_id,@debit,@credit,@ditype,@whereto,@fromwhere,@sale_id)";
                            myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@fyear_id", DropDownList2.SelectedValue);
                            myCommand.Parameters.AddWithValue("@branch_id", branch_id);
                            myCommand.Parameters.AddWithValue("@journalpost_id", journalpost_id);
                            myCommand.Parameters.AddWithValue("@chartofaccount_id", accid);
                            myCommand.Parameters.AddWithValue("@vchno", vchno);
                            myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox1.Text));
                            myCommand.Parameters.AddWithValue("@vchtype_id", vchtype);
                            //Cash In Hand
                            if (loop == 1)
                            {
                                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text));
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Discount
                            else if (loop == 2)
                            {
                                myCommand.Parameters.AddWithValue("@debit", discount);
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Spare Parts Sale
                            else
                            {
                                myCommand.Parameters.AddWithValue("@debit", "0");
                                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(GridView2.FooterRow.Cells[5].Text));
                            }
                            myCommand.Parameters.AddWithValue("@ditype", ditype);
                            myCommand.Parameters.AddWithValue("@whereto", whereto);
                            myCommand.Parameters.AddWithValue("@fromwhere", "3");
                            myCommand.Parameters.AddWithValue("@sale_id", Session["edit_sale_bill_id"].ToString());
                            myCommand.ExecuteNonQuery();
                        }
                    }
                    else if (vat > 0)
                    {
                        _list.Add(debitCashInHand);
                        _list.Add(creditPartSale);
                        _list.Add(creditVATonPartSale);
                        int loop = 0;
                        foreach (var item in _list)
                        {
                            loop = loop + 1;

                            string ditype = dbConnection.GetColumnValWithoutParameter("select ditype from chartofaccounts where accno='" + item + "'", "ditype");
                            string whereto = dbConnection.GetColumnValWithoutParameter("select whereto from chartofaccounts where accno='" + item + "'", "whereto");
                            string accid = dbConnection.GetColumnValWithoutParameter("select id from chartofaccounts where accno='" + item + "'", "id");

                            strnewrecord = "";
                            strnewrecord = @"insert into journalpostdetails (fyear_id,branch_id,journalpost_id,chartofaccount_id,vchno,vchdate,vchtype_id,debit,credit,ditype,whereto,fromwhere,sale_id) 
                                values (@fyear_id,@branch_id,@journalpost_id,@chartofaccount_id,@vchno,@vchdate,@vchtype_id,@debit,@credit,@ditype,@whereto,@fromwhere,@sale_id)";
                            myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@fyear_id", DropDownList2.SelectedValue);
                            myCommand.Parameters.AddWithValue("@branch_id", branch_id);
                            myCommand.Parameters.AddWithValue("@journalpost_id", journalpost_id);
                            myCommand.Parameters.AddWithValue("@chartofaccount_id", accid);
                            myCommand.Parameters.AddWithValue("@vchno", vchno);
                            myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox1.Text));
                            myCommand.Parameters.AddWithValue("@vchtype_id", vchtype);
                            //Cash In Hand
                            if (loop == 1)
                            {
                                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text));
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Spare Parts Sale
                            else if (loop == 2)
                            {
                                myCommand.Parameters.AddWithValue("@debit", "0");
                                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(GridView2.FooterRow.Cells[5].Text));
                            }
                            //VAT on Spare Parts
                            else
                            {
                                myCommand.Parameters.AddWithValue("@debit", 0);
                                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(Label34.Text));
                            }
                            myCommand.Parameters.AddWithValue("@ditype", ditype);
                            myCommand.Parameters.AddWithValue("@whereto", whereto);
                            myCommand.Parameters.AddWithValue("@fromwhere", "3");
                            myCommand.Parameters.AddWithValue("@sale_id", Session["edit_sale_bill_id"].ToString());
                            myCommand.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        _list.Add(debitCashInHand);
                        _list.Add(creditPartSale);
                        int loop = 0;
                        foreach (var item in _list)
                        {
                            loop = loop + 1;

                            string ditype = dbConnection.GetColumnValWithoutParameter("select ditype from chartofaccounts where accno='" + item + "'", "ditype");
                            string whereto = dbConnection.GetColumnValWithoutParameter("select whereto from chartofaccounts where accno='" + item + "'", "whereto");
                            string accid = dbConnection.GetColumnValWithoutParameter("select id from chartofaccounts where accno='" + item + "'", "id");

                            strnewrecord = "";
                            strnewrecord = @"insert into journalpostdetails (fyear_id,branch_id,journalpost_id,chartofaccount_id,vchno,vchdate,vchtype_id,debit,credit,ditype,whereto,fromwhere,sale_id) 
                                values (@fyear_id,@branch_id,@journalpost_id,@chartofaccount_id,@vchno,@vchdate,@vchtype_id,@debit,@credit,@ditype,@whereto,@fromwhere,@sale_id)";
                            myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@fyear_id", DropDownList2.SelectedValue);
                            myCommand.Parameters.AddWithValue("@branch_id", branch_id);
                            myCommand.Parameters.AddWithValue("@journalpost_id", journalpost_id);
                            myCommand.Parameters.AddWithValue("@chartofaccount_id", accid);
                            myCommand.Parameters.AddWithValue("@vchno", vchno);
                            myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox1.Text));
                            myCommand.Parameters.AddWithValue("@vchtype_id", vchtype);
                            //Cash In Hand
                            if (loop == 1)
                            {
                                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(TextBox14.Text) - BaseClass.NumericHelper.Val(Label24.Text));
                                myCommand.Parameters.AddWithValue("@credit", 0);
                            }
                            //Spare Parts Sale
                            else
                            {
                                myCommand.Parameters.AddWithValue("@debit", "0");
                                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(GridView2.FooterRow.Cells[5].Text));
                            }
                            myCommand.Parameters.AddWithValue("@ditype", ditype);
                            myCommand.Parameters.AddWithValue("@whereto", whereto);
                            myCommand.Parameters.AddWithValue("@fromwhere", "3");
                            myCommand.Parameters.AddWithValue("@sale_id", Session["edit_sale_bill_id"].ToString());
                            myCommand.ExecuteNonQuery();
                        }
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
            if (count > 0)
            {
                Refresh();
                Button6_Click(sender, e);
                CheckBox1.Checked = false;
                CheckBox1_CheckedChanged(sender, e);
                Print(Session["edit_sale_bill_id"].ToString());
            }
        }
        //Coupon Change Event
        protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox1.Checked)
            {
                CouponCode.Visible = true;
                CouponAmount.Visible = true;
            }
            else
            {
                CouponCode.Visible = false;
                CouponAmount.Visible = false;
            }
        }
        //CouponCode Change Event
        protected void TextBox11_TextChanged(object sender, EventArgs e)
        {
            double coupon_discount = 0.00D;
            SqlParameter[] sptxt11 =
            {
                new SqlParameter("@coupon_code", SqlDbType.NVarChar, 8) {Value = TextBox11.Text},
                new SqlParameter("@expired", SqlDbType.Date) {Value = DateTime.Now.ToString("yyyy/MM/dd")}
            };
            DataTable dt = dbConnection.GetDataTableWithParameter("select min_purchase,discount,discount_type,max_discount from coupondetails where coupon_code=@coupon_code and expired>=@expired", sptxt11);
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["discount_type"].ToString() == "1")
                {
                    if (BaseClass.NumericHelper.Val(TextBox6.Text) > 0 && BaseClass.NumericHelper.Val(TextBox6.Text) >= BaseClass.NumericHelper.Val(dt.Rows[0]["min_purchase"].ToString()))
                    {
                        double pre_final = double.Parse(TextBox6.Text) * (double.Parse(dt.Rows[0]["discount"].ToString()) / 100);
                        pre_final = Math.Round(pre_final, 2);
                        if (double.Parse(dt.Rows[0]["max_discount"].ToString()) > pre_final)
                        {
                            coupon_discount = pre_final;
                        }
                        else
                        {
                            coupon_discount = double.Parse(dt.Rows[0]["max_discount"].ToString());
                        }
                    }
                    else
                    {
                        coupon_discount = 0.00;
                    }
                }
                else
                {
                    coupon_discount = double.Parse(dt.Rows[0]["discount"].ToString());
                }
            }
            else
            {
                var alertScript = "alert('Invalid coupon code...')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                TextBox11.Text = "";
                TextBox12.Text = "";
                return;
            }
            TextBox12.Text = (Math.Floor(coupon_discount)).ToString();
            Label31.Text = Math.Round(double.Parse(GridView2.FooterRow.Cells[5].Text) + double.Parse(Label34.Text) - double.Parse(GridView2.FooterRow.Cells[8].Text) - double.Parse(TextBox7.Text) - double.Parse(TextBox12.Text), 0).ToString();
        }
        public void ClearData()
        {
            TextBox17.Text = "";
            TextBox18.Text = "";
            TextBox19.Text = "";
            TextBox20.Text = "";
        }
        public void Refresh()
        {
            DropDownList2.SelectedValue = "";
            TextBox1.Text = DateTime.Now.ToString("dd/MM/yyyy");
            DropDownList3.SelectedValue = "";
            branch_id = "";
            DropDownList3.Enabled = true;

            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";

            DataTable dt = ViewState["dt"] as DataTable;
            dt.Rows.Clear();
            ViewState["dt"] = dt;
            BindGrid();
            GridView2.DataSource = null;
            GridView2.DataBind();

            TextBox6.Text = "";
            TextBox7.Text = "";
            TextBox8.Text = "";
            TextBox9.Text = "";
            Label34.Text = "";
            TextBox11.Text = "";
            TextBox12.Text = "";
            Label31.Text = "";


            TextBox14.Text = "";
            DropDownList5.SelectedValue = "";
            DropDownList7.SelectedValue = "";
            TextBox15.Text = "";
            TextBox16.Text = "";

            ClearData();


        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter("select t1.id,t1.cont_no,t1.name,t1.address,t1.email_id,((case when (select sum(total_amount) from sales t2 where t2.customer_id=t1.id) is null then 0 else (select sum(t2.total_amount) from sales t2 where t2.customer_id=t1.id) end)-(case when (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id) is null then 0 else (select sum(t3.payment_amount) from customerpayments t3 where t3.customer_id=t1.id) end)) as previous_due from customers t1 where t1.id='" + hfCustomerId.Value + "'"), GridView1);
        }

        protected void CheckBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox2.Checked)
            {
                Label5.Visible = true;
                TextBox3.Visible = true;
                Button3.Visible = true;
            }
            else
            {
                Label5.Visible = false;
                TextBox3.Visible = false;
                Button3.Visible = false;
            }
        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            if (hfPartNo.Value != "")
            {
                if (DropDownList3.SelectedValue == "")
                {
                    var alertScript = "alert('Please, select branch!...')";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    DropDownList3.Focus();
                    txtPartNo.Text = "";
                    return;
                }
                else
                {
                    branch_id = DropDownList3.SelectedValue;
                    DropDownList3.Enabled = false;
                }

                SqlParameter[] spt2_2 =
                    {
                        new SqlParameter("@product_id",SqlDbType.BigInt) {Value=hfPartNo.Value},
                        new SqlParameter("@branch_id",SqlDbType.BigInt) {Value=branch_id},
                    };
                strnewrecord = "";
                strnewrecord = "select isnull(sum(quantity),0) as quantity from purchasedetails where product_id=@product_id and branch_id=@branch_id";
                string purchaseQuantity = dbConnection.GetColumnVal(strnewrecord, "quantity", spt2_2);
                if (purchaseQuantity == "")
                {
                    purchaseQuantity = "0";
                }
                SqlParameter[] spt2_3 =
                {
                        new SqlParameter("@product_id",SqlDbType.BigInt) {Value=hfPartNo.Value},
                        new SqlParameter("@branch_id",SqlDbType.BigInt) {Value=branch_id},
                    };
                strnewrecord = "";
                strnewrecord = "select isnull(sum(quantity),0) as quantity from saledetails where product_id=@product_id and branch_id=@branch_id";
                string saleQuantity = dbConnection.GetColumnVal(strnewrecord, "quantity", spt2_3);
                if (saleQuantity == "")
                {
                    saleQuantity = "0";
                }

                TextBox4.Text = (int.Parse(purchaseQuantity) - int.Parse(saleQuantity)).ToString();

                SqlParameter[] spb2_1 =
                {
                    new SqlParameter("@id", SqlDbType.BigInt) { Value = hfPartNo.Value },
                };
                strnewrecord = "";
                //strnewrecord = "select t1.id as product_id,(concat(t1.code,' - ',t1.name)) as product_info,(case when (select top 1 cast(t2.amount as decimal(10,2)) from vat t2 where t2.product_id=t1.id order by t2.id desc) is null then 0 else (select top 1 cast(t2.amount as decimal(10,2)) from vat t2 where t2.product_id=t1.id order by t2.id desc) end) as vat,(case when (select cast(t3.discount as decimal(10,2)) from productdiscounts t3 where t3.product_id=t1.id and CAST(GETDATE() AS date) >= t3.from_date and CAST(GETDATE() AS date) <= t3.to_date) is null then 0 else (select cast(t3.discount as decimal(10,2)) from productdiscounts t3 where t3.product_id=t1.id and CAST(GETDATE() AS date) >= t3.from_date and CAST(GETDATE() AS date) <= t3.to_date) end) as discount from products t1 where t1.code=@code";
                strnewrecord = "select t1.id as product_id,(concat(t1.part_no,' # ',t1.part_name)) as product_info,(case when (select top 1 cast(t2.amount as decimal(10,2)) from vat t2 where t2.product_id=t1.id order by t2.id desc) is null then 0 else (select top 1 cast(t2.amount as decimal(10,2)) from vat t2 where t2.product_id=t1.id order by t2.id desc) end) as vat,(case when (select cast(t3.discount as decimal(10,2)) from productdiscounts t3 where t3.product_id=t1.id and CAST(GETDATE() AS date) >= t3.from_date and CAST(GETDATE() AS date) <= t3.to_date) is null then 0 else (select cast(t3.discount as decimal(10,2)) from productdiscounts t3 where t3.product_id=t1.id and CAST(GETDATE() AS date) >= t3.from_date and CAST(GETDATE() AS date) <= t3.to_date) end) as discount from products t1 where t1.id=@id";
                DataTable dt1 = dbConnection.GetDataTableWithParameter(strnewrecord, spb2_1);
                if (dt1.Rows.Count > 0)
                {
                    string indexPos = "";
                    int indexQuantity = 0;
                    if (GridView2.Rows.Count > 0)
                    {
                        for (int i = 0; i < GridView2.Rows.Count; i++)
                        {
                            if (GridView2.Rows[i].Cells[GridView2.Rows[i].Cells.Count - 1].Text == dt1.Rows[0]["product_id"].ToString())
                            {
                                indexPos = i.ToString();
                                indexQuantity = int.Parse(GridView2.Rows[i].Cells[4].Text);
                            }
                        }
                    }
                    if ((int.Parse(TextBox5.Text) + indexQuantity) > int.Parse(TextBox4.Text))
                    {
                        var alertScript = "alert('Out of stock...')";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                        TextBox2.Focus();
                        TextBox2.Text = "";
                        TextBox3.Text = "";
                        TextBox4.Text = "";
                        TextBox5.Text = "";
                        return;
                    }
                    if (indexPos == "")
                    {
                        DataTable dt = ViewState["dt"] as DataTable;
                        dt.Rows.Add("", dt1.Rows[0]["product_info"].ToString(), TextBox3.Text, TextBox5.Text, (double.Parse(TextBox3.Text) * int.Parse(TextBox5.Text)), dt1.Rows[0]["vat"].ToString(), "", dt1.Rows[0]["discount"].ToString(), dt1.Rows[0]["product_id"].ToString());
                        ViewState["dt"] = dt;
                        BindGrid();
                    }
                    else
                    {
                        DataTable dt = ViewState["dt"] as DataTable;
                        dt.Rows.RemoveAt(int.Parse(indexPos));
                        ViewState["dt"] = dt;
                        BindGrid();

                        DataRow dr = dt.NewRow();
                        dr[0] = "";
                        dr[1] = dt1.Rows[0]["product_info"].ToString();
                        dr[2] = TextBox3.Text;
                        dr[3] = int.Parse(TextBox5.Text) + indexQuantity;
                        dr[4] = double.Parse(TextBox3.Text) * (int.Parse(TextBox5.Text) + indexQuantity);
                        dr[5] = dt1.Rows[0]["vat"].ToString();
                        dr[6] = "";
                        dr[7] = dt1.Rows[0]["discount"].ToString();
                        dr[8] = dt1.Rows[0]["product_id"].ToString();

                        dt.Rows.InsertAt(dr, int.Parse(indexPos));
                        ViewState["dt"] = dt;
                        BindGrid();
                    }

                    TextBox6.Text = "";
                    TextBox7.Text = "";
                    TextBox8.Text = "";
                    TextBox9.Text = "";
                    Label34.Text = "";
                    TextBox11.Text = "";
                    TextBox12.Text = "";
                    Label31.Text = "";
                    TextBox14.Text = "";

                    TextBox6.Text = GridView2.FooterRow.Cells[5].Text;
                    TextBox7.Text = "0";
                    TextBox8.Text = GridView2.FooterRow.Cells[8].Text;
                    TextBox9.Text = (double.Parse(GridView2.FooterRow.Cells[5].Text) - double.Parse(GridView2.FooterRow.Cells[8].Text)).ToString("N2", new CultureInfo("bn-BD"));
                    Label34.Text = GridView2.FooterRow.Cells[7].Text;
                    TextBox12.Text = "0";
                    Label31.Text = Math.Round((double.Parse(GridView2.FooterRow.Cells[5].Text) + double.Parse(Label34.Text) - double.Parse(GridView2.FooterRow.Cells[8].Text)), 0).ToString();
                    TextBox14.Text = Label31.Text;
                    Label31.Text = double.Parse(Label31.Text).ToString("N2", new CultureInfo("bn-BD"));

                    txtPartNo.Focus();
                    txtPartNo.Text = "";
                    TextBox2.Text = "";
                    TextBox3.Text = "";
                    TextBox4.Text = "";
                    TextBox5.Text = "";
                }
                else
                {
                    var alertScript = "alert('Not found!...')";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    txtPartNo.Focus();
                    txtPartNo.Text = "";
                    TextBox2.Text = "";
                    TextBox3.Text = "";
                    TextBox4.Text = "";
                    TextBox5.Text = "";
                }
            }
        }

        protected void TextBox13_TextChanged(object sender, EventArgs e)
        {
            if (Label34.Text == "0" || Label34.Text == "")
            {
                Label34.Text = "0";
                TextBox13.Focus();
                return;
            }
            if (GridView2.Rows.Count > 0)
            {
                TextBox6.Text = GridView2.FooterRow.Cells[5].Text;
                if (TextBox7.Text == "")
                {
                    TextBox7.Text = "0";
                }
                TextBox8.Text = GridView2.FooterRow.Cells[8].Text;
                TextBox9.Text = (double.Parse(GridView2.FooterRow.Cells[5].Text) - double.Parse(GridView2.FooterRow.Cells[8].Text) - double.Parse(TextBox7.Text)).ToString("N2", new CultureInfo("bn-BD"));
                Label34.Text = (double.Parse(TextBox6.Text) * (double.Parse(TextBox13.Text) / 100)).ToString("N2", new CultureInfo("bn-BD"));
                TextBox12.Text = "0";
                Label31.Text = Math.Round(double.Parse(GridView2.FooterRow.Cells[5].Text) + double.Parse(Label34.Text) - double.Parse(GridView2.FooterRow.Cells[8].Text) - double.Parse(TextBox7.Text) - double.Parse(TextBox12.Text), 0).ToString("N2", new CultureInfo("bn-BD"));
                TextBox14.Text = Math.Round(double.Parse(GridView2.FooterRow.Cells[5].Text) + double.Parse(Label34.Text) - double.Parse(GridView2.FooterRow.Cells[8].Text) - double.Parse(TextBox7.Text) - double.Parse(TextBox12.Text), 0).ToString();
                Label31.Text = double.Parse(Label31.Text).ToString("N2", new CultureInfo("bn-BD"));
                TextBox14.Focus();
            }
        }

        public void Print(string sale_id)
        {
            DataTable dtZahid = dbConnection.GetDataTableWithoutParameter("select name,address,contact_no,vat_reg_no,license_no,website,note1 from companysetup");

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
            crystalReport1.DataDefinition.FormulaFields["Info1"].Text = "'Phone No. : " + dtZahid.Rows[0]["contact_no"].ToString() + " Vat Reg. No. : " + dtZahid.Rows[0]["vat_reg_no"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Info2"].Text = "'TIN No. : " + dtZahid.Rows[0]["license_no"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Info3"].Text = "'Website : " + dtZahid.Rows[0]["website"].ToString() + "'";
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