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
    public partial class SparePartsList : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        public static int statusbutton = 0;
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
            DropDownList1.Items.Clear();
            DropDownList1.Items.Insert(0, new ListItem("--Select--", ""));
            DropDownList1.Items.Insert(1, new ListItem("New Arrival", "1"));
            DropDownList1.Items.Insert(2, new ListItem("Featured", "2"));
            DropDownList1.Items.Insert(3, new ListItem("Best Selling", "3"));
            DropDownList1.Items.Insert(4, new ListItem("All", "4"));
        }
        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridView1.DataSource = null;
            GridView1.DataBind();

            if (DropDownList1.SelectedValue == "1")
            {
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter("select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,'' as photo_name,(case when t1.new_arrival=1 then 'Active' else 'Inactive' end) as new_arrival,(case when t1.featured=1 then 'Active' else 'Inactive' end) as featured,(case when t1.best_selling=1 then 'Active' else 'Inactive' end) as best_selling,((select name from categories where id = t3.category_id) + ' - ' + t3.name) as category,t1.part_no,t1.alter_part_no,t1.part_name,t4.name as brand,t5.name as unit,t1.rack_level,t1.green_limit,t1.yellow_limit,t1.red_limit,t1.new_arrival as a2,t1.featured as a3,t1.best_selling as a4,(case when t1.status=1 then 'Active' else 'Inactive' end) as status,t1.status as status1 from products t1 join subcategories t3 on t1.category_id=t3.id left join brands t4 on t1.brand_id=t4.id left join units t5 on t1.unit_id=t5.id where t1.new_arrival=1 and t1.product_type=1"), GridView1);
            }
            if (DropDownList1.SelectedValue == "2")
            {
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter("select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,'' as photo_name,(case when t1.new_arrival=1 then 'Active' else 'Inactive' end) as new_arrival,(case when t1.featured=1 then 'Active' else 'Inactive' end) as featured,(case when t1.best_selling=1 then 'Active' else 'Inactive' end) as best_selling,((select name from categories where id = t3.category_id) + ' - ' + t3.name) as category,t1.part_no,t1.alter_part_no,t1.part_name,t4.name as brand,t5.name as unit,t1.rack_level,t1.green_limit,t1.yellow_limit,t1.red_limit,t1.new_arrival as a2,t1.featured as a3,t1.best_selling as a4,(case when t1.status=1 then 'Active' else 'Inactive' end) as status,t1.status as status1 from products t1 join subcategories t3 on t1.category_id=t3.id left join brands t4 on t1.brand_id=t4.id left join units t5 on t1.unit_id=t5.id where t1.featured=1 and t1.product_type=1"), GridView1);
            }
            if (DropDownList1.SelectedValue == "3")
            {
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter("select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,'' as photo_name,(case when t1.new_arrival=1 then 'Active' else 'Inactive' end) as new_arrival,(case when t1.featured=1 then 'Active' else 'Inactive' end) as featured,(case when t1.best_selling=1 then 'Active' else 'Inactive' end) as best_selling,((select name from categories where id = t3.category_id) + ' - ' + t3.name) as category,t1.part_no,t1.alter_part_no,t1.part_name,t4.name as brand,t5.name as unit,t1.rack_level,t1.green_limit,t1.yellow_limit,t1.red_limit,t1.new_arrival as a2,t1.featured as a3,t1.best_selling as a4,(case when t1.status=1 then 'Active' else 'Inactive' end) as status,t1.status as status1 from products t1 join subcategories t3 on t1.category_id=t3.id left join brands t4 on t1.brand_id=t4.id left join units t5 on t1.unit_id=t5.id where t1.best_selling=1 and t1.product_type=1"), GridView1);
            }
            if (DropDownList1.SelectedValue == "4")
            {
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter("select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,'' as photo_name,(case when t1.new_arrival=1 then 'Active' else 'Inactive' end) as new_arrival,(case when t1.featured=1 then 'Active' else 'Inactive' end) as featured,(case when t1.best_selling=1 then 'Active' else 'Inactive' end) as best_selling,((select name from categories where id = t3.category_id) + ' - ' + t3.name) as category,t1.part_no,t1.alter_part_no,t1.part_name,t4.name as brand,t5.name as unit,t1.rack_level,t1.green_limit,t1.yellow_limit,t1.red_limit,t1.new_arrival as a2,t1.featured as a3,t1.best_selling as a4,(case when t1.status=1 then 'Active' else 'Inactive' end) as status,t1.status as status1 from products t1 join subcategories t3 on t1.category_id=t3.id left join brands t4 on t1.brand_id=t4.id left join units t5 on t1.unit_id=t5.id where t1.product_type=1"), GridView1);
            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 3].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 4].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 5].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 3].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 4].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 5].Visible = false;

                string product_name = dbConnection.GetColumnValWithoutParameter("select name from productphotos where product_id='" + e.Row.Cells[0].Text + "' and featured=1", "name");
                if (product_name == "")
                {
                    e.Row.Cells[4].Text = "<img src='Images/no-images' width='60px' height='100px'/>";
                }
                else
                {
                    e.Row.Cells[4].Text = "<img src='Products/" + product_name + "' width='60px' height='100px'/>";
                }
                

                //e.Row.Cells[e.Row.Cells.Count - 7].Text = Server.HtmlDecode(e.Row.Cells[e.Row.Cells.Count - 7].Text);

                //e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Center;
                //e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Center;
                //status
                if (e.Row.Cells[e.Row.Cells.Count - 1].Text == "1")
                {
                    e.Row.Cells[e.Row.Cells.Count - 2].CssClass = "joniStatus text-center";

                }
                if (e.Row.Cells[e.Row.Cells.Count - 1].Text == "0")
                {
                    e.Row.Cells[e.Row.Cells.Count - 2].CssClass = "joniStatus1 text-center";
                }
                //new arrival
                if (e.Row.Cells[e.Row.Cells.Count - 5].Text == "True")
                {
                    e.Row.Cells[5].CssClass = "joniStatus text-center";

                }
                if (e.Row.Cells[e.Row.Cells.Count - 5].Text == "False")
                {
                    e.Row.Cells[5].CssClass = "joniStatus1 text-center";
                }
                //featured
                if (e.Row.Cells[e.Row.Cells.Count - 4].Text == "True")
                {
                    e.Row.Cells[6].CssClass = "joniStatus text-center";

                }
                if (e.Row.Cells[e.Row.Cells.Count - 4].Text == "False")
                {
                    e.Row.Cells[6].CssClass = "joniStatus1 text-center";
                }
                //best selling
                if (e.Row.Cells[e.Row.Cells.Count - 3].Text == "True")
                {
                    e.Row.Cells[7].CssClass = "joniStatus text-center";

                }
                if (e.Row.Cells[e.Row.Cells.Count - 3].Text == "False")
                {
                    e.Row.Cells[7].CssClass = "joniStatus1 text-center";
                }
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

        protected void btnAddPhoto_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            Session["photo_product_id"] = grdrow.Cells[0].Text;
            DropDownList1_SelectedIndexChanged(sender, e);
            var alertScript = "window.open('AddPhoto.aspx');";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
        }

        protected void btnNewArrival_Click(object sender, EventArgs e)
        {
            statusbutton = 3;
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            txtStatusId.Text = grdrow.Cells[0].Text;
            if (grdrow.Cells[grdrow.Cells.Count - 5].Text == "True")
            {
                lblStatus.Text = "Active";
            }
            if (grdrow.Cells[grdrow.Cells.Count - 5].Text == "False")
            {
                lblStatus.Text = "Inactive";
            }
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#statusModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }

        protected void btnFeatured_Click(object sender, EventArgs e)
        {
            statusbutton = 4;
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            txtStatusId.Text = grdrow.Cells[0].Text;
            if (grdrow.Cells[grdrow.Cells.Count - 4].Text == "True")
            {
                lblStatus.Text = "Active";
            }
            if (grdrow.Cells[grdrow.Cells.Count - 4].Text == "False")
            {
                lblStatus.Text = "Inactive";
            }
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#statusModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }

        protected void btnBestSelling_Click(object sender, EventArgs e)
        {
            statusbutton = 5;
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            txtStatusId.Text = grdrow.Cells[0].Text;
            if (grdrow.Cells[grdrow.Cells.Count - 3].Text == "True")
            {
                lblStatus.Text = "Active";
            }
            if (grdrow.Cells[grdrow.Cells.Count - 3].Text == "False")
            {
                lblStatus.Text = "Inactive";
            }
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#statusModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }

        protected void btnStatus_Click(object sender, EventArgs e)
        {
            statusbutton = 1;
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
            if (statusbutton == 1)
            {
                if (lblStatus.Text == "Active")
                {
                    strnewrecord = "update products set status=0,updated_at=getdate() where id=@id";
                }
                else
                {
                    strnewrecord = "update products set status=1,updated_at=getdate() where id=@id";
                }
            }
            if (statusbutton == 3)
            {
                if (lblStatus.Text == "Active")
                {
                    strnewrecord = "update products set new_arrival=0,updated_at=getdate() where id=@id";
                }
                else
                {
                    strnewrecord = "update products set new_arrival=1,updated_at=getdate() where id=@id";
                }
            }
            if (statusbutton == 4)
            {
                if (lblStatus.Text == "Active")
                {
                    strnewrecord = "update products set featured=0,updated_at=getdate() where id=@id";
                }
                else
                {
                    strnewrecord = "update products set featured=1,updated_at=getdate() where id=@id";
                }
            }
            if (statusbutton == 5)
            {
                if (lblStatus.Text == "Active")
                {
                    strnewrecord = "update products set best_selling=0,updated_at=getdate() where id=@id";
                }
                else
                {
                    strnewrecord = "update products set best_selling=1,updated_at=getdate() where id=@id";
                }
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
            if (TextBox1.Text != "")
            {
                Button2_Click(sender, e);
            }
            else
            {
                DropDownList1_SelectedIndexChanged(sender, e);
            }
        }
        //Gridview Delete Link
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            SqlParameter[] sp2 =
            {
                new SqlParameter("@product_id", SqlDbType.BigInt) {Value = grdrow.Cells[0].Text}
            };
            SqlParameter[] sp2_3 =
            {
                new SqlParameter("@product_id", SqlDbType.BigInt) {Value = grdrow.Cells[0].Text}
            };
            if (dbConnection.IsExistWithParameter("select * from purchasedetails where product_id = @product_id", sp2))
            {
                var alertScript = "alert('Please deleted respective data...');window.open('SaprePartsList.aspx','_self');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
            }
            else if (dbConnection.IsExistWithParameter("select * from productphotos where product_id = @product_id", sp2_3))
            {
                var alertScript = "alert('Please delete photos of this product...');window.open('ProductList.aspx','_self')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
            }
            else
            {
                string strconnection = dbConnection.strconnection;
                SqlConnection myConnection = new SqlConnection(strconnection);
                SqlTransaction transaction;
                myConnection.Open();
                transaction = myConnection.BeginTransaction();
                try
                {
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "delete from products where id=@id";
                    SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@id", grdrow.Cells[0].Text);
                    myCommand.ExecuteNonQuery();

                    strnewrecord = "";
                    strnewrecord = "delete from opmodelproductrels where product_id=@product_id";
                    myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@product_id", grdrow.Cells[0].Text);
                    myCommand.ExecuteNonQuery();

                    transaction.Commit();
                    myConnection.Close();

                    var alertScript = "alert('Delete Successfully...');window.open('SparePartsList.aspx','_self');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                }
                catch (SqlException sqlError)
                {
                    transaction.Rollback();
                    myConnection.Close();
                    string alertScript = sqlError.Message;
                    ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                }
            }
        }
        protected void btnSupportingVehicle_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            SqlParameter[] sp3 =
            {
                new SqlParameter("@product_id", SqlDbType.BigInt) { Value = grdrow.Cells[0].Text },
            };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select t3.name as 'Maker',t2.name as 'Model', t1.myear as 'Manufacture Year',t1.chesis_no as 'Chesis No',t1.eng_no as 'Engine No' from opmodelproductrels t1 join opmodels t2 on t1.opmodel_id=t2.id join opmakers t3 on t2.opmaker_id=t3.id where t1.product_id=@product_id", sp3), GridView2);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#SupportVehicleModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            GridView1.DataSource = null;
            GridView1.DataBind();

            SqlParameter[] sp4_1 =
                {
                    new SqlParameter("@SearchText", SqlDbType.VarChar, 64) { Value = TextBox1.Text }
                };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,'' as photo_name,(case when t1.new_arrival=1 then 'Active' else 'Inactive' end) as new_arrival,(case when t1.featured=1 then 'Active' else 'Inactive' end) as featured,(case when t1.best_selling=1 then 'Active' else 'Inactive' end) as best_selling,((select name from categories where id = t3.category_id) + ' - ' + t3.name) as category,t1.part_no,t1.alter_part_no,t1.part_name,t4.name as brand,t5.name as unit,t1.rack_level,t1.green_limit,t1.yellow_limit,t1.red_limit,t1.new_arrival as a2,t1.featured as a3,t1.best_selling as a4,(case when t1.status=1 then 'Active' else 'Inactive' end) as status,t1.status as status1 from products t1 join subcategories t3 on t1.category_id=t3.id left join brands t4 on t1.brand_id=t4.id left join units t5 on t1.unit_id=t5.id where (t1.part_no like @SearchText + '%' or t1.alter_part_no like @SearchText + '%') and t1.product_type=1", sp4_1), GridView1);
        }

        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}