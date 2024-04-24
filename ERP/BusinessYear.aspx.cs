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
    public partial class BusinessYear : System.Web.UI.Page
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

            TextBox2.Text = "01/01/" + DateTime.Now.Year;
            TextBox3.Text = "31/12/" + DateTime.Now.Year;

            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter("select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,t1.name,convert(varchar,t1.from_date,103) as from_date,convert(varchar,t1.to_date,103) as to_date,(case when t1.status=1 then 'Active' else 'Inactive' end) as status,t1.status as status1,t1.closing_status from businessyear t1"), GridView1);
        }
        //Submit
        protected void Button2_Click(object sender, EventArgs e)
        {
            int check = 0;
            SqlParameter[] sp1 =
                        {
                            new SqlParameter("@name", SqlDbType.NVarChar, 128) { Value = TextBox1.Text.ToUpper() }
                        };
            if (dbConnection.IsExistWithParameter("select * from businessyear where upper(name)=@name", sp1))
            {
                var alertScript = "alert('Business name is already exist...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }
            if (check == 0)
            {
                strnewrecord = "";
                strnewrecord = "insert into businessyear (name,from_date,to_date,user_id) values(@name,@from_date,@to_date,@user_id)";
                SqlParameter[] sp2 =
                        {
                            new SqlParameter("@name", SqlDbType.NVarChar, 128) { Value = TextBox1.Text },
                            new SqlParameter("@from_date", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                            new SqlParameter("@to_date", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox3.Text) },
                            new SqlParameter("@user_id", SqlDbType.BigInt) { Value = Request.Cookies["uid"].Value }
                        };
                dbConnection.ExecuteQuery(strnewrecord, sp2);
                check = 1;
            }
            if (check > 0)
            {
                string alertScript = "alert('Business Year Submitted Successfully...');";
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
                e.Row.Cells[e.Row.Cells.Count - 2].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 2].Visible = false;
                e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Center;

                if (e.Row.Cells[e.Row.Cells.Count - 2].Text == "1")
                {
                    e.Row.Cells[e.Row.Cells.Count - 3].CssClass = "joniStatus text-center";

                }
                if (e.Row.Cells[e.Row.Cells.Count - 2].Text == "0")
                {
                    e.Row.Cells[e.Row.Cells.Count - 3].CssClass = "joniStatus1 text-center";
                }
                //Response.Write(e.Row.Cells[e.Row.Cells.Count - 1].Text);
                if (e.Row.Cells[e.Row.Cells.Count - 1].Text == "True")
                {
                    e.Row.Cells[1].Text = "";
                }
            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtHiddenId.Text = GridView1.SelectedRow.Cells[0].Text;
            TextBox1.Text = GridView1.SelectedRow.Cells[3].Text;
            TextBox2.Text = GridView1.SelectedRow.Cells[4].Text;
            TextBox3.Text = GridView1.SelectedRow.Cells[5].Text;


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
            if (grdrow.Cells[grdrow.Cells.Count - 2].Text == "1")
            {
                lblStatus.Text = "Active";
            }
            if (grdrow.Cells[grdrow.Cells.Count - 2].Text == "0")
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
                strnewrecord = "update businessyear set status=0,updated_at=getdate() where id=@id";
            }
            if (lblStatus.Text == "Inactive")
            {
                strnewrecord = "update businessyear set status=1,updated_at=getdate() where id=@id";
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
            if (dbConnection.GetColumnVal("select upper(name) as name from businessyear where id=@id", "name", sp4) == TextBox1.Text.ToUpper())
            {

            }
            else
            {
                SqlParameter[] sp5 =
                {
                    new SqlParameter("@name", SqlDbType.NVarChar, 128) {Value = TextBox1.Text.ToUpper()}
                };
                if (dbConnection.IsExistWithParameter("select * from businessyear where upper(name)=@name", sp5))
                {
                    string alertScript = "alert('Business year name is already exist...');";
                    ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                    return;
                }
            }

            if (check == 0)
            {
                strnewrecord = "update brands set name=@name,from_date=@from_date,to_date=@to_date,user_id=@user_id,updated_at=getdate() where id=@id";
                SqlParameter[] sp6 =
                        {
                            new SqlParameter("@name", SqlDbType.NVarChar, 128) { Value = TextBox1.Text },
                            new SqlParameter("@from_date", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                            new SqlParameter("@to_date", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox3.Text) },
                            new SqlParameter("@user_id", SqlDbType.BigInt) { Value = Request.Cookies["uid"].Value },
                            new SqlParameter("@id", SqlDbType.BigInt) { Value = txtHiddenId.Text }
                        };
                dbConnection.ExecuteQuery(strnewrecord, sp6);
                check = 1;
            }
            if (check > 0)
            {
                string alertScript = "alert('Business Year Updated Successfully...');";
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
                new SqlParameter("@fyear_id", SqlDbType.BigInt) {Value = grdrow.Cells[0].Text}
            };
            if (dbConnection.IsExistWithParameter("select * from journalposts where fyear_id = @fyear_id", sp7))
            {
                var alertScript = "alert('Please deleted respective data...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                Response.Redirect("AddBusinessYear.aspx");
            }
            else
            {
                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from businessyear where id=@id";
                SqlParameter[] sp8 =
                {
                    new SqlParameter("@id", SqlDbType.BigInt) {Value = grdrow.Cells[0].Text}
                };
                if (dbConnection.ExecuteQuery(strnewrecord, sp8))
                {
                    var alertScript = "alert('Delete Successfully...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    Response.Redirect("AddBusinessYear.aspx");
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
                new SqlParameter("@fyear_id", SqlDbType.BigInt) {Value = txtHiddenId.Text}
            };
            if (dbConnection.IsExistWithParameter("select * from journalposts where fyear_id = @fyear_id", sp9))
            {
                var alertScript = "alert('Please deleted respective data...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                Response.Redirect("AddBusinessYear.aspx");
            }
            else
            {
                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from businessyear where id=@id";
                SqlParameter[] sp12 =
                {
                    new SqlParameter("@id", SqlDbType.BigInt) {Value = txtHiddenId.Text}
                };
                if (dbConnection.ExecuteQuery(strnewrecord, sp12))
                {
                    var alertScript = "alert('Delete Successfully...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    Response.Redirect("AddBusinessYear.aspx");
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
            TextBox2.Text = "";
            TextBox3.Text = "";
            GridView1.SelectedIndex = -1;
        }
    }
}