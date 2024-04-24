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
    public partial class Level3 : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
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
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id, ('('+accno+') ' + name) as name,accno from chartofaccounts where alevel=2 and status=1 order by accno"), DropDownList1, "name", "id");
            DropDownList2.Items.Clear();
            DropDownList2.Items.Insert(0, new ListItem("--Select--", "0"));
            DropDownList2.Items.Insert(1, new ListItem("Cash", "1"));
            DropDownList2.Items.Insert(2, new ListItem("Bank", "2"));
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter("select t1.id,ROW_NUMBER() over (order by t1.accno) as Sl,t1.accno,t1.name,(case when t1.ditype=1 then 'Direct' when t1.ditype=2 then 'Indirect' else '' end) as ditype,(case when t1.whereto=1 then 'Cash' when t1.whereto=2 then 'Bank' else '' end) as whereto,t1.parent_id,(case when t1.status=1 then 'Active' else 'Inactive' end) as status,t1.status as status1 from chartofaccounts t1 where alevel=3 order by accno"), GridView1);
        }
        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridView1.DataSource = null;
            GridView1.DataBind();

            SqlParameter[] sp1 =
            {
                new SqlParameter("@parent_id", SqlDbType.BigInt) {Value=DropDownList1.SelectedValue}
            };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select t1.id,ROW_NUMBER() over (order by t1.accno) as Sl,t1.accno,t1.name,(case when t1.ditype=1 then 'Direct' when t1.ditype=2 then 'Indirect' else '' end) as ditype,(case when t1.whereto=1 then 'Cash' when t1.whereto=2 then 'Bank' else '' end) as whereto,(case when t1.ditype=1 then 'Direct' when t1.ditype=2 then 'Indirect' else '' end) as ditype,t1.parent_id,(case when t1.status=1 then 'Active' else 'Inactive' end) as status,t1.status as status1 from chartofaccounts t1 where t1.parent_id=@parent_id order by accno", sp1), GridView1);
        }
        //Submit
        protected void Button2_Click(object sender, EventArgs e)
        {
            bool check = false;
            SqlParameter[] sp1 =
                        {
                            new SqlParameter("@name", SqlDbType.NVarChar, 128) { Value = TextBox1.Text.ToUpper() }
                        };
            if (dbConnection.IsExistWithParameter("select * from chartofaccounts where upper(name)=@name", sp1))
            {
                var alertScript = "alert('Chart of accounts name is already exist...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }
            SqlParameter[] sp11 =
                        {
                            new SqlParameter("@parent_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue }
                        };
            string accno = dbConnection.GetColumnVal("select max(accno) as accno from chartofaccounts where parent_id=@parent_id", "accno", sp11);
            SqlParameter[] sp122 =
                        {
                            new SqlParameter("@id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue }
                        };
            string ditype = dbConnection.GetColumnVal("select ditype from chartofaccounts where id =@id", "ditype", sp122);
            SqlParameter[] sp12 =
                        {
                            new SqlParameter("@id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue }
                        };
            string parent_accno = dbConnection.GetColumnVal("select accno from chartofaccounts where id =@id", "accno", sp12);

            if (accno.ToString() == "")
            {
                accno = parent_accno + "-001";
            }
            else
            {
                string acc_no = "";
                acc_no = accno;
                string[] z = acc_no.Split(new[] { "-" }, StringSplitOptions.None);
                if ((int.Parse(z[2]) + 1).ToString().Length < 2)
                {
                    accno = parent_accno + "-00" + (int.Parse(z[2]) + 1).ToString();
                }
                else if ((int.Parse(z[2]) + 1).ToString().Length < 3)
                {
                    accno = parent_accno + "-0" + (int.Parse(z[2]) + 1).ToString();
                }
                else
                {
                    accno = parent_accno + "-" + (int.Parse(z[2]) + 1).ToString();
                }
            }
            strnewrecord = "";
            strnewrecord = "insert into chartofaccounts (user_id,accno,parent_id,name,alevel,whereto,ditype) values(@user_id,@accno,@parent_id,@name,@alevel,@whereto,@ditype)";

            SqlParameter[] sp2 =
                    {
                            new SqlParameter("@user_id", SqlDbType.BigInt) { Value = Request.Cookies["uid"].Value },
                            new SqlParameter("@accno", SqlDbType.NVarChar, 16) { Value = accno },
                            new SqlParameter("@parent_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                            new SqlParameter("@name", SqlDbType.NVarChar, 128) { Value = TextBox1.Text },
                            new SqlParameter("@alevel", SqlDbType.Int) { Value = 3 },
                            new SqlParameter("@whereto", SqlDbType.Int) { Value = DropDownList2.SelectedValue },
                            new SqlParameter("@ditype", SqlDbType.Int) { Value = ditype },
                        };
            check = dbConnection.ExecuteQuery(strnewrecord, sp2);
            if (check)
            {
                SqlParameter[] sp22 =
                {
                    new SqlParameter("@id", SqlDbType.BigInt) {Value = DropDownList1.SelectedValue}
                };
                dbConnection.ExecuteQuery("update chartofaccounts set groupby='1' where id=@id", sp22);

                string alertScript = "alert('Level 3 Submitted Successfully...');";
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
                e.Row.Cells[e.Row.Cells.Count - 3].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 3].Visible = false;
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
            TextBox1.Text = GridView1.SelectedRow.Cells[4].Text;
            for (int i = 0; i < DropDownList1.Items.Count; i++)
            {
                if (DropDownList1.Items[i].Value == GridView1.SelectedRow.Cells[7].Text)
                {
                    DropDownList1.SelectedIndex = i;
                }
            }
            for (int i = 0; i < DropDownList2.Items.Count; i++)
            {
                if (DropDownList2.Items[i].Text == GridView1.SelectedRow.Cells[6].Text)
                {
                    DropDownList2.SelectedIndex = i;
                }
            }
            DropDownList1.Enabled = false;
            DropDownList2.Enabled = false;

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
                strnewrecord = "update chartofaccounts set status=0,updated_at=getdate() where id=@id";
            }
            if (lblStatus.Text == "Inactive")
            {
                strnewrecord = "update chartofaccounts set status=1,updated_at=getdate() where id=@id";
            }
            SqlParameter[] sp3 =
            {
                new SqlParameter("@id", SqlDbType.BigInt) {Value = txtStatusId.Text}
            };
            dbConnection.ExecuteQuery(strnewrecord, sp3);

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
            int check = 0;
            SqlParameter[] sp4 =
            {
                new SqlParameter("@id", SqlDbType.BigInt) {Value = txtHiddenId.Text}
            };
            if (dbConnection.GetColumnVal("select upper(name) as name from chartofaccounts where id=@id", "name", sp4) == TextBox1.Text.ToUpper())
            {

            }
            else
            {
                SqlParameter[] sp5 =
                {
                    new SqlParameter("@name", SqlDbType.NVarChar, 128) {Value = TextBox1.Text.ToUpper()}
                };
                if (dbConnection.IsExistWithParameter("select * from chartofaccounts where upper(name)=@name", sp5))
                {
                    string alertScript = "alert('Chart of accounts name is already exist...');";
                    ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                    return;
                }
            }

            if (check == 0)
            {
                strnewrecord = "update chartofaccounts set name=@name,user_id=@user_id,updated_at=getdate() where id=@id";
                SqlParameter[] sp6 =
                        {
                            new SqlParameter("@name", SqlDbType.NVarChar, 128) { Value = TextBox1.Text },
                            new SqlParameter("@user_id", SqlDbType.BigInt) { Value = Request.Cookies["uid"].Value },
                            new SqlParameter("@id", SqlDbType.BigInt) { Value = txtHiddenId.Text }
                        };
                dbConnection.ExecuteQuery(strnewrecord, sp6);
                check = 1;
            }
            if (check > 0)
            {
                string alertScript = "alert('Level 3 Updated Successfully...');";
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
            SqlParameter[] sp7 =
            {
                new SqlParameter("@parent_id", SqlDbType.BigInt) {Value = grdrow.Cells[0].Text}
            };
            SqlParameter[] sp77 =
            {
                new SqlParameter("@chartofaccount_id", SqlDbType.BigInt) {Value = grdrow.Cells[0].Text}
            };
            if (dbConnection.IsExistWithParameter("select * from chartofaccounts where parent_id = @parent_id", sp7) || dbConnection.IsExistWithParameter("select * from journalpostdetails where chartofaccount_id = @chartofaccount_id", sp77))
            {
                var alertScript = "alert('Please deleted respective data...');window.open('Level3.aspx','_self');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
            }
            else
            {
                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from chartofaccounts where id=@id";
                SqlParameter[] sp8 =
                {
                    new SqlParameter("@id", SqlDbType.BigInt) {Value = grdrow.Cells[0].Text}
                };
                if (dbConnection.ExecuteQuery(strnewrecord, sp8))
                {
                    var alertScript = "alert('Delete Successfully...');window.open('Level3.aspx','_self');";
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
            SqlParameter[] sp9 =
            {
                new SqlParameter("@parent_id", SqlDbType.BigInt) {Value = txtHiddenId.Text}
            };
            SqlParameter[] sp99 =
            {
                new SqlParameter("@chartofaccount_id", SqlDbType.BigInt) {Value = txtHiddenId.Text}
            };
            if (dbConnection.IsExistWithParameter("select * from chartofaccounts where parent_id = @parent_id", sp9) || dbConnection.IsExistWithParameter("select * from journalpostdetails where chartofaccount_id = @chartofaccount_id", sp99))
            {
                var alertScript = "alert('Please deleted respective data...');window.open('Level3.aspx','_self');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
            }
            else
            {
                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from chartofaccounts where id=@id";
                SqlParameter[] sp12 =
                {
                    new SqlParameter("@id", SqlDbType.BigInt) {Value = txtHiddenId.Text}
                };
                if (dbConnection.ExecuteQuery(strnewrecord, sp12))
                {
                    var alertScript = "alert('Delete Successfully...');window.open('Level3.aspx','_self');";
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
            TextBox1.Text = "";
            DropDownList2.SelectedIndex = 0;
            GridView1.SelectedIndex = -1;
            DropDownList1.Enabled = true;
            DropDownList2.Enabled = true;
        }
    }
}