using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.IO;
using System.Web;
using System.Linq;
using DAL;

namespace ERP
{
    public partial class CompanySetup : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Button1.Visible)
            {
                FileUpload1.Attributes["Single"] = "Single";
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
            DataSet ds = new DataSet();
            ds = dbConnection.GetDataSetWithoutParameter("select id,name,tag_line,address,contact_no,email,vat_reg_no,license_no,website,logo,note1,note2,note3,note4 from companysetup");
            TextBox9.Text = ds.Tables[0].Rows[0][0].ToString();
            TextBox1.Text = ds.Tables[0].Rows[0][1].ToString();
            TextBox2.Text = ds.Tables[0].Rows[0][2].ToString();
            TextBox3.Text = ds.Tables[0].Rows[0][3].ToString();
            TextBox4.Text = ds.Tables[0].Rows[0][4].ToString();
            TextBox5.Text = ds.Tables[0].Rows[0][5].ToString();
            TextBox6.Text = ds.Tables[0].Rows[0][6].ToString();
            TextBox7.Text = ds.Tables[0].Rows[0][7].ToString();
            TextBox8.Text = ds.Tables[0].Rows[0][8].ToString();
            impPrev.ImageUrl = "Logo/" + ds.Tables[0].Rows[0][9].ToString() + "";
            TextBox10.Text = ds.Tables[0].Rows[0][10].ToString();
            TextBox11.Text = ds.Tables[0].Rows[0][11].ToString();
            TextBox12.Text = ds.Tables[0].Rows[0][12].ToString();
            TextBox13.Text = ds.Tables[0].Rows[0][13].ToString();
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            bool check = false;
            if (TextBox1.Text != "")
            {
                strnewrecord = "";
                strnewrecord = "update companysetup set name=@companyName,tag_line=@tagLine,address=@address,contact_no=@contact_no,email=@email,vat_reg_no=@vat,license_no=@lsc,website=@website,note1=@note1,note2=@note2,note3=@note3,user_id=@user_id,updated_at=getdate() where id=@id";
                SqlParameter[] sp1 =
                        {
                            new SqlParameter("@companyName", SqlDbType.NVarChar, 128) { Value = TextBox1.Text },
                            new SqlParameter("@tagLine", SqlDbType.NVarChar, 128) { Value = TextBox2.Text },
                            new SqlParameter("@address", SqlDbType.NVarChar, 255) { Value = TextBox3.Text },
                            new SqlParameter("@contact_no", SqlDbType.NVarChar, 16) { Value = TextBox4.Text },
                            new SqlParameter("@email", SqlDbType.NVarChar, 32) { Value = TextBox5.Text },
                            new SqlParameter("@vat", SqlDbType.NVarChar, 32) { Value = TextBox6.Text },
                            new SqlParameter("@lsc", SqlDbType.NVarChar, 32) { Value = TextBox7.Text },
                            new SqlParameter("@website", SqlDbType.NVarChar, 32) { Value = TextBox8.Text },
                            new SqlParameter("@note1", SqlDbType.NVarChar, 255) { Value = TextBox10.Text },
                            new SqlParameter("@note2", SqlDbType.NVarChar, 255) { Value = TextBox11.Text },
                            new SqlParameter("@note3", SqlDbType.NVarChar, 255) { Value = TextBox12.Text },
                            new SqlParameter("@note4", SqlDbType.NVarChar, 255) { Value = TextBox13.Text },
                            new SqlParameter("@user_id", SqlDbType.BigInt) { Value = Request.Cookies["uid"].Value },
                            new SqlParameter("@id", SqlDbType.BigInt) { Value = TextBox9.Text }
                        };
                check = dbConnection.ExecuteQuery(strnewrecord, sp1);
                HttpPostedFile postedFile;
                postedFile = Request.Files[0];
                if (postedFile.ContentLength > 0)
                {
                    string rootFolder = HttpContext.Current.Request.Url.Authority + "/Logo/";
                    SqlParameter[] sp2 =
                    {
                        new SqlParameter("@id", SqlDbType.BigInt) { Value = TextBox9.Text },
                    };
                    string authorsFile = dbConnection.GetColumnVal("select logo from companysetup where id=@id", "logo", sp2).ToString();
                    try
                    {
                        if (File.Exists(Path.Combine(rootFolder, authorsFile)))
                        {
                            File.Delete(Path.Combine(rootFolder, authorsFile));
                        }
                    }
                    catch (IOException ioExp)
                    {
                        Response.Write(ioExp.Message);
                    }
                    string[] flarr = postedFile.FileName.Split('.');
                    string fileName = "companylogo" + "." + flarr[flarr.Length - 1].ToString();
                    postedFile.SaveAs(Server.MapPath("~/Logo/") + fileName);
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "update companysetup set logo=@logo where id=@id";
                    SqlParameter[] sp3 =
                    {
                        new SqlParameter("@logo", SqlDbType.NVarChar, 50) { Value = fileName },
                        new SqlParameter("@id", SqlDbType.BigInt) { Value = TextBox9.Text },
                    };
                    dbConnection.ExecuteQuery(strnewrecord, sp3);
                }
            }


            if (check)
            {
                var alertScript = "alert('Company Setup Eddited Successfully...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
            }
            else
            {
                var alertScript = "alert('Error...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            GetData();
        }
    }
}