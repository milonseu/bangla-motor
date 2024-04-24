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
    public partial class PurchaseBillView : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        public static int buttonclick = 0;
        double total1 = 0, total2 = 0, total3 = 0;
        double total1_1 = 0, total2_1 = 0, total3_1 = 0;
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
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from vendors where status=1"), DropDownList2, "name", "id");
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            GridView1.SelectedIndex = -1;
            GridView1.DataSource = null;
            GridView1.DataBind();

            GridView3.DataSource = null;
            GridView3.DataBind();

            strnewrecord = "";
            if (CheckBox1.Checked || DropDownList1.SelectedValue == "")
            {
                if (DropDownList2.SelectedValue == "")
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                    };
                    strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t1.p_inv_no,t2.name as vendor,t1.bill_no,convert(varchar,t1.bill_date,103) as bill_date,convert(varchar,t1.grn_date,103) as grn_date,t1.bill_amount,t1.vat,t1.gross_amount,t3.user_name as user_name,convert(varchar,t1.entry_at,100) as entry_at,t1.status from purchases t1 join vendors t2 on t1.vendor_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2";
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1), GridView1);
                }
                else
                {
                    SqlParameter[] sp2 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@vendor_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                    };
                    strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t1.p_inv_no,t2.name as vendor,t1.bill_no,convert(varchar,t1.bill_date,103) as bill_date,convert(varchar,t1.grn_date,103) as grn_date,t1.bill_amount,t1.vat,t1.gross_amount,t3.user_name as user_name,convert(varchar,t1.entry_at,100) as entry_at,t1.status from purchases t1 join vendors t2 on t1.vendor_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.vendor_id=@vendor_id";
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp2), GridView1);
                }
            }
            else
            {
                if (DropDownList2.SelectedValue == "")
                {
                    SqlParameter[] sp3 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                    };
                    strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t1.p_inv_no,t2.name as vendor,t1.bill_no,convert(varchar,t1.bill_date,103) as bill_date,convert(varchar,t1.grn_date,103) as grn_date,t1.bill_amount,t1.vat,t1.gross_amount,t3.user_name as user_name,convert(varchar,t1.entry_at,100) as entry_at,t1.status from purchases t1 join vendors t2 on t1.vendor_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.branch_id=@branch_id";
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp3), GridView1);
                }
                else
                {
                    SqlParameter[] sp4 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@vendor_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                    };
                    strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t1.p_inv_no,t2.name as vendor,t1.bill_no,convert(varchar,t1.bill_date,103) as bill_date,convert(varchar,t1.grn_date,103) as grn_date,t1.bill_amount,t1.vat,t1.gross_amount,t3.user_name as user_name,convert(varchar,t1.entry_at,100) as entry_at,t1.status from purchases t1 join vendors t2 on t1.vendor_id=t2.id join users t3 on t1.user_id=t3.id where t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.vendor_id=@vendor_id and t1.branch_id=@branch_id";
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp4), GridView1);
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
            Session["edit_purchase_bill_id"] = GridView1.SelectedRow.Cells[0].Text;
            var alertScript = "window.open('PurchaseBillEdit.aspx');";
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
                //if (e.Row.Cells[e.Row.Cells.Count - 1].Text == "1")
                //{

                //}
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
                total1 = total1 + double.Parse(e.Row.Cells[9].Text);
                total2 = total2 + double.Parse(e.Row.Cells[10].Text);
                total3 = total3 + double.Parse(e.Row.Cells[11].Text);
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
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
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            Print(Convert.ToInt64(grdrow.Cells[0].Text));
        }

        //Gridview Delete Link
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            if (dbConnection.IsExistWithOutParameter("select purchase_id from vendorpaymentdetails where purchase_id='" + grdrow.Cells[0].Text + "'"))
            {
                var alertScript = "alert('You already payment for this purchase!...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }
            if (dbConnection.IsExistWithOutParameter("select id from journalposts where purchase_id='" + grdrow.Cells[0].Text + "' and status=1"))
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
                strnewrecord = "insert into purchases (id,p_inv_no,vendor_id,fyear_id,branch_id,bill_no,bill_date,grn_date,bill_amount,vat,gross_amount,fin_year,fin_year_month,user_id,deleted_by) ";
                strnewrecord = "select id,p_inv_no,vendor_id,fyear_id,branch_id,bill_no,bill_date,grn_date,bill_amount,vat,gross_amount,fin_year,fin_year_month,user_id,'" + Request.Cookies["uid"].Value + "' from purchases where id=@id";
                SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@id", grdrow.Cells[0].Text);
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = "insert into purchasedetails (purchase_id,branch_id,vendor_id,bill_date,grn_date,price_code,product_id,cost_price,sailing_price,mrp,quantity,recondition,deleted_by) ";
                strnewrecord = "select id,purchase_id,branch_id,vendor_id,bill_date,grn_date,price_code,product_id,cost_price,sailing_price,mrp,quantity,recondition,'" + Request.Cookies["uid"].Value + "' from purchasedetails where purchase_id=@purchase_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@purchase_id", grdrow.Cells[0].Text);
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from purchases where id=@id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@id", grdrow.Cells[0].Text);
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from purchasedetails where purchase_id=@purchase_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@purchase_id", grdrow.Cells[0].Text);
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from journalposts where purchase_id=@purchase_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@purchase_id", grdrow.Cells[0].Text);
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from journalpostdetails where purchase_id=@purchase_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@purchase_id", grdrow.Cells[0].Text);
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

        protected void btnBarcode_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            Session["barcode_purchases_id"] = grdrow.Cells[0].Text;
            var alertScript = "window.open('BarCodeManagement.aspx');";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (TextBox3.Text != "")
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
                GridView3.DataSource = null;
                GridView3.DataBind();
                if (DropDownList1.SelectedValue == "" || CheckBox1.Checked)
                {
                    SqlParameter[] sp3_1 =
                    {
                         new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                         new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                         new SqlParameter("@SearchText", SqlDbType.NVarChar, 128) { Value = TextBox3.Text },
                     };
                    strnewrecord = "";
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id desc) as sl,t2.id,t1.p_inv_no,concat(t4.code,'-' ,t4.name) as vendor,t1.bill_no,convert(varchar,t1.bill_date,103) as bill_date,convert(varchar,t1.grn_date,103) as grn_date,concat(t3.part_no,' # ',t3.part_name) as product_info,t2.cost_price,t2.mrp,t2.sailing_price,t2.quantity,(t2.cost_price*t2.quantity) as total_price,t5.user_name as user_name,convert(varchar,t1.entry_at,100) as entry_at from purchases t1 join purchasedetails t2 on t1.id=t2.purchase_id join products t3 on t2.product_id=t3.id join vendors t4 on t1.vendor_id=t4.id join users t5 on t1.user_id=t5.id where (t3.part_no like @SearchText + '%' or t3.alter_part_no like @SearchText + '%') and t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2";
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp3_1), GridView3);
                }
                else
                {
                    SqlParameter[] sp3_1 =
                    {
                         new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                         new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                         new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                         new SqlParameter("@SearchText", SqlDbType.NVarChar, 128) { Value = TextBox3.Text },
                     };
                    strnewrecord = "";
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id desc) as sl,t2.id,t1.p_inv_no,concat(t4.code,'-' ,t4.name) as vendor,t1.bill_no,convert(varchar,t1.bill_date,103) as bill_date,convert(varchar,t1.grn_date,103) as grn_date,concat(t3.part_no,' # ',t3.part_name) as product_info,t2.cost_price,t2.mrp,t2.sailing_price,t2.quantity,(t2.cost_price*t2.quantity) as total_price,t5.user_name as user_name,convert(varchar,t1.entry_at,100) as entry_at from purchases t1 join purchasedetails t2 on t1.id=t2.purchase_id join products t3 on t2.product_id=t3.id join vendors t4 on t1.vendor_id=t4.id join users t5 on t1.user_id=t5.id where (t3.part_no like @SearchText + '%' or t3.alter_part_no like @SearchText + '%') and t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.branch_id=@branch_id";
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp3_1), GridView3);
                }
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            if (TextBox4.Text != "")
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
                GridView3.DataSource = null;
                GridView3.DataBind();

                if (DropDownList1.SelectedValue == "" || CheckBox1.Checked)
                {
                    SqlParameter[] sp3_1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@SearchText", SqlDbType.NVarChar, 128) { Value = TextBox4.Text },
                    };
                    strnewrecord = "";
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id desc) as sl,t2.id,t1.p_inv_no,concat(t4.code,'-' ,t4.name) as vendor,t1.bill_no,convert(varchar,t1.bill_date,103) as bill_date,convert(varchar,t1.grn_date,103) as grn_date,concat(t3.part_no,' # ',t3.part_name) as product_info,t2.cost_price,t2.mrp,t2.sailing_price,t2.quantity,(t2.cost_price*t2.quantity) as total_price,t5.user_name as user_name,convert(varchar,t1.entry_at,100) as entry_at from purchases t1 join purchasedetails t2 on t1.id=t2.purchase_id join products t3 on t2.product_id=t3.id join vendors t4 on t1.vendor_id=t4.id join users t5 on t1.user_id=t5.id where (t3.part_name like @SearchText + '%') and t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2";
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp3_1), GridView3);
                }
                else
                {
                    SqlParameter[] sp3_1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        new SqlParameter("@SearchText", SqlDbType.NVarChar, 128) { Value = TextBox4.Text },
                    };
                    strnewrecord = "";
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id desc) as sl,t2.id,t1.p_inv_no,concat(t4.code,'-' ,t4.name) as vendor,t1.bill_no,convert(varchar,t1.bill_date,103) as bill_date,convert(varchar,t1.grn_date,103) as grn_date,concat(t3.part_no,' # ',t3.part_name) as product_info,t2.cost_price,t2.mrp,t2.sailing_price,t2.quantity,(t2.cost_price*t2.quantity) as total_price,t5.user_name as user_name,convert(varchar,t1.entry_at,100) as entry_at from purchases t1 join purchasedetails t2 on t1.id=t2.purchase_id join products t3 on t2.product_id=t3.id join vendors t4 on t1.vendor_id=t4.id join users t5 on t1.user_id=t5.id where (t3.part_name like @SearchText + '%') and t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.branch_id=@branch_id";
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp3_1), GridView3);
                }
            }
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            if (TextBox5.Text != "")
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
                GridView3.DataSource = null;
                GridView3.DataBind();

                if (DropDownList1.SelectedValue == "" || CheckBox1.Checked)
                {
                    SqlParameter[] sp3_1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@SearchText", SqlDbType.NVarChar, 128) { Value = TextBox5.Text },
                    };
                    strnewrecord = "";
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id desc) as sl,t2.id,t1.p_inv_no,concat(t4.code,'-' ,t4.name) as vendor,t1.bill_no,convert(varchar,t1.bill_date,103) as bill_date,convert(varchar,t1.grn_date,103) as grn_date,concat(t3.part_no,' # ',t3.part_name) as product_info,t2.cost_price,t2.mrp,t2.sailing_price,t2.quantity,(t2.cost_price*t2.quantity) as total_price,t5.user_name as user_name,convert(varchar,t1.entry_at,100) as entry_at from purchases t1 join purchasedetails t2 on t1.id=t2.purchase_id join products t3 on t2.product_id=t3.id join vendors t4 on t1.vendor_id=t4.id join users t5 on t1.user_id=t5.id where (t1.bill_no like @SearchText + '%') and t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2";
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp3_1), GridView3);
                }
                else
                {
                    SqlParameter[] sp3_1 =
                    {
                        new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        new SqlParameter("@SearchText", SqlDbType.NVarChar, 128) { Value = TextBox5.Text },
                    };
                    strnewrecord = "";
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id desc) as sl,t2.id,t1.p_inv_no,concat(t4.code,'-' ,t4.name) as vendor,t1.bill_no,convert(varchar,t1.bill_date,103) as bill_date,convert(varchar,t1.grn_date,103) as grn_date,concat(t3.part_no,' # ',t3.part_name) as product_info,t2.cost_price,t2.mrp,t2.sailing_price,t2.quantity,(t2.cost_price*t2.quantity) as total_price,t5.user_name as user_name,convert(varchar,t1.entry_at,100) as entry_at from purchases t1 join purchasedetails t2 on t1.id=t2.purchase_id join products t3 on t2.product_id=t3.id join vendors t4 on t1.vendor_id=t4.id join users t5 on t1.user_id=t5.id where (t1.bill_no like @SearchText + '%') and t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.branch_id=@branch_id";
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp3_1), GridView3);
                }
            }
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            if (TextBox6.Text != "")
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
                GridView3.DataSource = null;
                GridView3.DataBind();

                if (DropDownList1.SelectedValue == "" || CheckBox1.Checked)
                {
                    SqlParameter[] sp3_1 =
                    {
                         new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                         new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                         new SqlParameter("@SearchText", SqlDbType.BigInt) { Value = TextBox6.Text },
                    };
                    strnewrecord = "";
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id desc) as sl,t2.id,t1.p_inv_no,concat(t4.code,'-' ,t4.name) as vendor,t1.bill_no,convert(varchar,t1.bill_date,103) as bill_date,convert(varchar,t1.grn_date,103) as grn_date,concat(t3.part_no,' # ',t3.part_name) as product_info,t2.cost_price,t2.mrp,t2.sailing_price,t2.quantity,(t2.cost_price*t2.quantity) as total_price,t5.user_name as user_name,convert(varchar,t1.entry_at,100) as entry_at from purchases t1 join purchasedetails t2 on t1.id=t2.purchase_id join products t3 on t2.product_id=t3.id join vendors t4 on t1.vendor_id=t4.id join users t5 on t1.user_id=t5.id where (t1.p_inv_no like @SearchText + '%') and t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2";
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp3_1), GridView3);
                }
                else
                {
                    SqlParameter[] sp3_1 =
                    {
                         new SqlParameter("@bill_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                         new SqlParameter("@bill_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                         new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                         new SqlParameter("@SearchText", SqlDbType.BigInt) { Value = TextBox6.Text },
                    };
                    strnewrecord = "";
                    strnewrecord = "select ROW_NUMBER() over (order by t1.id desc) as sl,t2.id,t1.p_inv_no,concat(t4.code,'-' ,t4.name) as vendor,t1.bill_no,convert(varchar,t1.bill_date,103) as bill_date,convert(varchar,t1.grn_date,103) as grn_date,concat(t3.part_no,' # ',t3.part_name) as product_info,t2.cost_price,t2.mrp,t2.sailing_price,t2.quantity,(t2.cost_price*t2.quantity) as total_price,t5.user_name as user_name,convert(varchar,t1.entry_at,100) as entry_at from purchases t1 join purchasedetails t2 on t1.id=t2.purchase_id join products t3 on t2.product_id=t3.id join vendors t4 on t1.vendor_id=t4.id join users t5 on t1.user_id=t5.id where (t1.p_inv_no like @SearchText + '%') and t1.bill_date>=@bill_date1 and t1.bill_date<=@bill_date2 and t1.branch_id=@branch_id";
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp3_1), GridView3);
                }
            }
        }

		protected void GridView3_SelectedIndexChanged(object sender, EventArgs e)
		{
			Session["edit_purchase_bill_id2"] = GridView3.SelectedRow.Cells[5].Text;
			var alertScript = "window.open('PurchaseBillEdit.aspx');";
			ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
		}

		protected void GridView3_RowDataBound(object sender, GridViewRowEventArgs e)
        {
			if (e.Row.RowType == DataControlRowType.Header)
			{
				e.Row.Cells[0].Visible = false;
				e.Row.Cells[1].Visible = false;
				e.Row.Cells[4].Visible = false;
			}
			if (e.Row.RowType == DataControlRowType.DataRow)
            {
				if (Request.Cookies["utype"].Value == "Super Admin" || Request.Cookies["utype"].Value == "Admin")
				{

				}
				else
				{
					e.Row.Cells[1].Text = "";
					LinkButton btnEdit = (LinkButton)e.Row.FindControl("btnEdit");
					btnEdit.CssClass = "hide";
				}
				total1_1 = total1_1 + double.Parse(e.Row.Cells[11].Text);
                total2_1 = total2_1 + double.Parse(e.Row.Cells[12].Text);
				e.Row.Cells[0].Visible = false;
				e.Row.Cells[1].Visible = false;
				e.Row.Cells[4].Visible = false;
			}
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[10].Text = "Total: ";
                e.Row.Cells[11].Text = total1_1.ToString();
                e.Row.Cells[12].Text = total2_1.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[11].CssClass = "text-center font-weight-bold";
                e.Row.Cells[12].CssClass = "text-right font-weight-bold";
				e.Row.Cells[0].Visible = false;
				e.Row.Cells[1].Visible = false;
				e.Row.Cells[4].Visible = false;
			}
        }

        protected void GridView3_PreRender(object sender, EventArgs e)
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

        protected void btnProductList_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            SqlParameter[] sp3 =
            {
                new SqlParameter("@purchase_id", SqlDbType.BigInt) { Value = grdrow.Cells[0].Text },
            };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select ROW_NUMBER() over (order by t1.id) as 'Sl',concat(t3.name,' ## ',t2.part_no,'-',t2.part_name) as 'Product Info'," +
                "FORMAT(t1.cost_price,'N2') as 'Cost Price',FORMAT(t1.sailing_price,'N2') as 'Sailing Price',FORMAT(t1.mrp,'N2') as 'MRP',t1.quantity as 'Quantity'," +
                "FORMAT((t1.cost_price*t1.quantity),'N2') as 'Total Price' from purchasedetails t1 join products t2 on t1.product_id=t2.id " +
                "join subcategories t3 on t2.category_id=t3.id where t1.purchase_id=@purchase_id", sp3), GridView2);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#PurchaseProductModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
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

            crystalReport1.SetDataSource(dt); // Error occured Here

            //Response.Buffer = false;
            //Response.ClearContent();
            //Response.ClearHeaders();

            try
            {
                string exportPath = Server.MapPath("~/Reports/zahid.pdf");
                crystalReport1.ExportToDisk(ExportFormatType.PortableDocFormat, exportPath);
                //Response.Redirect("ViewPDF.aspx?reportFile=" + exportPath);
                Response.Write("<script>");
                Response.Write("window.open('ViewPDF.aspx?reportFile=" + Server.UrlEncode(exportPath) + "','_blank')");
                Response.Write("<" + "/script>");
                //crystalReport1.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, "Customers");
            }

            catch (Exception ex)
            {
                Response.Write(ex.Message.ToString());
            }
        }
    }
}