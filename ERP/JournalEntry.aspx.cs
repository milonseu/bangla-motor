using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;
using ERP.App_Code;
using System;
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
    public partial class JournalEntry : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        double totalDebit = 0.00, totalCredit = 0.00;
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
                        myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from branches where status=1"), DropDownList2, "name", "id");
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
                            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithParameter("select t1.id,t1.name from branches t1 join users t2 on t1.id = t2.branch_id where t1.status=1 and t2.id=@id", sp147), DropDownList2, "name", "id");
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('You need to check your mental condition...'); window.location='http://" + Request.Url.Authority + Request.ApplicationPath + "/DashBoard.aspx';", true);
                        }
                    }
                }
            }
        }
        public void GetData()
        {
            DataTable dt = new DataTable();
            DataColumn dc1 = new DataColumn("Sl");
            DataColumn dc2 = new DataColumn("Head of Accounts");
            DataColumn dc3 = new DataColumn("Debit");
            DataColumn dc4 = new DataColumn("Credit");
            DataColumn dc5 = new DataColumn("Chq No");
            DataColumn dc6 = new DataColumn("Chq Date");
            DataColumn dc7 = new DataColumn("Ref No");
            DataColumn dc8 = new DataColumn("Narration");
            DataColumn dc9 = new DataColumn("chartofaccount_id");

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

            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from businessyear where status=1 and closing_status=0"), DropDownList1, "name", "id");
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,shortname from journaltypes where status=1 order by id"), DropDownList3, "shortname", "id");
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,('('+accno+') ' + name) as name from chartofaccounts where status=1 and alevel>2 and groupby=0 order by name"), DropDownList4, "name", "id");
            DropDownList5.Items.Clear();
            DropDownList5.Items.Insert(0, new ListItem("--Select--", ""));
            DropDownList5.Items.Insert(1, new ListItem("Debit", "1"));
            DropDownList5.Items.Insert(2, new ListItem("Credit", "2"));
        }
        protected void BindGrid()
        {
            GridView1.DataSource = ViewState["dt"] as DataTable;
            GridView1.DataBind();
        }
        //Refresh Button
        protected void Button3_Click(object sender, EventArgs e)
        {
            DropDownList1.SelectedIndex = 0;
            DropDownList2.SelectedIndex = 0;
            DropDownList3.SelectedIndex = 0;
            DropDownList4.SelectedIndex = 0;
            DropDownList5.SelectedIndex = 0;
            TextBox1.Text = DateTime.Now.ToString("dd/MM/yyyy");
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
            TextBox7.Text = "";
            DataTable dt = ViewState["dt"] as DataTable;
            dt.Rows.Clear();
            ViewState["dt"] = dt;
            BindGrid();
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            if (BaseClass.NumericHelper.Val(TextBox3.Text) > 0 && DropDownList4.SelectedValue != "" && DropDownList5.SelectedValue != "")
            {
                DataTable dt = ViewState["dt"] as DataTable;
                double debit_amount = 0;
                double credit_amount = 0;
                if (DropDownList5.SelectedValue == "1")
                {
                    debit_amount = BaseClass.NumericHelper.Val(TextBox3.Text);
                }
                if (DropDownList5.SelectedValue == "2")
                {
                    credit_amount = BaseClass.NumericHelper.Val(TextBox3.Text);
                }
                dt.Rows.Add("", DropDownList4.SelectedItem.Text, debit_amount, credit_amount, TextBox4.Text, TextBox5.Text, TextBox6.Text, TextBox7.Text, DropDownList4.SelectedValue);
                ViewState["dt"] = dt;
                BindGrid();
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

                totalDebit = totalDebit + Convert.ToDouble(e.Row.Cells[3].Text);
                totalCredit = totalCredit + Convert.ToDouble(e.Row.Cells[4].Text);
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;

                e.Row.Cells[2].Text = "Total: ";
                e.Row.Cells[3].Text = totalDebit.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[4].Text = totalCredit.ToString("N2", new CultureInfo("bn-BD"));
                e.Row.Cells[2].CssClass = "text-right font-weight-bold";
                e.Row.Cells[3].CssClass = "text-right font-weight-bold";
                e.Row.Cells[4].CssClass = "text-right font-weight-bold";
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
        protected void Button2_Click(object sender, EventArgs e)
        {
            string year = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)).ToString("yyyy");
            if (year != DropDownList1.SelectedItem.Text)
            {
                var alertScript = "alert('Voucher Date must be in business year!...')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }
            SqlParameter[] sp111 =
            {
                new SqlParameter("fyear_id", SqlDbType.BigInt) {Value=DropDownList1.SelectedValue},
                new SqlParameter("branch_id", SqlDbType.BigInt) {Value=DropDownList2.SelectedValue},
            };
            string vchno = dbConnection.GetColumnVal("select max(vchno) as vchno from journalposts where fyear_id=@fyear_id and branch_id=@branch_id", "vchno", sp111);
            if (vchno == "")
            {

                if (DropDownList2.SelectedValue.Length > 1)
                {
                    vchno = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)).ToString("yy") + "0" + DropDownList2.SelectedValue + "00001";
                }
                else if (DropDownList2.SelectedValue.Length > 2)
                {
                    vchno = Convert.ToDateTime(myBaseClass.getdate(TextBox2.Text)).ToString("yy") + DropDownList2.SelectedValue + "00001";
                }
                else
                {
                    vchno = Convert.ToDateTime(myBaseClass.getdate(TextBox1.Text)).ToString("yy") + "00" + DropDownList2.SelectedValue + "00001";
                }
            }
            else
            {
                vchno = (Int64.Parse(vchno) + 1).ToString();
            }
            int count = 0;
            long journalpost_id = 0;
            if (GridView1.Rows.Count < 1)
            {
                var alertScript = "alert('No Data Found!...')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }
            if (GridView1.FooterRow.Cells[3].Text == GridView1.FooterRow.Cells[4].Text && BaseClass.NumericHelper.Val(GridView1.FooterRow.Cells[3].Text) > 0 && BaseClass.NumericHelper.Val(GridView1.FooterRow.Cells[4].Text) > 0)
            {
                string strconnection = dbConnection.strconnection;
                SqlConnection myConnection = new SqlConnection(strconnection);
                SqlTransaction transaction;
                myConnection.Open();
                transaction = myConnection.BeginTransaction();

                try
                {
                    strnewrecord = "";
                    strnewrecord = @"insert into journalposts (fyear_id,branch_id,vchno,vchdate,vchtype_id,debit,credit,remarks,user_id) 
                                values (@fyear_id,@branch_id,@vchno,@vchdate,@vchtype_id,@debit,@credit,@remarks,@user_id);SELECT CAST(scope_identity() AS bigint)";
                    SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@fyear_id", DropDownList1.SelectedValue);
                    myCommand.Parameters.AddWithValue("@branch_id", DropDownList2.SelectedValue);
                    myCommand.Parameters.AddWithValue("@vchno", vchno);
                    myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox1.Text));
                    myCommand.Parameters.AddWithValue("@vchtype_id", DropDownList3.SelectedValue);
                    myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(GridView1.FooterRow.Cells[3].Text));
                    myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(GridView1.FooterRow.Cells[4].Text));
                    myCommand.Parameters.AddWithValue("@remarks", TextBox2.Text.Replace("&nbsp;", ""));
                    myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                    journalpost_id = (long)myCommand.ExecuteScalar();

                    for (int i = 0; i < GridView1.Rows.Count; i++)
                    {
                        SqlParameter[] sp999 =
                        {
                            new SqlParameter("id", SqlDbType.BigInt) {Value=GridView1.Rows[i].Cells[9].Text}
                        };
                        string ditype = dbConnection.GetColumnVal("select ditype from chartofaccounts where id=@id", "ditype", sp999);
                        SqlParameter[] sp998 =
                        {
                            new SqlParameter("id", SqlDbType.BigInt) {Value=GridView1.Rows[i].Cells[9].Text}
                        };
                        string whereto = dbConnection.GetColumnVal("select whereto from chartofaccounts where id=@id", "whereto", sp998);
                        strnewrecord = "";
                        strnewrecord = @"insert into journalpostdetails (fyear_id,branch_id,journalpost_id,chartofaccount_id,vchno,vchdate,vchtype_id,debit,credit,chqno,chqdate,refno,remarks,ditype,whereto) 
                                values (@fyear_id,@branch_id,@journalpost_id,@chartofaccount_id,@vchno,@vchdate,@vchtype_id,@debit,@credit,@chqno,@chqdate,@refno,@remarks,@ditype,@whereto)";
                        myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                        myCommand.Parameters.AddWithValue("@fyear_id", DropDownList1.SelectedValue);
                        myCommand.Parameters.AddWithValue("@branch_id", DropDownList2.SelectedValue);
                        myCommand.Parameters.AddWithValue("@journalpost_id", journalpost_id);
                        myCommand.Parameters.AddWithValue("@chartofaccount_id", GridView1.Rows[i].Cells[9].Text);
                        myCommand.Parameters.AddWithValue("@vchno", vchno);
                        myCommand.Parameters.AddWithValue("@vchdate", myBaseClass.getdate(TextBox1.Text));
                        myCommand.Parameters.AddWithValue("@vchtype_id", DropDownList3.SelectedValue);
                        myCommand.Parameters.AddWithValue("@debit", BaseClass.NumericHelper.Val(GridView1.Rows[i].Cells[3].Text));
                        myCommand.Parameters.AddWithValue("@credit", BaseClass.NumericHelper.Val(GridView1.Rows[i].Cells[4].Text));
                        myCommand.Parameters.AddWithValue("@chqno", GridView1.Rows[i].Cells[5].Text.Replace("&nbsp;", ""));
                        if (GridView1.Rows[i].Cells[6].Text == "&nbsp;")
                        {
                            myCommand.Parameters.AddWithValue("@chqdate", DBNull.Value);
                        }
                        else
                        {
                            myCommand.Parameters.AddWithValue("@chqdate", myBaseClass.getdate(GridView1.Rows[i].Cells[6].Text));
                        }
                        myCommand.Parameters.AddWithValue("@refno", GridView1.Rows[i].Cells[7].Text.Replace("&nbsp;", ""));
                        myCommand.Parameters.AddWithValue("@remarks", GridView1.Rows[i].Cells[8].Text.Replace("&nbsp;", ""));
                        myCommand.Parameters.AddWithValue("@ditype", ditype);
                        myCommand.Parameters.AddWithValue("@whereto", whereto);
                        myCommand.ExecuteNonQuery();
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
                    Button3_Click(sender, e);
                    Print(journalpost_id);
                }
            }
            else
            {
                var alertScript = "alert('Debit Crebit must be equal!...')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
            }
        }
        public void Print(long journalpost_id)
        {
            string CompanyName = dbConnection.GetColumnValWithoutParameter("select name from companysetup", "name");
            string Address = dbConnection.GetColumnValWithoutParameter("select address from companysetup", "address");
            string Branch = DropDownList2.SelectedItem.Text;
            string Info = dbConnection.GetColumnValWithoutParameter("select name from journaltypes where id='" + DropDownList3.SelectedValue + "'", "name");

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