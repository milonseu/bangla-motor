using DAL;
using ERP.App_Code;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class AddPhoto : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        private static string id = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            FileUpload1.Attributes["Single"] = "Single";
            if (Button1.Visible)
            {
                Button1.Visible = false;
                if (Request.Cookies["uid"] == null && Session["photo_product_id"] == null)
                {
                    Response.Redirect("login.aspx");
                }
                id = Session["photo_product_id"].ToString();
                getData();
            }
        }
        public void getData()
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@id", SqlDbType.BigInt) {Value = id}
            };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,t1.name,(case when t1.featured=1 then 'Show' else 'Hide' end) as featured,t1.featured as featured1,(case when t1.status=1 then 'Active' else 'Inactive' end) as status,t1.status as status1 from productphotos t1 where product_id=@id", sp), GridView1);
        }
        //Submit
        protected void Button2_Click(object sender, EventArgs e)
        {
            int check = 0;
            HttpPostedFile postedFile;
            postedFile = Request.Files[0];
            if (postedFile.ContentLength > 0)
            {
                SqlParameter[] sp1 =
                {
                    new SqlParameter("@product_id", SqlDbType.BigInt) {Value = id}
                };
                string authorsFile = dbConnection.GetColumnVal("select name from productphotos where product_id=@product_id", "name", sp1);
                try
                {
                    string filePath = Server.MapPath("~/Products/") + authorsFile;
                    FileInfo imageFile = new FileInfo(filePath);
                    bool fileExists = imageFile.Exists;
                    if (fileExists)
                    {
                        File.Delete(filePath);
                    }
                }
                catch (IOException ioExp)
                {
                    Response.Write(ioExp.Message);
                }
                string[] flarr = postedFile.FileName.Split('.');
                string fileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + "." + flarr[flarr.Length - 1].ToString();
                postedFile.SaveAs(Server.MapPath("~/Products/") + fileName);

                strnewrecord = "";
                strnewrecord = "update productphotos set featured='0' where product_id=@product_id";
                SqlParameter[] sp2 =
                {
                    new SqlParameter("@product_id", SqlDbType.BigInt) {Value = id}
                };
                dbConnection.ExecuteQuery(strnewrecord, sp2);
                strnewrecord = "";
                strnewrecord = "insert into productphotos (product_id,name,featured) values(@product_id,@name,'1')";
                SqlParameter[] sp3 =
                {
                    new SqlParameter("@product_id", SqlDbType.BigInt) {Value = id},
                    new SqlParameter("@name", SqlDbType.NVarChar, 128) {Value = fileName}
                };
                dbConnection.ExecuteQuery(strnewrecord, sp3);

                check = 1;
            }
            if (check > 0)
            {
                string alertScript = "alert('Photo Submitted Successfully...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                getData();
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

                e.Row.Cells[3].Text = "<img src='Products/" + e.Row.Cells[3].Text + "' width='60px' height='100px'/>";

                if (e.Row.Cells[e.Row.Cells.Count - 3].Text == "True")
                {
                    e.Row.Cells[e.Row.Cells.Count - 4].CssClass = "joniStatus text-center";

                }
                if (e.Row.Cells[e.Row.Cells.Count - 3].Text == "False")
                {
                    e.Row.Cells[e.Row.Cells.Count - 4].CssClass = "joniStatus1 text-center";
                }

                if (e.Row.Cells[e.Row.Cells.Count - 1].Text == "True")
                {
                    e.Row.Cells[e.Row.Cells.Count - 2].CssClass = "joniStatus text-center";

                }
                if (e.Row.Cells[e.Row.Cells.Count - 1].Text == "False")
                {
                    e.Row.Cells[e.Row.Cells.Count - 2].CssClass = "joniStatus1 text-center";
                }

            }
        }
        //Status Modal
        protected void btnStatus_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            txtStatusId.Text = grdrow.Cells[0].Text;
            if (grdrow.Cells[grdrow.Cells.Count - 1].Text == "True")
            {
                lblStatus.Text = "Active";
            }
            if (grdrow.Cells[grdrow.Cells.Count - 1].Text == "False")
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
                strnewrecord = "update productphotos set status=0 where id=@id";
            }
            if (lblStatus.Text == "Inactive")
            {
                strnewrecord = "update productphotos set status=1 where id=@id";
            }
            SqlParameter[] sp4 =
                {
                    new SqlParameter("@id", SqlDbType.BigInt) {Value = txtStatusId.Text}
                };
            dbConnection.ExecuteQuery(strnewrecord, sp4);
            getData();
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#statusModal').modal('hide');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }
        //Featured Modal
        protected void btnFeatured_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            txtFeaturedId.Text = grdrow.Cells[0].Text;
            if (grdrow.Cells[grdrow.Cells.Count - 3].Text == "True")
            {
                lblFeatured.Text = "Show";
            }
            if (grdrow.Cells[grdrow.Cells.Count - 3].Text == "False")
            {
                lblFeatured.Text = "Hide";
            }
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#featuredModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }
        //Change Featured
        protected void btnChangeFeatured_Click(object sender, EventArgs e)
        {
            strnewrecord = "";
            strnewrecord = "update productphotos set featured=0 where product_id='" + txtFeaturedId.Text + "'";
            SqlParameter[] sp5 =
                {
                    new SqlParameter("@id", SqlDbType.BigInt) {Value = txtFeaturedId.Text}
                };
            dbConnection.ExecuteQuery(strnewrecord, sp5);

            strnewrecord = "";
            if (lblFeatured.Text == "Show")
            {
                strnewrecord = "update productphotos set featured=0 where id=@id";
            }
            if (lblFeatured.Text == "Hide")
            {
                strnewrecord = "update productphotos set featured=1 where id=@id";
            }
            SqlParameter[] sp6 =
                 {
                    new SqlParameter("@id", SqlDbType.BigInt) {Value = txtFeaturedId.Text}
                };
            dbConnection.ExecuteQuery(strnewrecord, sp6);
            getData();
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#featuredModal').modal('hide');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }
        //Gridview Delete Link
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            //string rootFolder = HttpContext.Current.Request.Url.Authority + "/Products/";
            SqlParameter[] sp1 =
            {
                new SqlParameter("@id", SqlDbType.BigInt) {Value = grdrow.Cells[0].Text}
            };
            string authorsFile = dbConnection.GetColumnVal("select name from productphotos where id=@id", "name", sp1);
            try
            {
                string filePath = Server.MapPath("~/Products/") + authorsFile;
                FileInfo imageFile = new FileInfo(filePath);
                bool fileExists = imageFile.Exists;
                if (fileExists)
                {
                    File.Delete(filePath);
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "delete from productphotos where id=@id";
                    SqlParameter[] sp7 =
                        {
                            new SqlParameter("@id", SqlDbType.BigInt) {Value = grdrow.Cells[0].Text}
                        };
                    if (dbConnection.ExecuteQuery(strnewrecord, sp7))
                    {
                        var alertScript = "alert('Delete Successfully...');";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                        getData();
                    }
                    else
                    {
                        var alertScript = "alert('Error...');";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    }
                }
            }
            catch (IOException ioExp)
            {
                Response.Write(ioExp.Message);
            }
        }
    }
}