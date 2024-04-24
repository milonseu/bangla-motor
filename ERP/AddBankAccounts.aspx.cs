using DAL;
using ERP.App_Code;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class AddBankAccounts : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        static string routing_no = "";
        static string account_no = "";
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
                    if (Request.Cookies["utype"].Value == "Super Admin")
                    {
                        GetData();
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
            Button2.Visible = true;
            Button3.Visible = false;
            Button4.Visible = false;
            Button5.Visible = true;
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select accno,('('+accno+') ' + name) as name from chartofaccounts where status=1 and alevel>2 and groupby=0 order by name"), DropDownList1, "name", "accno");
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from branches where status=1"), DropDownList2, "name", "id");
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter("select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,t3.name as branch,t1.bank_name,t1.branch_name,t1.routing_no,t1.account_no,t1.accno,t1.remarks,(case when t1.status=1 then 'Active' else 'Inactive' end) as status,t1.status as status1 from bankaccounts t1 join branches t3 on t1.branch_id=t3.id"), GridView1);
        }
        //Submit
        protected void Button2_Click(object sender, EventArgs e)
        {
            SqlParameter[] sp111 =
            {
                new SqlParameter("@routing_no", SqlDbType.NVarChar, 32) { Value = TextBox3.Text },
                new SqlParameter("@account_no", SqlDbType.NVarChar, 32) { Value = TextBox4.Text }
            };
            if (dbConnection.IsExistWithParameter("select * from bankaccounts where routing_no=@routing_no and account_no=@account_no", sp111))
            {
                string alertScript = "alert('This bank already has that account!...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                return;
            }
            int check = 0;
            if (check == 0)
            {
                strnewrecord = "";
                strnewrecord = "insert into bankaccounts (branch_id,bank_name,branch_name,routing_no,account_no,accno,remarks,user_id) values(@branch_id,@bank_name,@branch_name,@routing_no,@account_no,@accno,@remarks,@user_id)";
                SqlParameter[] sp1 =
                        {
                            new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                            new SqlParameter("@bank_name", SqlDbType.NVarChar, 128) { Value = TextBox1.Text },
                            new SqlParameter("@branch_name", SqlDbType.NVarChar, 128) { Value = TextBox2.Text },
                            new SqlParameter("@routing_no", SqlDbType.NVarChar, 32) { Value = TextBox3.Text },
                            new SqlParameter("@account_no", SqlDbType.NVarChar, 32) { Value = TextBox4.Text },
                            new SqlParameter("@accno", SqlDbType.NVarChar, 16) { Value = DropDownList1.SelectedValue },
                            new SqlParameter("@remarks", SqlDbType.NVarChar, 255) { Value = TextBox5.Text },
                            new SqlParameter("@user_id", SqlDbType.BigInt) { Value = Request.Cookies["uid"].Value }
                        };
                dbConnection.ExecuteQuery(strnewrecord, sp1);
                check = 1;
            }
            if (check > 0)
            {
                string alertScript = "alert('Bank Account Submitted Successfully...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                Button5_Click(sender, e);
            }
            else
            {
                string alertScript = "alert('Error...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }
        }
        protected void GridView1_PreRender(object sender, EventArgs e)
        {
            GridView gv = (GridView)sender;
            if ((gv.ShowHeader == true && gv.Rows.Count > 0)
                || (gv.ShowHeaderWhenEmpty == true))
            {
                //Force GridView to use <thead> instead of <tbody>
                gv.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            if (gv.ShowFooter == true && gv.Rows.Count > 0)
            {
                //Force GridView to use <tfoot> instead of <tbody>
                gv.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }
        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Center;

                if (e.Row.Cells[e.Row.Cells.Count - 1].Text == "1")
                {
                    e.Row.Cells[e.Row.Cells.Count - 2].CssClass = "joniStatus text-center";

                }
                if (e.Row.Cells[e.Row.Cells.Count - 1].Text == "0")
                {
                    e.Row.Cells[e.Row.Cells.Count - 2].CssClass = "joniStatus1 text-center";
                }
            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtHiddenId.Text = GridView1.SelectedRow.Cells[0].Text;
            for (int i = 0; i < DropDownList2.Items.Count; i++)
            {
                if (DropDownList2.Items[i].Text == GridView1.SelectedRow.Cells[3].Text)
                {
                    DropDownList2.SelectedIndex = i;
                }
            }
            TextBox1.Text = GridView1.SelectedRow.Cells[4].Text;
            TextBox2.Text = GridView1.SelectedRow.Cells[5].Text;
            TextBox3.Text = GridView1.SelectedRow.Cells[6].Text;
            routing_no = GridView1.SelectedRow.Cells[6].Text;
            TextBox4.Text = GridView1.SelectedRow.Cells[7].Text;
            account_no = GridView1.SelectedRow.Cells[7].Text;
            for (int i = 0; i < DropDownList1.Items.Count; i++)
            {
                if (DropDownList1.Items[i].Value == GridView1.SelectedRow.Cells[8].Text)
                {
                    DropDownList1.SelectedIndex = i;
                }
            }
            TextBox5.Text = GridView1.SelectedRow.Cells[9].Text;

            Button2.Visible = false;
            Button3.Visible = true;
            Button4.Visible = true;
            Button5.Visible = true;
        }
        //Status Modal
        protected void btnStatus_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            txtStatusId.Text = grdrow.Cells[0].Text;
            if (grdrow.Cells[grdrow.Cells.Count - 1].Text == "1")
            {
                lblStatus.Text = "Active";
            }
            if (grdrow.Cells[grdrow.Cells.Count - 1].Text == "0")
            {
                lblStatus.Text = "Inactive";
            }
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#statusModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }
        //Change Status
        protected void btnChangeStatus_Click(object sender, EventArgs e)
        {
            strnewrecord = "";
            if (lblStatus.Text == "Active")
            {
                strnewrecord = "update bankaccounts set status=0,updated_at=getdate() where id=@id";
            }
            if (lblStatus.Text == "Inactive")
            {
                strnewrecord = "update bankaccounts set status=1,updated_at=getdate() where id=@id";
            }
            SqlParameter[] sp2 =
                        {
                            new SqlParameter("@id", SqlDbType.BigInt) { Value = txtStatusId.Text }
                        };
            dbConnection.ExecuteQuery(strnewrecord, sp2);

            Button5_Click(sender, e);

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#statusModal').modal('hide');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }
        //Edit
        protected void Button3_Click(object sender, EventArgs e)
        {
            if (TextBox3.Text != routing_no && TextBox4.Text != account_no)
            {
                SqlParameter[] sp111 =
                {
                    new SqlParameter("@routing_no", SqlDbType.NVarChar, 32) { Value = TextBox3.Text },
                    new SqlParameter("@account_no", SqlDbType.NVarChar, 32) { Value = TextBox4.Text }
                };
                if (dbConnection.IsExistWithParameter("select * from bankaccounts where routing_no=@routing_no and account_no=@account_no", sp111))
                {
                    string alertScript = "alert('This bank already has that account!...');";
                    ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                    return;
                }
            }

            int check = 0;
            if (check == 0)
            {
                strnewrecord = "";
                strnewrecord = "update bankaccounts set branch_id=@branch_id,bank_name=@bank_name,branch_name=@branch_name,routing_no=@routing_no,account_no=@account_no,accno=@accno,user_id=@user_id,updated_at=getdate() where id=@id";
                SqlParameter[] sp3 =
                        {
                            new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                            new SqlParameter("@bank_name", SqlDbType.NVarChar, 128) { Value = TextBox1.Text },
                            new SqlParameter("@branch_name", SqlDbType.NVarChar, 128) { Value = TextBox2.Text },
                            new SqlParameter("@routing_no", SqlDbType.NVarChar, 32) { Value = TextBox3.Text },
                            new SqlParameter("@account_no", SqlDbType.NVarChar, 32) { Value = TextBox4.Text },
                            new SqlParameter("@accno", SqlDbType.NVarChar, 16) { Value = DropDownList1.SelectedValue },
                            new SqlParameter("@remarks", SqlDbType.NVarChar, 255) { Value = TextBox5.Text },
                            new SqlParameter("@user_id", SqlDbType.BigInt) { Value = Request.Cookies["uid"].Value },
                            new SqlParameter("@id", SqlDbType.BigInt) { Value = txtHiddenId.Text }
                        };
                dbConnection.ExecuteQuery(strnewrecord, sp3);
                check = 1;
            }
            if (check > 0)
            {
                string alertScript = "alert('Bank Account Updated Successfully...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                Button5_Click(sender, e);
            }
            else
            {
                string alertScript = "alert('Error...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }
        }
        //Gridview Delete Link
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            SqlParameter[] sp4 =
                        {
                            new SqlParameter("@bank_id", SqlDbType.BigInt) { Value = grdrow.Cells[0].Text }
                        };
            SqlParameter[] sp444 =
                        {
                            new SqlParameter("@bank_id", SqlDbType.BigInt) { Value = grdrow.Cells[0].Text }
                        };
            if (dbConnection.IsExistWithParameter("select * from vendorpayments where bank_id = @bank_id", sp4) || dbConnection.IsExistWithParameter("select * from customerpayments where bank_id = @bank_id", sp444))
            {
                var alertScript = "alert('Please deleted respective data...');window.open('AddBankAccounts.aspx','_self')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
            }
            else
            {
                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from bankaccounts where id=@id";
                SqlParameter[] sp5 =
                        {
                            new SqlParameter("@id", SqlDbType.BigInt) { Value = grdrow.Cells[0].Text }
                        };
                if (dbConnection.ExecuteQuery(strnewrecord, sp5))
                {
                    var alertScript = "alert('Delete Successfully...');window.open('AddBankAccounts.aspx','_self')";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                }
                else
                {
                    var alertScript = "alert('Error...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                }
            }
        }
        //Delete
        protected void Button4_Click(object sender, EventArgs e)
        {
            SqlParameter[] sp6 =
                       {
                            new SqlParameter("@bankaccount_id", SqlDbType.BigInt) { Value = txtHiddenId.Text }
                        };
            SqlParameter[] sp666 =
                        {
                            new SqlParameter("@bankaccount_id", SqlDbType.BigInt) { Value = txtHiddenId.Text }
                        };
            if (dbConnection.IsExistWithParameter("select * from vendorpayments where bankaccount_id = @bankaccount_id", sp6) || dbConnection.IsExistWithParameter("select * from customerpayments where bankaccount_id = @bankaccount_id", sp666))
            {
                var alertScript = "alert('Please deleted respective data...');window.open('AddBankAccounts.aspx','_self')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
            }
            else
            {
                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from bankaccounts where id=@id";
                SqlParameter[] sp7 =
                        {
                            new SqlParameter("@id", SqlDbType.BigInt) { Value = txtHiddenId.Text }
                        };
                if (dbConnection.ExecuteQuery(strnewrecord, sp7))
                {
                    var alertScript = "alert('Delete Successfully...');window.open('AddBankAccounts.aspx','_self')";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                }
                else
                {
                    var alertScript = "alert('Error...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                }
            }
        }
        //Refresh
        protected void Button5_Click(object sender, EventArgs e)
        {
            GetData();
            txtHiddenId.Text = "";
            DropDownList1.SelectedValue = "";
            DropDownList2.SelectedValue = "";
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";
            routing_no = "";
            account_no = "";
            GridView1.SelectedIndex = -1;
        }
    }
}