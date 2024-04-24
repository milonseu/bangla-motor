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
    public partial class AddUser : System.Web.UI.Page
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
                        if (dbConnection.IsExistWithParameter("select * from userpermissions where user_id=@user_id and nurl=@nurl", sp))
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
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from branches where status=1"), DropDownList1, "name", "id");
            DropDownList2.Items.Clear();
            DropDownList2.Items.Insert(0, new ListItem("--Select--", ""));
            DropDownList2.Items.Insert(1, new ListItem("Admin", "1"));
            DropDownList2.Items.Insert(2, new ListItem("Operator", "2"));
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter("select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,t2.name as branch,t1.user_name,t1.password,t1.name,t1.address,t1.contact_no,t1.email,t1.user_type,(case when t1.status=1 then 'Active' else 'Inactive' end) as status,t1.status as status1 from users t1 join branches t2 on t1.branch_id=t2.id where user_type<>'Super Admin'"), GridView1);
        }
        //Submit
        protected void Button2_Click(object sender, EventArgs e)
        {
            int check = 0;
            SqlParameter[] sp1 =
                        {
                            new SqlParameter("@user_name", SqlDbType.NVarChar, 64) { Value = TextBox1.Text }
                        };
            if (dbConnection.IsExistWithParameter("select * from users where user_name=@user_name", sp1))
            {
                var alertScript = "alert('User name is already exist...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }
            if (check == 0)
            {
                strnewrecord = "";
                strnewrecord = "insert into users (branch_id,user_name,password,name,address,contact_no,email,user_type,user_id) values(@branch_id,@user_name,@password,@name,@address,@contact_no,@email,@user_type,@user_id)";
                SqlParameter[] sp2 =
                        {
                            new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                            new SqlParameter("@user_name", SqlDbType.NVarChar, 64) { Value = TextBox1.Text },
                            new SqlParameter("@password", SqlDbType.NVarChar, 64) { Value = TextBox1.Text + "@123" },
                            new SqlParameter("@name", SqlDbType.NVarChar, 128) { Value = TextBox2.Text },
                            new SqlParameter("@address", SqlDbType.NVarChar, 255) { Value = TextBox3.Text },
                            new SqlParameter("@contact_no", SqlDbType.NVarChar, 16) { Value = TextBox4.Text },
                            new SqlParameter("@email", SqlDbType.NVarChar, 32) { Value = TextBox5.Text },
                            new SqlParameter("@user_type", SqlDbType.NVarChar, 16) { Value = DropDownList2.SelectedItem.Text },
                            new SqlParameter("@user_id", SqlDbType.BigInt) { Value = Request.Cookies["uid"].Value }
                        };
                dbConnection.ExecuteQuery(strnewrecord, sp2);
                check = 1;
            }
            if (check > 0)
            {
                string alertScript = "alert('User Submitted Successfully...');";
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
            for (int i = 0; i < DropDownList1.Items.Count; i++)
            {
                if (DropDownList1.Items[i].Text == GridView1.SelectedRow.Cells[3].Text)
                {
                    DropDownList1.SelectedIndex = i;
                }
            }
            TextBox1.Text = GridView1.SelectedRow.Cells[4].Text;
            TextBox2.Text = GridView1.SelectedRow.Cells[6].Text;
            TextBox3.Text = GridView1.SelectedRow.Cells[7].Text;
            TextBox4.Text = GridView1.SelectedRow.Cells[8].Text;
            TextBox5.Text = GridView1.SelectedRow.Cells[9].Text;

            for (int i = 0; i < DropDownList2.Items.Count; i++)
            {
                if (DropDownList2.Items[i].Text == GridView1.SelectedRow.Cells[10].Text)
                {
                    DropDownList2.SelectedIndex = i;
                }
            }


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
                strnewrecord = "update users set status=0,updated_at=getdate() where id=@id";
            }
            if (lblStatus.Text == "Inactive")
            {
                strnewrecord = "update users set status=1,updated_at=getdate() where id=@id";
            }
            SqlParameter[] sp3 =
                        {
                            new SqlParameter("@id", SqlDbType.BigInt) { Value = txtStatusId.Text }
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
            strnewrecord = "";
            strnewrecord = "select user_name from users where id=@id";
            SqlParameter[] sp4 =
                        {
                            new SqlParameter("@id", SqlDbType.BigInt) { Value = txtHiddenId.Text }
                        };
            if (dbConnection.GetColumnVal(strnewrecord, "user_name", sp4) == TextBox1.Text)
            {

            }
            else
            {
                strnewrecord = "";
                strnewrecord = "select * from users where user_name=@user_name";
                SqlParameter[] sp5 =
                        {
                            new SqlParameter("@user_name", SqlDbType.BigInt) { Value = TextBox1.Text }
                        };
                if (dbConnection.IsExistWithParameter(strnewrecord, sp5))
                {
                    string alertScript = "alert('User name is already exist...');";
                    ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                    return;
                }
            }

            if (check == 0)
            {
                strnewrecord = "update users set branch_id=@branch_id,user_name=@user_name,name=@name,address=@address,contact_no=@contact_no,email=@email,user_type=@user_type,user_id=@user_id,updated_at=getdate() where id=@id";
                SqlParameter[] sp6 =
                        {
                            new SqlParameter("@branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                            new SqlParameter("@user_name", SqlDbType.NVarChar, 64) { Value = TextBox1.Text },
                            new SqlParameter("@password", SqlDbType.NVarChar, 64) { Value = TextBox1.Text + "@123" },
                            new SqlParameter("@name", SqlDbType.NVarChar, 128) { Value = TextBox2.Text },
                            new SqlParameter("@address", SqlDbType.NVarChar, 255) { Value = TextBox3.Text },
                            new SqlParameter("@contact_no", SqlDbType.NVarChar, 16) { Value = TextBox4.Text },
                            new SqlParameter("@email", SqlDbType.NVarChar, 32) { Value = TextBox5.Text },
                            new SqlParameter("@user_type", SqlDbType.NVarChar, 16) { Value = DropDownList2.SelectedItem.Text },
                            new SqlParameter("@user_id", SqlDbType.BigInt) { Value = Request.Cookies["uid"].Value },
                            new SqlParameter("@id", SqlDbType.BigInt) { Value = txtHiddenId.Text }
                        };
                dbConnection.ExecuteQuery(strnewrecord, sp6);
                check = 1;
            }
            if (check > 0)
            {
                string alertScript = "alert('User Updated Successfully...');";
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
                            new SqlParameter("@user_id", SqlDbType.BigInt) { Value = grdrow.Cells[0].Text }
                        };
            if (dbConnection.IsExistWithParameter("select * from categories where user_id = @user_id", sp7))
            {
                var alertScript = "alert('Please deleted respective data...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                Response.Redirect("AddUser.aspx");
            }
            else
            {
                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from users where id=@id";
                SqlParameter[] sp8 =
                        {
                            new SqlParameter("@id", SqlDbType.BigInt) { Value = grdrow.Cells[0].Text }
                        };
                if (dbConnection.ExecuteQuery(strnewrecord, sp8))
                {
                    var alertScript = "alert('Delete Successfully...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    Response.Redirect("AddUser.aspx");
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
            SqlParameter[] sp8 =
                        {
                            new SqlParameter("@user_id", SqlDbType.BigInt) { Value = txtHiddenId.Text }
                        };
            if (dbConnection.IsExistWithParameter("select * from categories where user_id = @user_id", sp8))
            {
                var alertScript = "alert('Please deleted respective data...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                Response.Redirect("AddUser.aspx");
            }
            else
            {
                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from users where id=@id";
                SqlParameter[] sp9 =
                        {
                            new SqlParameter("@id", SqlDbType.BigInt) { Value = txtHiddenId.Text }
                        };
                if (dbConnection.ExecuteQuery(strnewrecord, sp9))
                {
                    var alertScript = "alert('Delete Successfully...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    Response.Redirect("AddUser.aspx");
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
        }
    }
}