using DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;

namespace ERP
{
    public partial class Login : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Button2.Visible == true)
            {
                Button2.Visible = false;
                Session["uid"] = null;
                Session["uname"] = null;
                Session["uusername"] = null;
                Session["utype"] = null;
                Session["ubranchid"] = null;

                Session.Abandon();

                Response.Cookies["uid"].Expires = DateTime.Now.AddDays(-1);
                Response.Cookies["uname"].Expires = DateTime.Now.AddDays(-1);
                Response.Cookies["uusername"].Expires = DateTime.Now.AddDays(-1);
                Response.Cookies["utype"].Expires = DateTime.Now.AddDays(-1);
                Response.Cookies["ubranchid"].Expires = DateTime.Now.AddDays(-1);

                TextBox1.Text = "";
                TextBox2.Text = "";
                TextBox1.Focus();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            TextBox1.Text = TextBox1.Text.Replace("=", "").ToString().Replace("-", "").ToString().Replace("'", "").ToString().Replace("\"", "").ToString().Replace("like", "").ToString().Replace("%", "").ToString().Replace("_", "");

            TextBox2.Text = TextBox2.Text.Replace("=", "").ToString().Replace("-", "").ToString().Replace("'", "").ToString().Replace("\"", "").ToString().Replace("like", "").ToString().Replace("%", "").ToString().Replace("_", "");

            strnewrecord = "";
            strnewrecord = "select id,name,user_type,user_name,password,branch_id from users where user_name=@user_name and password=@password and status='1'";
            SqlParameter[] sp =
            {
                new SqlParameter("@user_name", SqlDbType.NVarChar, 64) { Value = TextBox1.Text.Trim() },
                new SqlParameter("@password", SqlDbType.NVarChar, 64) { Value = TextBox2.Text.Trim() }
            };
            SqlParameter[] sp1 =
            {
                new SqlParameter("@user_name", SqlDbType.NVarChar, 64) { Value = TextBox1.Text.Trim() },
                new SqlParameter("@password", SqlDbType.NVarChar, 64) { Value = TextBox2.Text.Trim() }
            };
            if (dbConnection.IsExistWithParameter(strnewrecord, sp))
            {
                DataSet ds = dbConnection.GetDataSetWithParameter(strnewrecord, sp1);
                if (ds.Tables[0].Rows.Count == 1)
                {
                    if (TextBox1.Text.Trim() == ds.Tables[0].Rows[0]["user_name"].ToString() && TextBox2.Text.Trim() == ds.Tables[0].Rows[0]["password"].ToString())
                    {
                        Session["uid"] = ds.Tables[0].Rows[0]["id"].ToString();
                        Response.Cookies["uid"].Value = ds.Tables[0].Rows[0]["id"].ToString();
                        Response.Cookies["uid"].Expires = DateTime.Now.AddDays(1);

                        Session["uname"] = ds.Tables[0].Rows[0]["name"].ToString();
                        Response.Cookies["uname"].Value = ds.Tables[0].Rows[0]["name"].ToString();
                        Response.Cookies["uname"].Expires = DateTime.Now.AddDays(1);

                        Session["uusername"] = ds.Tables[0].Rows[0]["user_name"].ToString();
                        Response.Cookies["uusername"].Value = ds.Tables[0].Rows[0]["user_name"].ToString();
                        Response.Cookies["uusername"].Expires = DateTime.Now.AddDays(1);

                        Session["utype"] = ds.Tables[0].Rows[0]["user_type"].ToString();
                        Response.Cookies["utype"].Value = ds.Tables[0].Rows[0]["user_type"].ToString();
                        Response.Cookies["utype"].Expires = DateTime.Now.AddDays(1);

                        Session["ubranchid"] = ds.Tables[0].Rows[0]["branch_id"].ToString();
                        Response.Cookies["ubranchid"].Value = ds.Tables[0].Rows[0]["branch_id"].ToString();
                        Response.Cookies["ubranchid"].Expires = DateTime.Now.AddDays(1);

                        //Response.Redirect("DashBoard.aspx");
                        Response.Redirect("DashBoardInv.aspx");
                    }
                    else
                    {
                        var alertScript = "alert('Login Failed1...');";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                        TextBox1.Text = "";
                        TextBox2.Text = "";
                        TextBox1.Focus();
                    }
                }
                else
                {
                    var alertScript = "alert('Login Failed2...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    TextBox1.Text = "";
                    TextBox2.Text = "";
                    TextBox1.Focus();
                }
                ds.Tables.Clear();
            }
            else
            {
                var alertScript = "alert('Login Failed3...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                TextBox1.Text = "";
                TextBox2.Text = "";
                TextBox1.Focus();
            }
        }
    }
}