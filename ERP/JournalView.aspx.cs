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
    public partial class JournalView : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        public static int buttonclick = 0;
        double total1 = 0, total2 = 0;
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
                        if (dbConnection.IsExistWithParameter("select * from accuserpermissions where user_id=@user_id and nurl=@nurl", sp))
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
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,shortname from journaltypes where status=1"), DropDownList2, "shortname", "id");
        }
        //1st Search
        protected void Button2_Click(object sender, EventArgs e)
        {
            GridView1.DataSource = null;
            GridView1.DataBind();
            strnewrecord = "";
            if ((CheckBox1.Checked || DropDownList1.SelectedValue == "") && (CheckBox2.Checked || DropDownList2.SelectedValue == ""))
            {
                SqlParameter[] sp1 =
                    {
                        new SqlParameter("@vchdate1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@vchdate2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                    };
                strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t2.name as branch,t1.vchno,convert(varchar,t1.vchdate,103) as vchdate,t3.name as vchtype,t1.debit,t1.credit,(case when t1.status=0 then 'Not Posted' else 'Posted' end) as status,t1.fromwhere,(case when t1.fromwhere=1 then t1.purchase_id when t1.fromwhere=2 then t1.vendorpayment_id when t1.fromwhere=3 then t1.sale_id when t1.fromwhere=4 then t1.customerpayment_id else '' end) as invrelation from journalposts t1 join branches t2 on t1.branch_id=t2.id join journaltypes t3 on t1.vchtype_id=t3.id where t1.vchdate >= @vchdate1 and t1.vchdate <= @vchdate2";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1), GridView1);
            }
            else if (CheckBox1.Checked == false && (CheckBox2.Checked || DropDownList2.SelectedValue == ""))
            {
                SqlParameter[] sp2 =
                    {
                        new SqlParameter("@vchdate1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@vchdate2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                    };
                strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t2.name as branch,t1.vchno,convert(varchar,t1.vchdate,103) as vchdate,t3.name as vchtype,t1.debit,t1.credit,(case when t1.status=0 then 'Not Posted' else 'Posted' end) as status,t1.fromwhere,(case when t1.fromwhere=1 then t1.purchase_id when t1.fromwhere=2 then t1.vendorpayment_id when t1.fromwhere=3 then t1.sale_id when t1.fromwhere=4 then t1.customerpayment_id else '' end) as invrelation from journalposts t1 join branches t2 on t1.branch_id=t2.id join journaltypes t3 on t1.vchtype_id=t3.id where t1.vchdate >= @vchdate1 and t1.vchdate <= @vchdate2 and t1.branch_id=@branch_id";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp2), GridView1);
            }
            else if ((CheckBox1.Checked || DropDownList1.SelectedValue == "") && CheckBox2.Checked == false)
            {
                SqlParameter[] sp3 =
                    {
                        new SqlParameter("@vchdate1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@vchdate2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@vchtype_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                    };
                strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t2.name as branch,t1.vchno,convert(varchar,t1.vchdate,103) as vchdate,t3.name as vchtype,t1.debit,t1.credit,(case when t1.status=0 then 'Not Posted' else 'Posted' end) as status,t1.fromwhere,(case when t1.fromwhere=1 then t1.purchase_id when t1.fromwhere=2 then t1.vendorpayment_id when t1.fromwhere=3 then t1.sale_id when t1.fromwhere=4 then t1.customerpayment_id else '' end) as invrelation from journalposts t1 join branches t2 on t1.branch_id=t2.id join journaltypes t3 on t1.vchtype_id=t3.id where t1.vchdate >= @vchdate1 and t1.vchdate <= @vchdate2 and t1.vchtype_id=@vchtype_id";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp3), GridView1);
            }
            else
            {
                SqlParameter[] sp4 =
                    {
                        new SqlParameter("@vchdate1", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)) },
                        new SqlParameter("@vchdate2", SqlDbType.Date) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)) },
                        new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        new SqlParameter("@vchtype_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                    };
                strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t2.name as branch,t1.vchno,convert(varchar,t1.vchdate,103) as vchdate,t3.name as vchtype,t1.debit,t1.credit,(case when t1.status=0 then 'Not Posted' else 'Posted' end) as status,t1.fromwhere,(case when t1.fromwhere=1 then t1.purchase_id when t1.fromwhere=2 then t1.vendorpayment_id when t1.fromwhere=3 then t1.sale_id when t1.fromwhere=4 then t1.customerpayment_id else '' end) as invrelation from journalposts t1 join branches t2 on t1.branch_id=t2.id join journaltypes t3 on t1.vchtype_id=t3.id where t1.vchdate >= @vchdate1 and t1.vchdate <= @vchdate2 and t1.branch_id=@branch_id and t1.vchtype_id=@vchtype_id";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp4), GridView1);
            }
            buttonclick = 2;
        }
        //2nd Search
        protected void Button3_Click(object sender, EventArgs e)
        {
            GridView1.DataSource = null;
            GridView1.DataBind();
            strnewrecord = "";
            if (BaseClass.NumericHelper.Val(TextBox3.Text) > 0)
            {
                SqlParameter[] sp1 =
                    {
                        new SqlParameter("@vchno", SqlDbType.BigInt) { Value = Convert.ToDateTime(myBaseClass.getdate(TextBox3.Text)) },
                    };
                strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t2.name as branch,t1.vchno,convert(varchar,t1.vchdate,103) as vchdate,t3.name as vchtype,t1.debit,t1.credit,(case when t1.status=0 then 'Not Posted' else 'Posted' end) as status,t1.fromwhere,(case when t1.fromwhere=1 then t1.purchase_id when t1.fromwhere=2 then t1.vendorpayment_id when t1.fromwhere=3 then t1.sale_id when t1.fromwhere=4 then t1.customerpayment_id else '' end) as invrelation from journalposts t1 join branches t2 on t1.branch_id=t2.id join journaltypes t3 on t1.vchtype_id=t3.id where t1.vchno=@vchno";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp1), GridView1);
            }
            buttonclick = 3;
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
            //Session["purchase_bill_id"] = GridView1.SelectedRow.Cells[0].Text;
            //var alertScript = "window.open('EditPurchaseBill.aspx');";
            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
        }
        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 2].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 2].Visible = false;
                e.Row.Cells[10].Font.Size = 15;
                e.Row.Cells[10].BackColor = System.Drawing.Color.Red;
                e.Row.Cells[10].ForeColor = System.Drawing.Color.White;
                if (e.Row.Cells[e.Row.Cells.Count - 2].Text != "&nbsp;")
                {
                    LinkButton btnEdit = (LinkButton)e.Row.FindControl("btnEdit");
                    LinkButton btnDelete = (LinkButton)e.Row.FindControl("btnDelete");
                    btnEdit.CssClass = "hide";
                    btnDelete.CssClass = "hide";
                }
                if (e.Row.Cells[e.Row.Cells.Count - 3].Text == "Posted")
                {
                    if (Request.Cookies["utype"].Value == "Super Admin" || Request.Cookies["utype"].Value == "Admin")
                    {

                    }
                    else
                    {
                        CheckBox chk1 = (CheckBox)e.Row.FindControl("CheckBox12");
                        LinkButton btnEdit = (LinkButton)e.Row.FindControl("btnEdit");
                        LinkButton btnDelete = (LinkButton)e.Row.FindControl("btnDelete");
                        btnEdit.CssClass = "hide";
                        btnDelete.CssClass = "hide";
                        chk1.CssClass = "hide";
                    }
                }
                total1 = total1 + double.Parse(e.Row.Cells[8].Text);
                total2 = total2 + double.Parse(e.Row.Cells[9].Text);
                e.Row.Cells[8].Text = double.Parse(e.Row.Cells[8].Text).ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[9].Text = double.Parse(e.Row.Cells[9].Text).ToString("N2", new CultureInfo("bn-BD"));
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 2].Visible = false;
                e.Row.Cells[7].Text = "Total: ";
                e.Row.Cells[8].Text = total1.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[9].Text = total2.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[7].CssClass = "text-right font-weight-bold";
                e.Row.Cells[8].CssClass = "text-right font-weight-bold";
                e.Row.Cells[9].CssClass = "text-right font-weight-bold";
            }
        }
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            Print(Convert.ToInt64(grdrow.Cells[0].Text));
        }
        //Posted Button
        protected void Button4_Click(object sender, EventArgs e)
        {
            int count = 0;
            if (GridView1.Rows.Count > 0)
            {
                string strconnection = dbConnection.strconnection;
                SqlConnection myConnection = new SqlConnection(strconnection);
                SqlTransaction transaction;
                myConnection.Open();
                transaction = myConnection.BeginTransaction();
                try
                {
                    for (int i = 0; i < GridView1.Rows.Count; i++)
                    {
                        CheckBox chk1 = (CheckBox)GridView1.Rows[i].FindControl("CheckBox12");
                        if (chk1.Checked)
                        {
                            HiddenField hf1 = (HiddenField)GridView1.Rows[i].FindControl("HiddenField1");
                            strnewrecord = "";
                            strnewrecord = strnewrecord + "update journalposts set status=1 where id=@id";
                            SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@id", hf1.Value);
                            myCommand.ExecuteNonQuery();

                            strnewrecord = "";
                            strnewrecord = strnewrecord + "update journalpostdetails set status=1 where journalpost_id=@journalpost_id";
                            myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                            myCommand.Parameters.AddWithValue("@journalpost_id", hf1.Value);
                            myCommand.ExecuteNonQuery();

                            if (GridView1.Rows[i].Cells[GridView1.Rows[i].Cells.Count - 2].Text == "1")
                            {
                                strnewrecord = "";
                                strnewrecord = strnewrecord + "update purchases set status=1 where id=@id";
                                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                                myCommand.Parameters.AddWithValue("@id", GridView1.Rows[i].Cells[GridView1.Rows[i].Cells.Count - 1].Text);
                                myCommand.ExecuteNonQuery();

                                strnewrecord = "";
                                strnewrecord = strnewrecord + "update purchasedetails set status=1 where purchase_id=@purchase_id";
                                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                                myCommand.Parameters.AddWithValue("@purchase_id", GridView1.Rows[i].Cells[GridView1.Rows[i].Cells.Count - 1].Text);
                                myCommand.ExecuteNonQuery();
                            }
                            if (GridView1.Rows[i].Cells[GridView1.Rows[i].Cells.Count - 2].Text == "2")
                            {
                                strnewrecord = "";
                                strnewrecord = strnewrecord + "update vendorpayments set status=1 where id=@id";
                                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                                myCommand.Parameters.AddWithValue("@id", GridView1.Rows[i].Cells[GridView1.Rows[i].Cells.Count - 1].Text);
                                myCommand.ExecuteNonQuery();
                            }
                            if (GridView1.Rows[i].Cells[GridView1.Rows[i].Cells.Count - 2].Text == "3")
                            {
                                strnewrecord = "";
                                strnewrecord = strnewrecord + "update sales set status=1 where id=@id";
                                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                                myCommand.Parameters.AddWithValue("@id", GridView1.Rows[i].Cells[GridView1.Rows[i].Cells.Count - 1].Text);
                                myCommand.ExecuteNonQuery();

                                strnewrecord = "";
                                strnewrecord = strnewrecord + "update saledetails set status=1 where sale_id=@sale_id";
                                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                                myCommand.Parameters.AddWithValue("@sale_id", GridView1.Rows[i].Cells[GridView1.Rows[i].Cells.Count - 1].Text);
                                myCommand.ExecuteNonQuery();
                            }
                            if (GridView1.Rows[i].Cells[GridView1.Rows[i].Cells.Count - 2].Text == "4")
                            {
                                strnewrecord = "";
                                strnewrecord = strnewrecord + "update customerpayments set status=1 where id=@id";
                                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                                myCommand.Parameters.AddWithValue("@id", GridView1.Rows[i].Cells[GridView1.Rows[i].Cells.Count - 1].Text);
                                myCommand.ExecuteNonQuery();
                            }
                            if (GridView1.Rows[i].Cells[GridView1.Rows[i].Cells.Count - 2].Text == "5")
                            {
                                strnewrecord = "";
                                strnewrecord = strnewrecord + "update opjobsheets set status=1 where job_id=@job_id";
                                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                                myCommand.Parameters.AddWithValue("@job_id", GridView1.Rows[i].Cells[GridView1.Rows[i].Cells.Count - 1].Text);
                                myCommand.ExecuteNonQuery();
                            }
                        }
                    }
                    transaction.Commit();
                    myConnection.Close();
                    count = 1;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    myConnection.Close();
                    Response.Write(ex.Message);
                }
                if (count == 1)
                {
                    var alertScript = "alert('Posted Successfully...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                }
            }
            if (buttonclick == 2)
            {
                Button2_Click(sender, e);
            }
            if (buttonclick == 3)
            {
                Button3_Click(sender, e);
            }
        }
        //Gridview Delete Link
        protected void btnDelete_Click(object sender, EventArgs e)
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
                strnewrecord = strnewrecord + "delete from journalposts where id=@id";
                SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@id", grdrow.Cells[0].Text);
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from journalpostdetails where journalpost_id=@journalpost_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@journalpost_id", grdrow.Cells[0].Text);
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
            if (buttonclick == 2)
            {
                Button2_Click(sender, e);
            }
            if (buttonclick == 3)
            {
                Button3_Click(sender, e);
            }
        }
        public void Print(long journalpost_id)
        {
            string CompanyName = dbConnection.GetColumnValWithoutParameter("select name from companysetup", "name");
            string Address = dbConnection.GetColumnValWithoutParameter("select address from companysetup", "address");
            string Branch = DropDownList1.SelectedItem.Text;
            if (CheckBox1.Checked || DropDownList1.SelectedValue == "")
            {
                Branch = "All";
            }
            string Info = "";
            if (CheckBox2.Checked || DropDownList2.SelectedValue == "")
            {
                Info = "All";
            }
            else
            {
                Info = dbConnection.GetColumnValWithoutParameter("select name from journaltypes where id='" + DropDownList2.SelectedValue + "'", "name");
            }
            strnewrecord = "";
            strnewrecord = "select vchno,convert(varchar,vchdate,103) as vchdate,(case when status=0 then 'No' else 'Yes' end) as status,debit from journalposts where id='" + journalpost_id + "'";

            DataSet myDadaSet = dbConnection.GetDataSetWithoutParameter(strnewrecord);
            string VoucherNo = myDadaSet.Tables[0].Rows[0]["vchno"].ToString();
            string VoucherDate = myDadaSet.Tables[0].Rows[0]["vchdate"].ToString();
            string Posted = myDadaSet.Tables[0].Rows[0]["status"].ToString();
            decimal amount = Convert.ToDecimal(myDadaSet.Tables[0].Rows[0]["debit"].ToString());

            AmountInWords amountInWords = new AmountInWords();

            string InWords = amountInWords.DecimalToWords(amount);

            myDadaSet.Clear();
            myDadaSet.Dispose();

            strnewrecord = "";
            strnewrecord = "select convert(varchar,ROW_NUMBER() over (order by t1.id)) as char1,t3.accno as char2,t3.name as char3,t1.remarks as char4,t1.chqno as char5,t1.debit as num1,t1.credit as num2 from journalpostdetails t1 join chartofaccounts t3 on t1.chartofaccount_id=t3.id where t1.journalpost_id='" + journalpost_id + "'";

            DataTable dt = dbConnection.GetDataTableWithoutParameter(strnewrecord);

            ReportDocument crystalReport1 = new ReportDocument();

            crystalReport1.Load(Server.MapPath("~/CrystalReports/VoucherPrint.rpt"));
            crystalReport1.DataDefinition.FormulaFields["CompanyName"].Text = "'" + CompanyName + "'";
            crystalReport1.DataDefinition.FormulaFields["Address"].Text = "'" + Address + "'";
            crystalReport1.DataDefinition.FormulaFields["Branch"].Text = "'Branch : " + Branch + "'";
            crystalReport1.DataDefinition.FormulaFields["Info"].Text = "'Voucher Type : " + Info + "'";
            crystalReport1.DataDefinition.FormulaFields["VoucherNo"].Text = "'Voucher No : " + VoucherNo + "'";
            crystalReport1.DataDefinition.FormulaFields["VoucherDate"].Text = "'Voucher Date : " + VoucherDate + "'";
            crystalReport1.DataDefinition.FormulaFields["Posted"].Text = "'Posted : " + Posted + "'";
            crystalReport1.DataDefinition.FormulaFields["InWords"].Text = "'InWords : " + InWords + " Taka Only'";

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