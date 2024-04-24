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
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class TransferStockEdit : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        double totalQuantity = 0.00;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Button1.Visible)
            {
                Button1.Visible = false;
                if (Request.Cookies["uid"] == null)
                {
                    Response.Redirect("login.aspx");
                }
                else if (Session["edit_transfer_stock_id"] == null)
                {
                    Response.Redirect("TransferStockView.aspx");
                }
                else
                {
                    if (Request.Cookies["utype"].Value == "Super Admin" || Request.Cookies["utype"].Value == "Admin")
                    {
                        GetData();
                    }
                    else
                    {
                        GetData();
                    }
                    //Edit Data
                    SqlParameter[] sp147 =
                    {
                        new SqlParameter("@id", SqlDbType.BigInt) { Value = Session["edit_transfer_stock_id"].ToString() },
                    };
                    DataTable dataTable = dbConnection.GetDataTableWithParameter("select id,convert(varchar,challan_date,103) as challan_date,folio_no,from_branch_id,to_branch_id,remarks from transfers where id=@id", sp147);

                    Label28.Text = "Transfer ID: " + dataTable.Rows[0]["id"].ToString();
                    TextBox1.Text = dataTable.Rows[0]["challan_date"].ToString();
                    TextBox2.Text = dataTable.Rows[0]["folio_no"].ToString();
                    for (int i = 0; i < DropDownList1.Items.Count; i++)
                    {
                        if (DropDownList1.Items[i].Value == dataTable.Rows[0]["from_branch_id"].ToString())
                        {
                            DropDownList1.SelectedIndex = i;
                        }
                    }
                    DropDownList1_SelectedIndexChanged(sender, e);
                    DropDownList1.Enabled = false;
                    for (int i = 0; i < DropDownList2.Items.Count; i++)
                    {
                        if (DropDownList2.Items[i].Value == dataTable.Rows[0]["to_branch_id"].ToString())
                        {
                            DropDownList2.SelectedIndex = i;
                        }
                    }
                    DataTable dt123 = new DataTable();
                    dt123 = dbConnection.GetDataTableWithoutParameter("select '' as sl,concat(t3.name,' ## ',t2.name) as prodcut_info,t1.quantity,t1.product_id from saledetails t1 join products t2 on t1.product_id=t2.id join subcategories t3 on t2.category_id=t3.id where t1.transfer_id='" + Session["edit_transfer_stock_id"].ToString() + "'");
                    ViewState["dt"] = dt123;
                    BindGrid();

                    TextBox6.Text = dataTable.Rows[0]["remarks"].ToString();
                }
            }
        }
        public void GetData()
        {
            DataTable dt = new DataTable();
            DataColumn dc1 = new DataColumn("sl");
            DataColumn dc2 = new DataColumn("prodcut_info");
            DataColumn dc3 = new DataColumn("quantity");
            DataColumn dc4 = new DataColumn("product_id");

            dt.Columns.Add(dc1);
            dt.Columns.Add(dc2);
            dt.Columns.Add(dc3);
            dt.Columns.Add(dc4);

            ViewState["dt"] = dt;

            TextBox1.Text = DateTime.Now.ToString("dd/MM/yyyy");

            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from branches where status=1"), DropDownList1, "name", "id");
        }
        //From Branch Change Event
        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from branches where status=1 and id<>'" + DropDownList1.SelectedValue + "'"), DropDownList2, "name", "id");
        }
        //Refresh button
        protected void Refresh()
        {
            DropDownList1.Enabled = true;
            DropDownList2.Enabled = true;
            DropDownList1.SelectedValue = "";
            DropDownList2.SelectedValue = "";

            DataTable dt = ViewState["dt"] as DataTable;
            dt.Rows.Clear();
            ViewState["dt"] = dt;
            BindGrid();

            GridView1.DataSource = null;
            GridView1.DataBind();

            TextBox1.Text = DateTime.Now.ToString("dd/MM/yyyy");
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
        }
        //Product Code Change Event
        protected void TextBox3_TextChanged(object sender, EventArgs e)
        {
            if (TextBox3.Text != "")
            {
                if (DropDownList1.SelectedValue == "")
                {
                    var alertScript = "alert('Please, select from branch!...')";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    DropDownList1.Focus();
                    TextBox3.Text = "";
                    return;
                }
                else
                {
                    DropDownList1.Enabled = false;
                }
                if (DropDownList2.SelectedValue == "")
                {
                    var alertScript = "alert('Please, select to branch!...')";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    DropDownList2.Focus();
                    TextBox3.Text = "";
                    return;
                }
                else
                {
                    DropDownList2.Enabled = false;
                }

                SqlParameter[] spt2_1 =
                {
                    new SqlParameter("@part_no", SqlDbType.VarChar, 64) { Value = TextBox3.Text },
                };
                strnewrecord = "";
                strnewrecord = "select t1.id from products t1 where t1.part_no=@part_no";
                DataTable dt = dbConnection.GetDataTableWithParameter(strnewrecord, spt2_1);
                if (dt.Rows.Count > 0)
                {
                    SqlParameter[] spt2_2 =
                    {
                        new SqlParameter("@product_id",SqlDbType.BigInt) {Value=dt.Rows[0]["id"].ToString()},
                        new SqlParameter("@branch_id",SqlDbType.BigInt) {Value=DropDownList1.SelectedValue}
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
                        new SqlParameter("@product_id",SqlDbType.BigInt) {Value=dt.Rows[0]["id"].ToString()},
                        new SqlParameter("@branch_id",SqlDbType.BigInt) {Value=DropDownList1.SelectedValue}
                    };
                    strnewrecord = "";
                    strnewrecord = "select sum(quantity) as quantity from saledetails where product_id=@product_id and branch_id=@branch_id";
                    string saleQuantity = dbConnection.GetColumnVal(strnewrecord, "quantity", spt2_3);
                    if (saleQuantity == "")
                    {
                        saleQuantity = "0";
                    }
                    int addedQuantity = 0;
                    if (GridView1.Rows.Count > 0)
                    {
                        for (int i = 0; i < GridView1.Rows.Count; i++)
                        {
                            if (GridView1.Rows[i].Cells[GridView1.Rows[i].Cells.Count - 1].Text == dt.Rows[0]["id"].ToString())
                            {
                                addedQuantity = addedQuantity + int.Parse(GridView1.Rows[i].Cells[3].Text);
                            }
                        }
                    }

                    TextBox4.Text = (int.Parse(purchaseQuantity) - int.Parse(saleQuantity) - addedQuantity).ToString();

                    TextBox5.Focus();
                }
                else
                {
                    var alertScript = "alert('Product code not found!...')";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    TextBox3.Focus();
                    TextBox3.Text = "";
                }
            }
        }
        //Add More
        protected void Button3_Click(object sender, EventArgs e)
        {
            if (TextBox3.Text != "" && TextBox4.Text != "" && TextBox5.Text != "")
            {
                SqlParameter[] spb2_1 =
                {
                    new SqlParameter("@code", SqlDbType.NVarChar, 8) { Value = TextBox3.Text },
                };
                strnewrecord = "";
                strnewrecord = "select t1.id as product_id,(concat(t1.code,' - ',t1.name)) as product_info from products t1 where t1.code=@code";
                DataTable dt1 = dbConnection.GetDataTableWithParameter(strnewrecord, spb2_1);
                if (dt1.Rows.Count > 0)
                {
                    string indexPos = "";
                    int indexQuantity = 0;
                    if (GridView1.Rows.Count > 0)
                    {
                        for (int i = 0; i < GridView1.Rows.Count; i++)
                        {
                            if (GridView1.Rows[i].Cells[GridView1.Rows[i].Cells.Count - 1].Text == dt1.Rows[0]["product_id"].ToString())
                            {
                                indexPos = i.ToString();
                                indexQuantity = int.Parse(GridView1.Rows[i].Cells[4].Text);
                            }
                        }
                    }
                    if (indexPos == "")
                    {
                        DataTable dt = ViewState["dt"] as DataTable;
                        dt.Rows.Add("", dt1.Rows[0]["product_info"].ToString(), TextBox5.Text, dt1.Rows[0]["product_id"].ToString());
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
                        dr[2] = int.Parse(TextBox5.Text) + indexQuantity;
                        dr[3] = dt1.Rows[0]["product_id"].ToString();

                        dt.Rows.InsertAt(dr, int.Parse(indexPos));
                        ViewState["dt"] = dt;
                        BindGrid();
                    }

                    TextBox3.Focus();
                    TextBox3.Text = "";
                    TextBox4.Text = "";
                    TextBox5.Text = "";
                }
                else
                {
                    var alertScript = "alert('Product code not found!...')";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    TextBox3.Focus();
                    TextBox3.Text = "";
                    TextBox4.Text = "";
                    TextBox5.Text = "";
                }
            }
        }
        protected void BindGrid()
        {
            GridView1.DataSource = ViewState["dt"] as DataTable;
            GridView1.DataBind();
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

                totalQuantity = totalQuantity + Convert.ToInt32(e.Row.Cells[3].Text);
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;

                e.Row.Cells[2].Text = "Total: ";
                e.Row.Cells[3].Text = totalQuantity.ToString("N0", new CultureInfo("bn-BD"));

                e.Row.Cells[2].CssClass = "text-right font-weight-bold";
                e.Row.Cells[3].CssClass = "text-center font-weight-bold";
            }
        }

        protected void GridView1_PreRender(object sender, EventArgs e)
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
        //Submit Button
        protected void Button5_Click(object sender, EventArgs e)
        {
            if (GridView1.Rows.Count > 0)
            {
                int count = 0;
                string strconnection = dbConnection.strconnection;
                SqlConnection myConnection = new SqlConnection(strconnection);
                SqlTransaction transaction;
                myConnection.Open();
                transaction = myConnection.BeginTransaction();
                try
                {
                    strnewrecord = "";
                    strnewrecord = @"update transfers set from_branch_id=@from_branch_id,to_branch_id=@to_branch_id,challan_date=@challan_date,folio_no=@folio_no,quantity=@quantity,remarks=@remarks,user_id=@user_id where id=@id";
                    SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@from_branch_id", DropDownList1.SelectedValue);
                    myCommand.Parameters.AddWithValue("@to_branch_id", DropDownList2.SelectedValue);
                    myCommand.Parameters.AddWithValue("@challan_date", myBaseClass.getdate(TextBox1.Text));
                    myCommand.Parameters.AddWithValue("@folio_no", TextBox2.Text);
                    myCommand.Parameters.AddWithValue("@quantity", BaseClass.NumericHelper.Val(GridView1.FooterRow.Cells[3].Text));
                    myCommand.Parameters.AddWithValue("@remarks", TextBox6.Text.Replace("'", "''"));
                    myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                    myCommand.Parameters.AddWithValue("@id", Session["edit_transfer_stock_id"].ToString());
                    myCommand.ExecuteNonQuery();

                    strnewrecord = "";
                    strnewrecord = strnewrecord + "delete from saledetails where transfer_id=@transfer_id";
                    myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@transfer_id", Session["edit_transfer_stock_id"].ToString());
                    myCommand.ExecuteNonQuery();

                    strnewrecord = "";
                    strnewrecord = strnewrecord + "delete from purchasedetails where transfer_id=@transfer_id";
                    myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@transfer_id", Session["edit_transfer_stock_id"].ToString());
                    myCommand.ExecuteNonQuery();

                    for (int i = 0; i < GridView1.Rows.Count; i++)
                    {
                        strnewrecord = "";
                        strnewrecord = @"insert into saledetails (sale_id,branch_id,customer_id,product_id,quantity,rate,price,vat,vat_amount,discount,transfer_id) 
                                values (0,@branch_id,0,@product_id,@quantity,0,0,0,0,0,@transfer_id)";
                        myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                        myCommand.Parameters.AddWithValue("@branch_id", DropDownList1.SelectedValue);
                        myCommand.Parameters.AddWithValue("@product_id", GridView1.Rows[i].Cells[4].Text);
                        myCommand.Parameters.AddWithValue("@quantity", GridView1.Rows[i].Cells[3].Text);
                        myCommand.Parameters.AddWithValue("@transfer_id", Session["edit_transfer_stock_id"].ToString());
                        myCommand.ExecuteNonQuery();

                        strnewrecord = "";
                        strnewrecord = @"insert into purchasedetails (purchase_id,branch_id,vendor_id,price_code,product_id,cost_price,sailing_price,mrp,quantity,transfer_id) 
                                values (0,@branch_id,0,0,@product_id,0,0,0,@quantity,@transfer_id)";
                        myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                        myCommand.Parameters.AddWithValue("@branch_id", DropDownList2.SelectedValue);
                        myCommand.Parameters.AddWithValue("@product_id", GridView1.Rows[i].Cells[4].Text);
                        myCommand.Parameters.AddWithValue("@quantity", GridView1.Rows[i].Cells[3].Text);
                        myCommand.Parameters.AddWithValue("@transfer_id", Session["edit_transfer_stock_id"].ToString());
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
                    var zahid = "alert('Transfer Editted Successfully...');window.open('TransferStockView.aspx','_self')";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", zahid, true);
                    Print(long.Parse(Session["edit_transfer_stock_id"].ToString()));
                }
            }
        }
        public void Print(long transferId)
        {
            DataTable dtZahid = dbConnection.GetDataTableWithoutParameter("select name,address,contact_no,vat_reg_no,license_no,website from companysetup");

            DataTable transferTable = dbConnection.GetDataTableWithoutParameter("select t1.id,convert(varchar,t1.challan_date,103) as challan_date,t1.folio_no,(select t2.name from branches t2 where t2.id=t1.from_branch_id) as from_branch,(select t3.name from branches t3 where t3.id=t1.to_branch_id) as to_branch from transfers t1 where t1.id='" + transferId + "'");

            strnewrecord = "";
            strnewrecord = "select concat(t3.name,' - ',t2.name) as char2,t1.quantity as num1 from saledetails t1 join products t2 on t1.product_id=t2.id join subcategories t3 on t2.category_id=t3.id where t1.transfer_id='" + transferId + "'";

            DataTable dt = dbConnection.GetDataTableWithoutParameter(strnewrecord);

            ReportDocument crystalReport1 = new ReportDocument();

            crystalReport1.Load(Server.MapPath("~/CrystalReports/TransferStockChallan.rpt"));
            crystalReport1.DataDefinition.FormulaFields["CompanyName"].Text = "'" + dtZahid.Rows[0]["name"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Address"].Text = "'" + dtZahid.Rows[0]["address"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Info1"].Text = "'Phone No. : " + dtZahid.Rows[0]["contact_no"].ToString() + " Vat Reg. No. : " + dtZahid.Rows[0]["vat_reg_no"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Info2"].Text = "'TIN No. : " + dtZahid.Rows[0]["license_no"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Info3"].Text = "'Website : " + dtZahid.Rows[0]["website"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Info4"].Text = "'Stock Transfer'";

            crystalReport1.DataDefinition.FormulaFields["ChallanNo"].Text = "'Challan No. : " + transferTable.Rows[0]["id"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["ChallanDate"].Text = "'Challan Date : " + transferTable.Rows[0]["challan_date"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["FolioNo"].Text = "'Folio No. : " + transferTable.Rows[0]["folio_no"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["FromBranch"].Text = "'From Branch : " + transferTable.Rows[0]["from_branch"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["ToBranch"].Text = "'To Branch : " + transferTable.Rows[0]["to_branch"].ToString() + "'";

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