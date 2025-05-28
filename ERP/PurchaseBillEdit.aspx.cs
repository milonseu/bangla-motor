using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;
using ERP.App_Code;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class PurchaseBillEdit : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        double totalQuantity = 0.00, totalPrice = 0.00;
        static readonly string debitPartsPurchase = "1-06-001-001";
        static readonly string creditAccountsPaybale = "2-02-003-001";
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
                else if (Session["edit_purchase_bill_id"] == null && Session["edit_purchase_bill_id2"] == null)
                {
                    Response.Redirect("PurchaseBillView.aspx");
                }
                else
                {
                    if (Request.Cookies["utype"].Value == "Super Admin" || Request.Cookies["utype"].Value == "Admin")
                    {
                        myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from branches where status=1"), DropDownList2, "name", "id");
                        GetData();
                    }
                    else
                    {
                        SqlParameter[] sp147 =
                        {
                                new SqlParameter("@id", SqlDbType.NVarChar, 64) { Value = Request.Cookies["uid"].Value },
                            };
                        myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithParameter("select t1.id,t1.name from branches t1 join users t2 on t1.id = t2.branch_id where t1.status=1 and t2.id=@id", sp147), DropDownList2, "name", "id");
                        GetData();
                    }
                    //Edit Data
                    if (Session["edit_purchase_bill_id"] != null)
                    {
						DataTable dt = dbConnection.GetDataTableWithoutParameter("select p_inv_no,vendor_id,fyear_id,branch_id,bill_no,convert(varchar,bill_date,103) as bill_date,convert(varchar,grn_date,103) as grn_date,cast(bill_amount as decimal(16,2)) as bill_amount,cast(vat as decimal(16,2)) as vat,cast(gross_amount as decimal(16,2)) as gross_amount from purchases where id='" + Session["edit_purchase_bill_id"].ToString() + "'");

						Label21.Text = "Purchase Invoice No.: " + dt.Rows[0]["p_inv_no"].ToString();

                        if (dt.Rows.Count > 0)
                        {
                            for (int i = 0; i < DropDownList1.Items.Count; i++)
                            {
                                if (DropDownList1.Items[i].Value == dt.Rows[0]["vendor_id"].ToString())
                                {
                                    DropDownList1.SelectedIndex = i;
                                }
                            }
                            for (int i = 0; i < DropDownList5.Items.Count; i++)
                            {
                                if (DropDownList5.Items[i].Value == dt.Rows[0]["fyear_id"].ToString())
                                {
                                    DropDownList5.SelectedIndex = i;
                                }
                            }
                            for (int i = 0; i < DropDownList2.Items.Count; i++)
                            {
                                if (DropDownList2.Items[i].Value == dt.Rows[0]["branch_id"].ToString())
                                {
                                    DropDownList2.SelectedIndex = i;
                                }
                            }
                            TextBox1.Text = dt.Rows[0]["bill_no"].ToString();
                            TextBox2.Text = dt.Rows[0]["bill_date"].ToString();
                            TextBox3.Text = dt.Rows[0]["grn_date"].ToString();

                            DataTable dt123 = new DataTable();
                            dt123 = dbConnection.GetDataTableWithoutParameter("select '' as 'Sl',concat(t2.part_no,'-',t2.part_name) as 'Product Info',cast(t1.cost_price as decimal(16,2)) as 'Cost Price',cast(t1.sailing_price as decimal(16,2)) as 'Billing Price',cast(t1.mrp as decimal(16,2)) as 'MRP',t1.quantity as 'Quantity',cast((t1.cost_price * t1.quantity) as decimal(16,2)) as 'Total Price',(case when recondition=0 then 'False' else 'True' end) as 'Recondition',t1.product_id as 'product_id' from purchasedetails t1 join products t2 on t1.product_id=t2.id join subcategories t3 on t2.category_id=t3.id where t1.purchase_id='" + Session["edit_purchase_bill_id"].ToString() + "'");
                            ViewState["dt"] = dt123;
                            BindGrid();

                            TextBox13.Text = dt.Rows[0]["bill_amount"].ToString();
                            TextBox14.Text = dt.Rows[0]["vat"].ToString();
                            TextBox15.Text = dt.Rows[0]["gross_amount"].ToString();
                        }
                    }
					else if (Session["edit_purchase_bill_id2"] != null)
					{
                        var id = Session["edit_purchase_bill_id2"].ToString();
						DataTable dt2 = dbConnection.GetDataTableWithoutParameter("select id,p_inv_no,vendor_id,fyear_id,branch_id,bill_no,convert(varchar,bill_date,103) as bill_date,convert(varchar,grn_date,103) as grn_date,cast(bill_amount as decimal(16,2)) as bill_amount,cast(vat as decimal(16,2)) as vat,cast(gross_amount as decimal(16,2)) as gross_amount from purchases where P_INV_NO='" + id + "'");

						Label21.Text = "Purchase Invoice No.: " + dt2.Rows[0]["p_inv_no"].ToString();
                        Label200.Text = dt2.Rows[0]["p_inv_no"].ToString();


                        if (dt2.Rows.Count > 0)
						{
							for (int i = 0; i < DropDownList1.Items.Count; i++)
							{
								if (DropDownList1.Items[i].Value == dt2.Rows[0]["vendor_id"].ToString())
								{
									DropDownList1.SelectedIndex = i;
								}
							}
							for (int i = 0; i < DropDownList5.Items.Count; i++)
							{
								if (DropDownList5.Items[i].Value == dt2.Rows[0]["fyear_id"].ToString())
								{
									DropDownList5.SelectedIndex = i;
								}
							}
							for (int i = 0; i < DropDownList2.Items.Count; i++)
							{
								if (DropDownList2.Items[i].Value == dt2.Rows[0]["branch_id"].ToString())
								{
									DropDownList2.SelectedIndex = i;
								}
							}
							TextBox1.Text = dt2.Rows[0]["bill_no"].ToString();
							TextBox2.Text = dt2.Rows[0]["bill_date"].ToString();
							TextBox3.Text = dt2.Rows[0]["grn_date"].ToString();
                            var purchaseId=dt2.Rows[0]["id"].ToString();
							DataTable dt1234 = new DataTable();
							dt1234 = dbConnection.GetDataTableWithoutParameter("select '' as 'Sl',concat(t2.part_no,'-',t2.part_name) as 'Product Info',cast(t1.cost_price as decimal(16,2)) as 'Cost Price',cast(t1.sailing_price as decimal(16,2)) as 'Billing Price',cast(t1.mrp as decimal(16,2)) as 'MRP',t1.quantity as 'Quantity',cast((t1.cost_price * t1.quantity) as decimal(16,2)) as 'Total Price',(case when recondition=0 then 'False' else 'True' end) as 'Recondition',t1.product_id as 'product_id' from purchasedetails t1 join products t2 on t1.product_id=t2.id join subcategories t3 on t2.category_id=t3.id where t1.purchase_id='" + purchaseId + "'");
							ViewState["dt"] = dt1234;
							BindGrid();

							TextBox13.Text = dt2.Rows[0]["bill_amount"].ToString();
							TextBox14.Text = dt2.Rows[0]["vat"].ToString();
							TextBox15.Text = dt2.Rows[0]["gross_amount"].ToString();
						}

					}
				}
            }
        }
        public void GetData()
        {
            DataTable dt = new DataTable();
            DataColumn dc1 = new DataColumn("Sl");
            DataColumn dc2 = new DataColumn("Product Info");
            DataColumn dc3 = new DataColumn("Cost Price");
            DataColumn dc4 = new DataColumn("Billing Price");
            DataColumn dc5 = new DataColumn("MRP");
            DataColumn dc6 = new DataColumn("Quantity");
            DataColumn dc7 = new DataColumn("Total Price");
            DataColumn dc8 = new DataColumn("Recondition");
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

            TextBox2.Text = DateTime.Now.ToString("dd/MM/yyyy");
            TextBox3.Text = DateTime.Now.ToString("dd/MM/yyyy");

            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from vendors where status=1"), DropDownList1, "name", "id");
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from businessyear where status=1 and closing_status=0"), DropDownList5, "name", "id");

            getCategoryData();
        }
        public void getCategoryData()
        {
            DropDownList3.Items.Clear();
            DropDownList3.Items.Insert(0, new ListItem("--Select--", ""));
            DataTable dt = new DataTable();
            dt = dbConnection.GetDataTableWithoutParameter("select t1.id,t1.name as subcategory,t2.name as category from subcategories t1 join categories t2 on t1.category_id=t2.id");
            foreach (DataRow row in dt.Rows)
            {
                ListItem item = new ListItem();
                item.Text = row["subcategory"].ToString();
                item.Value = row["id"].ToString();
                item.Attributes["data-group"] = row["category"].ToString();
                DropDownList3.Items.Add(item);
            }
        }
        public void getCategoryData11(string categoryId)
        {
            getCategoryData();
            for (int i = 0; i < DropDownList3.Items.Count; i++)
            {
                if (DropDownList3.Items[i].Value == categoryId)
                {
                    DropDownList3.SelectedIndex = i;
                }
            }
        }
        //Add New Vendor
        protected void Button2_Click(object sender, EventArgs e)
        {
            var categoryId = DropDownList3.SelectedValue;
            getCategoryData11(categoryId.ToString());

            StringBuilder sb = new StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#vendorModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "VendorModalScript", sb.ToString(), false);
        }
        //Vendor Submit
        protected void Button3_Click(object sender, EventArgs e)
        {
            string code = dbConnection.GetColumnValWithoutParameter("select max(convert(bigint,code)) as code from vendors where status=1 and year(entry_at)=year(getdate())", "code");
            if (code == "")
            {
                code = DateTime.Now.Year + "0001";
            }
            else
            {
                code = (Int64.Parse(code) + 1).ToString();
            }
            long vendor_id = 0;
            int check = 0;
            if (check == 0)
            {
                strnewrecord = "";
                strnewrecord = "insert into vendors (code,name,cont_no,cont_person,email,address,user_id) values(@code,@name,@cont_no,@cont_person,@email,@address,@user_id);SELECT CAST(scope_identity() AS bigint)";

                SqlParameter[] sq1 =
                {
                    new SqlParameter("code", SqlDbType.NVarChar, 8) {Value = code},
                    new SqlParameter("name", SqlDbType.NVarChar, 128) {Value = HiddenField1.Value},
                    new SqlParameter("cont_no", SqlDbType.NVarChar, 16) {Value = HiddenField2.Value},
                    new SqlParameter("cont_person", SqlDbType.NVarChar, 128) {Value = HiddenField3.Value},
                    new SqlParameter("email", SqlDbType.NVarChar, 128) {Value = HiddenField4.Value},
                    new SqlParameter("address", SqlDbType.NVarChar, 255) {Value = HiddenField5.Value},
                    new SqlParameter("user_id", SqlDbType.BigInt) {Value = Request.Cookies["uid"].Value},
                };
                vendor_id = dbConnection.ExecuteQueryGetIdentityNumber(strnewrecord, sq1);
                check = 1;
            }
            if (check > 0)
            {
                string alertScript = "alert('Vendor Submitted Successfully...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                GetData();
                for (int i = 0; i < DropDownList1.Items.Count; i++)
                {
                    if (DropDownList1.Items[i].Value == vendor_id.ToString())
                    {
                        DropDownList1.SelectedIndex = i;
                    }
                }
                StringBuilder sb = new StringBuilder();
                sb.Append(@"<script type='text/javascript'>");
                sb.Append("$('#vendorModal').modal('hide');");
                sb.Append(@"</script>");
                ScriptManager.RegisterStartupScript(Page, GetType(), "VendorModalScript", sb.ToString(), false);
            }
            else
            {
                string alertScript = "alert('Error...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }
            var categoryId = DropDownList3.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }

        protected void DropDownList3_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList4.Items.Clear();
            SqlParameter[] sp1 =
            {
                new SqlParameter("category_id", SqlDbType.BigInt) {Value = DropDownList3.SelectedValue},
            };
            //myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithParameter("select id,name from products where category_id=@category_id and status=1", sp1), DropDownList4, "name", "id");
            //myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithParameter("select t1.id,concat(t1.code,'-',t1.name,'-',t1.model,'-',t2.name,'-',t3.name) as name from products t1 left join colours t2 on t1.colour_id=t2.id left join sizes t3 on t1.size_id=t3.id where t1.category_id=@category_id and t1.status=1", sp1), DropDownList4, "name", "id");
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithParameter("select t1.id,concat(t1.part_no,'-',t1.part_name) as name from products t1 where t1.category_id=@category_id and t1.status=1", sp1), DropDownList4, "name", "id");
            var categoryId = DropDownList3.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }
        //Add Button
        protected void Button4_Click(object sender, EventArgs e)
        {
            if (Button4.Text == "Edit")
            {
                Button4.Text = "Add";
                DataTable dt = ViewState["dt"] as DataTable;
                dt.Rows.RemoveAt(int.Parse(TextBox16.Text));
                ViewState["dt"] = dt;
                BindGrid();
                DataRow dr = dt.NewRow();
                dr[0] = "";
                dr[1] = DropDownList3.SelectedItem.Text + " ## " + DropDownList4.SelectedItem.Text;
                dr[2] = TextBox9.Text;
                dr[3] = TextBox10.Text;
                dr[4] = TextBox11.Text;
                dr[5] = TextBox12.Text;
                dr[6] = BaseClass.NumericHelper.Val(TextBox9.Text) * BaseClass.NumericHelper.Val(TextBox12.Text);
                dr[7] = CheckBox1.Checked;
                dr[8] = DropDownList4.SelectedValue;
                dt.Rows.InsertAt(dr, int.Parse(TextBox16.Text));
                ViewState["dt"] = dt;
                BindGrid();
                if (GridView1.Rows.Count > 0)
                {
                    TextBox13.Text = double.Parse(GridView1.FooterRow.Cells[7].Text).ToString();
                    TextBox15.Text = (BaseClass.NumericHelper.Val(TextBox14.Text) + double.Parse(GridView1.FooterRow.Cells[7].Text)).ToString();
                }
            }
            else
            {
                DataTable dt = ViewState["dt"] as DataTable;
                dt.Rows.Add("", DropDownList3.SelectedItem.Text + " ## " + DropDownList4.SelectedItem.Text,
                    TextBox9.Text, TextBox10.Text, TextBox11.Text, TextBox12.Text, BaseClass.NumericHelper.Val(TextBox9.Text) * BaseClass.NumericHelper.Val(TextBox12.Text), CheckBox1.Checked, DropDownList4.SelectedValue);
                ViewState["dt"] = dt;
                BindGrid();

                if (GridView1.Rows.Count > 0)
                {
                    TextBox13.Text = double.Parse(GridView1.FooterRow.Cells[7].Text).ToString();
                    TextBox15.Text = (BaseClass.NumericHelper.Val(TextBox14.Text) + double.Parse(GridView1.FooterRow.Cells[7].Text)).ToString();
                }
            }
            ClearData();

            var categoryId = DropDownList3.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }
        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Button4.Text = "Edit";
            TextBox16.Text = GridView1.SelectedIndex.ToString();
            string categroy_id = dbConnection.GetColumnValWithoutParameter("select category_id from products where id='" + GridView1.SelectedRow.Cells[9].Text + "'", "category_id");
            for (int i = 0; i < DropDownList3.Items.Count; i++)
            {
                if (DropDownList3.Items[i].Value == categroy_id)
                {
                    DropDownList3.SelectedIndex = i;
                }
            }
            DropDownList3_SelectedIndexChanged(sender, e);
            for (int i = 0; i < DropDownList4.Items.Count; i++)
            {
                if (DropDownList4.Items[i].Value == GridView1.SelectedRow.Cells[9].Text)
                {
                    DropDownList4.SelectedIndex = i;
                }
            }
            TextBox9.Text = GridView1.SelectedRow.Cells[3].Text;
            TextBox10.Text = GridView1.SelectedRow.Cells[4].Text;
            TextBox11.Text = GridView1.SelectedRow.Cells[5].Text;
            TextBox12.Text = GridView1.SelectedRow.Cells[6].Text;
            CheckBox1.Checked = false;
            if (GridView1.SelectedRow.Cells[8].Text == "True")
            {
                CheckBox1.Checked = true;
            }
            //var categoryId = DropDownList3.SelectedValue;
            //getCategoryData11(categoryId.ToString());
        }
        protected void BindGrid()
        {
			totalQuantity = 0.00D;
			totalPrice = 0.00D;
			GridView1.DataSource = ViewState["dt"] as DataTable;
            GridView1.DataBind();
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
        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Text = (e.Row.RowIndex + 1).ToString();
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 2].CssClass = "text-center";

                totalQuantity = totalQuantity + Convert.ToDouble(e.Row.Cells[6].Text);
                totalPrice = totalPrice + Convert.ToDouble(e.Row.Cells[7].Text);
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;

                e.Row.Cells[2].Text = "Total: ";
                e.Row.Cells[6].Text = totalQuantity.ToString();
                e.Row.Cells[7].Text = totalPrice.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[2].CssClass = "text-right font-weight-bold";
                e.Row.Cells[6].CssClass = "text-right font-weight-bold";
                e.Row.Cells[7].CssClass = "text-right font-weight-bold";
            }
        }
        //Gridview Delete Link
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            GridViewRow row = (sender as LinkButton).NamingContainer as GridViewRow;
            DataTable dt = ViewState["dt"] as DataTable;
            dt.Rows.RemoveAt(row.RowIndex);
            ViewState["dt"] = dt;
            BindGrid();

            if (GridView1.Rows.Count > 0)
            {
                TextBox13.Text = double.Parse(GridView1.FooterRow.Cells[7].Text).ToString();
                TextBox15.Text = (BaseClass.NumericHelper.Val(TextBox14.Text) + double.Parse(GridView1.FooterRow.Cells[7].Text)).ToString();
            }

            ClearData();

            var categoryId = DropDownList3.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }
        //Submit Button
        protected void Button5_Click(object sender, EventArgs e)
        {

            //    if (Label200.Text == null)
            //{
            //    var alertScript = "alert('Session Expired...');window.open('PurchaseBillView.aspx','_self')";
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
            //    return;
            //}
            if (Session["edit_purchase_bill_id"] == null)
            {
                var alertScript = "alert('Session Expired...');window.open('PurchaseBillView.aspx','_self')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }

            SqlParameter[] sp113 =
            {
                new SqlParameter("fin_date", SqlDbType.Date) {Value=Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text))},
            };
            if (!dbConnection.IsExistWithParameter("select * from businessyear where @fin_date>=from_date and @fin_date<=to_date", sp113))
            {
                var alertScript = "alert('Bill Date must be in business year!...')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }
            SqlParameter[] sp111 =
            {
                new SqlParameter("id", SqlDbType.BigInt) {Value= Session["edit_purchase_bill_id"].ToString()},
            };
            string p_inv_no = dbConnection.GetColumnVal("select p_inv_no from purchases where id=@id", "p_inv_no", sp111);
            int count = 0;

            //Jouranl Entry

            SqlParameter[] sp112 =
             {
                new SqlParameter("purchase_id", SqlDbType.BigInt) {Value=Session["edit_purchase_bill_id"].ToString()},
            };
            string vchno = dbConnection.GetColumnVal("select vchno as vchno from journalposts where purchase_id=@purchase_id", "vchno", sp112);
            SqlParameter[] sp112_1 =
             {
                new SqlParameter("purchase_id", SqlDbType.BigInt) {Value=Session["edit_purchase_bill_id"].ToString()},
            };
            string journalpost_id = dbConnection.GetColumnVal("select id from journalposts where purchase_id=@purchase_id", "id", sp112_1);

            if (GridView1.Rows.Count < 1)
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
                strnewrecord = @"update purchases set p_inv_no=@p_inv_no,vendor_id=@vendor_id,fyear_id=@fyear_id,branch_id=@branch_id,bill_no=@bill_no,bill_date=@bill_date,grn_date=@grn_date,bill_amount=@bill_amount,vat=@vat,gross_amount=@gross_amount,fin_year=@fin_year,fin_year_month=@fin_year_month,user_id=@user_id where id=@id";
                SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@p_inv_no", p_inv_no);
                myCommand.Parameters.AddWithValue("@vendor_id", DropDownList1.SelectedValue);
                myCommand.Parameters.AddWithValue("@fyear_id", DropDownList5.SelectedValue);
                myCommand.Parameters.AddWithValue("@branch_id", DropDownList2.SelectedValue);
                myCommand.Parameters.AddWithValue("@bill_no", TextBox1.Text);
                myCommand.Parameters.AddWithValue("@bill_date", Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)));
                myCommand.Parameters.AddWithValue("@grn_date", Convert.ToDateTime(myBaseClass.getdate(TextBox3.Text)));
                myCommand.Parameters.AddWithValue("@bill_amount", GridView1.FooterRow.Cells[7].Text);
                myCommand.Parameters.AddWithValue("@vat", BaseClass.NumericHelper.Val(TextBox14.Text));
                myCommand.Parameters.AddWithValue("@gross_amount", (BaseClass.NumericHelper.Val(TextBox14.Text) + double.Parse(GridView1.FooterRow.Cells[7].Text)).ToString());
                myCommand.Parameters.AddWithValue("@fin_year", (Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)).Year).ToString());
                myCommand.Parameters.AddWithValue("@fin_year_month", (Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)).Month).ToString());
                myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                myCommand.Parameters.AddWithValue("@id", Session["edit_purchase_bill_id"].ToString());
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from purchasedetails where purchase_id=@purchase_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@purchase_id", Session["edit_purchase_bill_id"].ToString());
                myCommand.ExecuteNonQuery();

                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    strnewrecord = "";
                    strnewrecord = @"insert into purchasedetails (purchase_id,branch_id,vendor_id,bill_date,grn_date,price_code,product_id,cost_price,sailing_price,mrp,quantity,recondition) 
                                values (@purchase_id,@branch_id,@vendor_id,@bill_date,@grn_date,@price_code,@product_id,@cost_price,@sailing_price,@mrp,@quantity,@recondition)";
                    myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@purchase_id", Session["edit_purchase_bill_id"].ToString());
                    myCommand.Parameters.AddWithValue("@branch_id", DropDownList2.SelectedValue);
                    myCommand.Parameters.AddWithValue("@vendor_id", DropDownList1.SelectedValue);
                    myCommand.Parameters.AddWithValue("@bill_date", Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)));
                    myCommand.Parameters.AddWithValue("@grn_date", Convert.ToDateTime(myBaseClass.getdate(TextBox3.Text)));
                    myCommand.Parameters.AddWithValue("@price_code", "PR-" + GridView1.Rows[i].Cells[3].Text);
                    myCommand.Parameters.AddWithValue("@product_id", GridView1.Rows[i].Cells[9].Text);
                    myCommand.Parameters.AddWithValue("@cost_price", GridView1.Rows[i].Cells[3].Text);
                    myCommand.Parameters.AddWithValue("@sailing_price", GridView1.Rows[i].Cells[4].Text);
                    myCommand.Parameters.AddWithValue("@mrp", GridView1.Rows[i].Cells[5].Text);
                    myCommand.Parameters.AddWithValue("@quantity", GridView1.Rows[i].Cells[6].Text);
                    if (GridView1.Rows[i].Cells[8].Text == "True")
                    {
                        myCommand.Parameters.AddWithValue("@recondition", 1);
                    }
                    else
                    {
                        myCommand.Parameters.AddWithValue("@recondition", 0);
                    }
                    myCommand.ExecuteNonQuery();
                }
                //Journal Entry

                strnewrecord = "";
                strnewrecord = @"update journalposts set fyear_id=@fyear_id,branch_id=@branch_id,vchno=@vchno,vchdate=@vchdate,vchtype_id=@vchtype_id,debit=@debit,credit=@credit,fromwhere=@fromwhere,purchase_id=@purchase_id,user_id=@user_id where id=@id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@fyear_id", DropDownList5.SelectedValue);
                myCommand.Parameters.AddWithValue("@branch_id", DropDownList2.SelectedValue);
                myCommand.Parameters.AddWithValue("@vchno", vchno);
                myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox2.Text));
                myCommand.Parameters.AddWithValue("@vchtype_id", vchtype);
                myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(TextBox15.Text));
                myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(TextBox15.Text));
                myCommand.Parameters.AddWithValue("@fromwhere", "1");
                myCommand.Parameters.AddWithValue("@purchase_id", Session["edit_purchase_bill_id"].ToString());
                myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                myCommand.Parameters.AddWithValue("@id", journalpost_id);
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from journalpostdetails where journalpost_id=@journalpost_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@journalpost_id", journalpost_id);
                myCommand.ExecuteNonQuery();

                List<string> _list = new List<string>();
                _list.Clear();
                _list.Add(debitPartsPurchase);
                _list.Add(creditAccountsPaybale);

                int loop = 0;
                foreach (var item in _list)
                {
                    loop = loop + 1;

                    string ditype = dbConnection.GetColumnValWithoutParameter("select ditype from chartofaccounts where accno='" + item + "'", "ditype");
                    string whereto = dbConnection.GetColumnValWithoutParameter("select whereto from chartofaccounts where accno='" + item + "'", "whereto");
                    string accid = dbConnection.GetColumnValWithoutParameter("select id from chartofaccounts where accno='" + item + "'", "id");

                    strnewrecord = "";
                    strnewrecord = @"insert into journalpostdetails (fyear_id,branch_id,journalpost_id,chartofaccount_id,vchno,vchdate,vchtype_id,debit,credit,ditype,whereto,fromwhere,purchase_id) 
                                values (@fyear_id,@branch_id,@journalpost_id,@chartofaccount_id,@vchno,@vchdate,@vchtype_id,@debit,@credit,@ditype,@whereto,@fromwhere,@purchase_id)";
                    myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@fyear_id", DropDownList5.SelectedValue);
                    myCommand.Parameters.AddWithValue("@branch_id", DropDownList2.SelectedValue);
                    myCommand.Parameters.AddWithValue("@journalpost_id", journalpost_id);
                    myCommand.Parameters.AddWithValue("@chartofaccount_id", accid);
                    myCommand.Parameters.AddWithValue("@vchno", vchno);
                    myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox2.Text));
                    myCommand.Parameters.AddWithValue("@vchtype_id", vchtype);
                    if (loop == 1)
                    {
                        myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(TextBox15.Text));
                        myCommand.Parameters.AddWithValue("@credit", 0);
                    }
                    else
                    {
                        myCommand.Parameters.AddWithValue("@debit", 0);
                        myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(TextBox15.Text));
                    }
                    myCommand.Parameters.AddWithValue("@ditype", ditype);
                    myCommand.Parameters.AddWithValue("@whereto", whereto);
                    myCommand.Parameters.AddWithValue("@fromwhere", "1");
                    myCommand.Parameters.AddWithValue("@purchase_id", Session["edit_purchase_bill_id"].ToString());
                    myCommand.ExecuteNonQuery();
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
                var zahid = "alert('Purchase Bill Editted Successfully...');window.open('PurchaseBillView.aspx','_self')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", zahid, true);
                Print(long.Parse(Session["edit_purchase_bill_id"].ToString()));
            }
            var categoryId = DropDownList3.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }
        public void ClearData()
        {
            TextBox9.Text = "";
            TextBox10.Text = "";
            TextBox11.Text = "";
            TextBox12.Text = "";

            DropDownList3.SelectedValue = "";
            DropDownList4.Items.Clear();
        }

        protected void TextBox14_TextChanged(object sender, EventArgs e)
        {
            if (GridView1.Rows.Count > 0)
            {
                TextBox13.Text = double.Parse(GridView1.FooterRow.Cells[7].Text).ToString();
                TextBox15.Text = (BaseClass.NumericHelper.Val(TextBox14.Text) + double.Parse(GridView1.FooterRow.Cells[7].Text)).ToString();
            }
        }
        public void Refresh()
        {
            DropDownList1.SelectedValue = "";
            DropDownList2.SelectedValue = "";
            TextBox1.Text = "";
            TextBox2.Text = DateTime.Now.ToString("dd/MM/yyyy");
            TextBox3.Text = DateTime.Now.ToString("dd/MM/yyyy");
            ClearData();

            DataTable dt = ViewState["dt"] as DataTable;
            dt.Rows.Clear();
            ViewState["dt"] = dt;
            BindGrid();

            GridView1.DataSource = null;
            GridView1.DataBind();
            TextBox13.Text = "";
            TextBox14.Text = "";
            TextBox15.Text = "";
        }
        public void Print(long purchase_id)
        {
            string CompanyName = dbConnection.GetColumnValWithoutParameter("select name from companysetup", "name");
            string Address = dbConnection.GetColumnValWithoutParameter("select address from companysetup", "address");

            strnewrecord = "";
            strnewrecord = "select t2.code as vendor_code,t1.p_inv_no as purchase_code,t1.bill_no,t2.name,t2.address,t2.cont_no,(select name from branches t5 where t5.id=t1.branch_id) as branch,convert(varchar,t1.grn_date,103) as grn_date,convert(varchar,t1.bill_date,103) as bill_date,FORMAT(t1.bill_amount,'N2') as bill_amount,FORMAT(t1.vat,'N2') as vat,FORMAT(t1.gross_amount,'N2') as gross_amount from purchases t1 join vendors t2 on t1.vendor_id=t2.id where t1.id='" + purchase_id + "'";

            DataSet myDadaSet = dbConnection.GetDataSetWithoutParameter(strnewrecord);
            string BranchName = myDadaSet.Tables[0].Rows[0]["branch"].ToString();
            string InvoiceCode = myDadaSet.Tables[0].Rows[0]["purchase_code"].ToString();
            string LCNo = myDadaSet.Tables[0].Rows[0]["bill_no"].ToString();

            string VendorCode = myDadaSet.Tables[0].Rows[0]["vendor_code"].ToString();
            string VendorName = myDadaSet.Tables[0].Rows[0]["name"].ToString();
            string VendorAddress = myDadaSet.Tables[0].Rows[0]["address"].ToString();
            string VendorContact = myDadaSet.Tables[0].Rows[0]["cont_no"].ToString();

            string GRNDate = myDadaSet.Tables[0].Rows[0]["grn_date"].ToString();
            string BillDate = myDadaSet.Tables[0].Rows[0]["bill_date"].ToString();
            string InvoiceAmount = myDadaSet.Tables[0].Rows[0]["bill_amount"].ToString();
            string VAT = myDadaSet.Tables[0].Rows[0]["vat"].ToString();
            string GrossAmount = myDadaSet.Tables[0].Rows[0]["gross_amount"].ToString();
            myDadaSet.Clear();
            myDadaSet.Dispose();

            strnewrecord = "";
            strnewrecord = "select row_number() over (order by t1.id desc) as num1,t2.part_no as char1,t2.part_name as char2,t1.quantity as num2,t1.cost_price as num3,(t1.quantity*t1.cost_price) as num4 from purchasedetails t1 join products t2 on t1.product_id=t2.id where t1.purchase_id='" + purchase_id + "'";

            DataTable dt = dbConnection.GetDataTableWithoutParameter(strnewrecord);

            ReportDocument crystalReport1 = new ReportDocument();

            crystalReport1.Load(Server.MapPath("~/CrystalReports/PurchaseInvoice.rpt"));
            crystalReport1.DataDefinition.FormulaFields["CompanyName"].Text = "'" + CompanyName + "'";
            crystalReport1.DataDefinition.FormulaFields["Address"].Text = "'" + Address + "'";
            crystalReport1.DataDefinition.FormulaFields["BranchName"].Text = "'" + BranchName + "'";
            crystalReport1.DataDefinition.FormulaFields["InvoiceCode"].Text = "'" + InvoiceCode + "'";
            crystalReport1.DataDefinition.FormulaFields["LCNo"].Text = "'" + LCNo + "'";
            crystalReport1.DataDefinition.FormulaFields["VendorCode"].Text = "'" + VendorCode + "'";
            crystalReport1.DataDefinition.FormulaFields["VendorName"].Text = "'" + VendorName + "'";
            crystalReport1.DataDefinition.FormulaFields["VendorAddress"].Text = "'" + VendorAddress + "'";
            crystalReport1.DataDefinition.FormulaFields["VendorContact"].Text = "'" + VendorContact + "'";
            crystalReport1.DataDefinition.FormulaFields["GRNDate"].Text = "'" + GRNDate + "'";
            crystalReport1.DataDefinition.FormulaFields["BillDate"].Text = "'" + BillDate + "'";
            crystalReport1.DataDefinition.FormulaFields["InvoiceAmount"].Text = "'" + InvoiceAmount + "'";
            crystalReport1.DataDefinition.FormulaFields["VAT"].Text = "'" + VAT + "'";
            crystalReport1.DataDefinition.FormulaFields["GrossAmount"].Text = "'" + GrossAmount + "'";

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