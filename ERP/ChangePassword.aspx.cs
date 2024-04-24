using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class ChangePassword : System.Web.UI.Page
    {
        DbConnection dbConnection = new DbConnection();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Button1.Visible)
            {
                Button1.Visible = false;
                if (Request.Cookies["uid"] == null)
                {
                    Response.Redirect("login.aspx");
                }
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@id", SqlDbType.BigInt) {Value = Request.Cookies["uid"].Value},
                new SqlParameter("@password", SqlDbType.NVarChar, 64) {Value = TextBox1.Text}
            };
            if (dbConnection.IsExistWithParameter("select * from users where status=1 and id=@id and password=@password", sp))
            {
                if (TextBox2.Text != TextBox3.Text)
                {
                    string alertScript = "alert('Password not match...');";
                    ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                }
                else
                {
                    SqlParameter[] sp1 =
                    {
                        new SqlParameter("@id", SqlDbType.BigInt) {Value = Request.Cookies["uid"].Value.ToString()},
                        new SqlParameter("@password", SqlDbType.NVarChar, 64) {Value = TextBox2.Text}
                    };
                    dbConnection.ExecuteQuery("update users set password=@password where id=@id", sp1);
                }
            }
            else
            {
                string alertScript = "alert('Old password not correct...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }
            Button3_Click(sender, e);
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
        }
    }
}