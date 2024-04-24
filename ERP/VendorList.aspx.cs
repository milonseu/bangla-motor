using DAL;
using ERP.App_Code;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class VendorList : System.Web.UI.Page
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
            strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,t1.code,t1.name,t1.address,t1.cont_no,t1.cont_person,t1.email,(case when t1.status=1 then 'Active' else 'Inactive' end) as status,t1.status as status1 from vendors t1";
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter(strnewrecord), GridView1);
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
            //Session["vendor_id"] = GridView1.SelectedRow.Cells[0].Text;
            //var alertScript = "window.open('EditVendor.aspx');";
            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
            strnewrecord = "";
            strnewrecord = "select * from vendors where id='" + GridView1.SelectedRow.Cells[0].Text + "'";
            DataTable vendordt = dbConnection.GetDataTableWithoutParameter(strnewrecord);
            if (vendordt.Rows.Count > 0)
            {
                HiddenField6.Value = vendordt.Rows[0]["id"].ToString();
                TextBox4.Text = vendordt.Rows[0]["name"].ToString();
                TextBox5.Text = vendordt.Rows[0]["address"].ToString();
                TextBox6.Text = vendordt.Rows[0]["cont_no"].ToString();
                TextBox7.Text = vendordt.Rows[0]["cont_person"].ToString();
                TextBox8.Text = vendordt.Rows[0]["email"].ToString();
            }
            StringBuilder sb = new StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#vendorModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "VendorModalScript", sb.ToString(), false);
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

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            SqlParameter[] sp2 =
            {
                new SqlParameter("@vendor_id", SqlDbType.BigInt) {Value = grdrow.Cells[0].Text}
            };
            if (dbConnection.IsExistWithParameter("select * from purchasedetails where vendor_id = @vendor_id", sp2))
            {
                var alertScript = "alert('Please deleted respective data...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                Response.Redirect("VendorList.aspx");
            }
            else
            {
                strnewrecord = "";
                strnewrecord = strnewrecord + "delete from vendors where id=@id";
                SqlParameter[] sp3 =
                {
                    new SqlParameter("@id", SqlDbType.BigInt) {Value = grdrow.Cells[0].Text}
                };
                if (dbConnection.ExecuteQuery(strnewrecord, sp3))
                {
                    var alertScript = "alert('Delete Successfully...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                    Response.Redirect("VendorList.aspx");
                }
                else
                {
                    var alertScript = "alert('Error...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                }
            }
        }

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

        protected void btnChangeStatus_Click(object sender, EventArgs e)
        {
            strnewrecord = "";
            if (lblStatus.Text == "Active")
            {
                strnewrecord = "update vendors set status=0,updated_at=getdate() where id=@id";
            }
            else
            {
                strnewrecord = "update vendors set status=1,updated_at=getdate() where id=@id";
            }
            SqlParameter[] sp1 =
            {
                new SqlParameter("@id", SqlDbType.BigInt) {Value = txtStatusId.Text}
            };
            dbConnection.ExecuteQuery(strnewrecord, sp1);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#statusModal').modal('hide');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
            Response.Redirect("VendorList.aspx");
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            int check = 0;
            if (check == 0)
            {
                strnewrecord = "";
                strnewrecord = "update vendors set name=@name,cont_no=@cont_no,cont_person=@cont_person,email=@email,address=@address,user_id=@user_id where id=@id";

                SqlParameter[] sq1 =
                {
                    new SqlParameter("name", SqlDbType.NVarChar, 128) {Value = HiddenField1.Value},
                    new SqlParameter("cont_no", SqlDbType.NVarChar, 16) {Value = HiddenField2.Value},
                    new SqlParameter("cont_person", SqlDbType.NVarChar, 128) {Value = HiddenField3.Value},
                    new SqlParameter("email", SqlDbType.NVarChar, 128) {Value = HiddenField4.Value},
                    new SqlParameter("address", SqlDbType.NVarChar, 255) {Value = HiddenField5.Value},
                    new SqlParameter("user_id", SqlDbType.BigInt) {Value = Request.Cookies["uid"].Value},
                    new SqlParameter("id", SqlDbType.BigInt) {Value = HiddenField6.Value},
                };
                dbConnection.ExecuteQuery(strnewrecord, sq1);
                check = 1;
            }
            if (check > 0)
            {
                string alertScript = "alert('Vendor Updated Successfully...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                GetData();
                StringBuilder sb = new StringBuilder();
                sb.Append(@"<script type='text/javascript'>");
                sb.Append("$('#vendorModal').modal('hide');");
                sb.Append(@"</script>");
                ScriptManager.RegisterStartupScript(Page, GetType(), "VendorModalScript", sb.ToString(), false);
            }
            else
            {
                string alertScript = "alert('Error...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }
        }
    }
}