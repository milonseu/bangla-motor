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
    public partial class AddSpareParts : System.Web.UI.Page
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
                        DropDownList4_SelectedIndexChanged(sender, e);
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
                            DropDownList4_SelectedIndexChanged(sender, e);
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
            getCategoryData();

            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from brands where status=1"), DropDownList2, "name", "id");
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from units where status=1"), DropDownList3, "name", "id");

            DataTable dt1 = new DataTable();
            DataColumn dc1 = new DataColumn("maker");
            DataColumn dc2 = new DataColumn("model");
            DataColumn dc3 = new DataColumn("myear");
            DataColumn dc4 = new DataColumn("chesis_no");
            DataColumn dc5 = new DataColumn("eng_no");
            DataColumn dc6 = new DataColumn("model_id");

            dt1.Columns.Add(dc1);
            dt1.Columns.Add(dc2);
            dt1.Columns.Add(dc3);
            dt1.Columns.Add(dc4);
            dt1.Columns.Add(dc5);
            dt1.Columns.Add(dc6);
            ViewState["dt1"] = dt1;

            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from opmakers where status=1"), DropDownList4, "name", "id");
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("with years as (select 1945 as value union all select value + 1 from years where value + 1 <= year(DATEADD(year, 5, getdate()))) select years.value from years"), DropDownList6, "value", "value");

            Button2.Visible = true;
            Button3.Visible = false;
        }
        public void getCategoryData()
        {
            DropDownList1.Items.Clear();
            DropDownList1.Items.Insert(0, new ListItem("--Select--", ""));
            DataTable dt = new DataTable();
            dt = dbConnection.GetDataTableWithoutParameter("select t1.id,t1.name as subcategory,t2.name as category from subcategories t1 join categories t2 on t1.category_id=t2.id where t1.status=1 and t2.status=1");
            foreach (DataRow row in dt.Rows)
            {
                ListItem item = new ListItem();
                item.Text = row["subcategory"].ToString();
                item.Value = row["id"].ToString();
                item.Attributes["data-group"] = row["category"].ToString();
                DropDownList1.Items.Add(item);
            }
        }
        public void getCategoryData11(string categoryId)
        {
            getCategoryData();
            for (int i = 0; i < DropDownList1.Items.Count; i++)
            {
                if (DropDownList1.Items[i].Value == categoryId)
                {
                    DropDownList1.SelectedIndex = i;
                }
            }
        }
        //Submit
        protected void Button2_Click(object sender, EventArgs e)
        {
            bool check = false;
            long product_id = 0;

            string strconnection = dbConnection.strconnection;
            SqlConnection myConnection = new SqlConnection(strconnection);
            SqlTransaction transaction;
            myConnection.Open();
            transaction = myConnection.BeginTransaction();
            try
            {
                strnewrecord = "";
                strnewrecord = "insert into products (category_id,part_no,alter_part_no,part_name,brand_id,unit_id,rack_level,green_limit,yellow_limit,red_limit, " +
                    "short_description,product_type,exclude_status,user_id) values( " +
                    "@category_id,@part_no,@alter_part_no,@part_name,@brand_id,@unit_id,@rack_level,@green_limit,@yellow_limit,@red_limit, " +
                    "@short_description,1,@exclude_status,@user_id);SELECT CAST(scope_identity() AS bigint)";
                SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@category_id", DropDownList1.SelectedValue);
                myCommand.Parameters.AddWithValue("@part_no", TextBox1.Text);
                if (TextBox11.Text == "")
                {
                    myCommand.Parameters.AddWithValue("@alter_part_no", TextBox1.Text);
                }
                else
                {
                    myCommand.Parameters.AddWithValue("@alter_part_no", TextBox11.Text);
                }
                myCommand.Parameters.AddWithValue("@part_name", TextBox2.Text);
                myCommand.Parameters.AddWithValue("@brand_id", DropDownList2.SelectedValue);
                myCommand.Parameters.AddWithValue("@unit_id", DropDownList3.SelectedValue);
                myCommand.Parameters.AddWithValue("@rack_level", TextBox3.Text);
                myCommand.Parameters.AddWithValue("@green_limit", TextBox4.Text);
                myCommand.Parameters.AddWithValue("@yellow_limit", TextBox5.Text);
                myCommand.Parameters.AddWithValue("@red_limit", TextBox6.Text);
                myCommand.Parameters.AddWithValue("@short_description", TextBox7.Text);
                if (CheckBox1.Checked)
                {
                    myCommand.Parameters.AddWithValue("@exclude_status", 1);
                }
                else
                {
                    myCommand.Parameters.AddWithValue("@exclude_status", 0);
                }
                myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                product_id = (long)myCommand.ExecuteScalar();
                if (GridView1.Rows.Count > 0)
                {
                    for (int i = 0; i < GridView1.Rows.Count; i++)
                    {
                        strnewrecord = "";
                        strnewrecord = "insert into opmodelproductrels (product_id,opmodel_id,myear,chesis_no,eng_no) values(@product_id,@opmodel_id,@myear,@chesis_no,@eng_no)";
                        myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                        myCommand.Parameters.AddWithValue("@product_id", product_id);
                        myCommand.Parameters.AddWithValue("@opmodel_id", GridView1.Rows[i].Cells[6].Text);
                        myCommand.Parameters.AddWithValue("@myear", GridView1.Rows[i].Cells[3].Text);
                        myCommand.Parameters.AddWithValue("@chesis_no", GridView1.Rows[i].Cells[4].Text.Replace("&nbsp;", ""));
                        myCommand.Parameters.AddWithValue("@eng_no", GridView1.Rows[i].Cells[5].Text.Replace("&nbsp;", ""));
                        myCommand.ExecuteNonQuery();
                    }
                }
                transaction.Commit();
                myConnection.Close();
                check = true;
            }
            catch (SqlException sqlError)
            {
                transaction.Rollback();
                myConnection.Close();
                string alertScript = sqlError.Message;
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }

            if (check)
            {
                DataTable dt1 = ViewState["dt1"] as DataTable;
                dt1.Rows.Clear();
                ViewState["dt1"] = dt1;
                BindGrid1();
                string alertScript = "alert('Spare Parts Submitted Successfully...');window.open('AddSpareParts.aspx','_self');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }
            else
            {
                string alertScript = "alert('Error...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }
        }
        //Refresh
        protected void Button5_Click(object sender, EventArgs e)
        {
            GetData();
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
            TextBox7.Text = "";
            TextBox11.Text = "";
            CheckBox1.Checked = false;

            DropDownList2.SelectedIndex = 0;
            DropDownList3.SelectedValue = "";

            GridView2.SelectedIndex = -1;
            HiddenField1.Value = "";

            DataTable dt1 = ViewState["dt1"] as DataTable;
            dt1.Rows.Clear();
            ViewState["dt1"] = dt1;
            BindGrid1();
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[e.Row.Cells.Count - 2].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[e.Row.Cells.Count - 2].Visible = false;
                Label lab13 = (Label)e.Row.FindControl("Label13");
                lab13.Text = (e.Row.RowIndex + 1).ToString();
                e.Row.Cells[e.Row.Cells.Count - 1].CssClass = "text-center";
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            GridViewRow row = (sender as LinkButton).NamingContainer as GridViewRow;
            DataTable dt1 = ViewState["dt1"] as DataTable;
            dt1.Rows.RemoveAt(row.RowIndex);
            ViewState["dt1"] = dt1;
            BindGrid1();

            var categoryId = DropDownList1.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }
        protected void BindGrid1()
        {
            GridView1.DataSource = ViewState["dt1"] as DataTable;
            GridView1.DataBind();
        }
        protected void DropDownList4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList4.SelectedValue == "")
            {
                DropDownList5.Items.Clear();
            }
            else
            {
                myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from opmodels where status=1 and opmaker_id=" + DropDownList4.SelectedValue + ""), DropDownList5, "name", "id");
            }
            var categoryId = DropDownList1.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }
        //Add More
        protected void Button6_Click(object sender, EventArgs e)
        {
            if (DropDownList4.SelectedValue != "" && DropDownList5.SelectedValue != "" && DropDownList6.SelectedValue != "")
            {
                DataTable dt1 = ViewState["dt1"] as DataTable;
                if (GridView1.Rows.Count > 0)
                {
                    int check = 0;
                    for (int i = 0; i < GridView1.Rows.Count; i++)
                    {
                        if (DropDownList5.SelectedValue == GridView1.Rows[i].Cells[6].Text && DropDownList6.SelectedValue == GridView1.Rows[i].Cells[3].Text && TextBox9.Text == GridView1.Rows[i].Cells[4].Text)
                        {
                            check = 1;
                        }
                    }
                    if (check == 0)
                    {
                        dt1.Rows.Add(DropDownList4.SelectedItem.Text, DropDownList5.SelectedItem.Text, DropDownList6.SelectedValue,TextBox9.Text, TextBox10.Text,DropDownList5.SelectedValue);
                        ViewState["dt1"] = dt1;
                        BindGrid1();
                    }
                    else
                    {
                        var alertScript = "alert('Already Exists!...')";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                        DropDownList4.SelectedValue = "";
                        DropDownList5.Items.Clear();
                        DropDownList6.SelectedValue = "";
                        GridView1.SelectedIndex = -1;
                        TextBox9.Text = "";
                        TextBox10.Text = "";
                    }
                }
                else
                {
                    dt1.Rows.Add(DropDownList4.SelectedItem.Text, DropDownList5.SelectedItem.Text, DropDownList6.SelectedValue, TextBox9.Text, TextBox10.Text, DropDownList5.SelectedValue);
                    ViewState["dt1"] = dt1;
                    BindGrid1();
                }
            }
            else
            {
                var alertScript = "alert('Please Select All the Required Field...')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                DropDownList4.SelectedValue = "";
                DropDownList5.Items.Clear();
                DropDownList6.SelectedValue = "";
                GridView1.SelectedIndex = -1;

                TextBox9.Text = "";
                TextBox10.Text = "";
            }
            var categoryId = DropDownList1.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }
        //Edit Button
        protected void Button3_Click(object sender, EventArgs e)
        {
            bool check = false;

            string strconnection = dbConnection.strconnection;
            SqlConnection myConnection = new SqlConnection(strconnection);
            SqlTransaction transaction;
            myConnection.Open();
            transaction = myConnection.BeginTransaction();
            try
            {
                strnewrecord = "";
                strnewrecord = "update products set category_id=@category_id,part_no=@part_no,alter_part_no=@alter_part_no,part_name=@part_name,brand_id=@brand_id,unit_id=@unit_id,rack_level=@rack_level,green_limit=@green_limit,yellow_limit=@yellow_limit,red_limit=@red_limit, " +
                    "short_description=@short_description,exclude_status=@exclude_status,user_id=@user_id where id=@id";
                SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@category_id", DropDownList1.SelectedValue);
                myCommand.Parameters.AddWithValue("@part_no", TextBox1.Text);
                if (TextBox11.Text == "")
                {
                    myCommand.Parameters.AddWithValue("@alter_part_no", TextBox1.Text);
                }
                else
                {
                    myCommand.Parameters.AddWithValue("@alter_part_no", TextBox11.Text);
                }
                myCommand.Parameters.AddWithValue("@part_name", TextBox2.Text);
                myCommand.Parameters.AddWithValue("@brand_id", DropDownList2.SelectedValue);
                myCommand.Parameters.AddWithValue("@unit_id", DropDownList3.SelectedValue);
                myCommand.Parameters.AddWithValue("@rack_level", TextBox3.Text);
                myCommand.Parameters.AddWithValue("@green_limit", TextBox4.Text);
                myCommand.Parameters.AddWithValue("@yellow_limit", TextBox5.Text);
                myCommand.Parameters.AddWithValue("@red_limit", TextBox6.Text);
                myCommand.Parameters.AddWithValue("@short_description", TextBox7.Text);
                if (CheckBox1.Checked)
                {
                    myCommand.Parameters.AddWithValue("@exclude_status", 1);
                }
                else
                {
                    myCommand.Parameters.AddWithValue("@exclude_status", 0);
                }
                myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                myCommand.Parameters.AddWithValue("@id", HiddenField1.Value);
                myCommand.ExecuteNonQuery();

                strnewrecord = "";
                strnewrecord = "delete from opmodelproductrels where product_id=@product_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@product_id", HiddenField1.Value);
                myCommand.ExecuteNonQuery();

                if (GridView1.Rows.Count > 0)
                {
                    for (int i = 0; i < GridView1.Rows.Count; i++)
                    {
                        strnewrecord = "";
                        strnewrecord = "insert into opmodelproductrels (product_id,opmodel_id,myear,chesis_no,eng_no) values(@product_id,@opmodel_id,@myear,@chesis_no,@eng_no)";
                        myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                        myCommand.Parameters.AddWithValue("@product_id", HiddenField1.Value);
                        myCommand.Parameters.AddWithValue("@opmodel_id", GridView1.Rows[i].Cells[6].Text);
                        myCommand.Parameters.AddWithValue("@myear", GridView1.Rows[i].Cells[3].Text);
                        myCommand.Parameters.AddWithValue("@chesis_no", GridView1.Rows[i].Cells[4].Text.Replace("&nbsp;",""));
                        myCommand.Parameters.AddWithValue("@eng_no", GridView1.Rows[i].Cells[5].Text.Replace("&nbsp;", ""));
                        myCommand.ExecuteNonQuery();
                    }
                }
                transaction.Commit();
                myConnection.Close();
                check = true;
            }
            catch (SqlException sqlError)
            {
                transaction.Rollback();
                myConnection.Close();
                string alertScript = sqlError.Message;
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }

            if (check)
            {
                DataTable dt1 = ViewState["dt1"] as DataTable;
                dt1.Rows.Clear();
                ViewState["dt1"] = dt1;
                BindGrid1();

                string alertScript = "alert('Spare Parts Updated Successfully...');window.open('AddSpareParts.aspx','_self');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                //Button5_Click(sender, e);
                //Button4_Click(sender, e);
            }
            else
            {
                string alertScript = "alert('Error...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }
        }

        protected void GridView2_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;
            }
        }

        protected void GridView2_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = dbConnection.GetDataTableWithoutParameter("select id,category_id,part_no,alter_part_no,part_name,brand_id,unit_id,rack_level,green_limit,yellow_limit,red_limit,short_description from products where id='" + GridView2.SelectedRow.Cells[0].Text +"'");
            HiddenField1.Value = dt.Rows[0]["id"].ToString();
            for (int i = 0; i < DropDownList1.Items.Count; i++)
            {
                if (DropDownList1.Items[i].Value == dt.Rows[0]["category_id"].ToString())
                {
                    DropDownList1.SelectedIndex = i;
                }
            }
            TextBox1.Text = dt.Rows[0]["part_no"].ToString();
            TextBox11.Text = dt.Rows[0]["alter_part_no"].ToString();
            TextBox2.Text = dt.Rows[0]["part_name"].ToString();
            for (int i = 0; i < DropDownList2.Items.Count; i++)
            {
                if (DropDownList2.Items[i].Value == dt.Rows[0]["brand_id"].ToString())
                {
                    DropDownList2.SelectedIndex = i;
                }
            }
            for (int i = 0; i < DropDownList3.Items.Count; i++)
            {
                if (DropDownList3.Items[i].Value == dt.Rows[0]["unit_id"].ToString())
                {
                    DropDownList3.SelectedIndex = i;
                }
            }
            TextBox3.Text = dt.Rows[0]["rack_level"].ToString();
            TextBox4.Text = dt.Rows[0]["green_limit"].ToString();
            TextBox5.Text = dt.Rows[0]["yellow_limit"].ToString();
            TextBox6.Text = dt.Rows[0]["red_limit"].ToString();
            TextBox7.Text = dt.Rows[0]["short_description"].ToString();

            SqlParameter[] sp3_1 =
            {
                new SqlParameter("@product_id", SqlDbType.BigInt) { Value = HiddenField1.Value },
            };
            DataTable dt1 = dbConnection.GetDataTableWithParameter("select t3.name as maker,t2.name as model, t1.myear as myear,t1.chesis_no,t1.eng_no,t1.opmodel_id as model_id from opmodelproductrels t1 join opmodels t2 on t1.opmodel_id=t2.id join opmakers t3 on t2.opmaker_id=t3.id where t1.product_id=@product_id", sp3_1);
            ViewState["dt1"] = dt1;
            BindGrid1();

            var categoryId = DropDownList1.SelectedValue;
            getCategoryData11(categoryId.ToString());

            Button2.Visible = false;
            Button3.Visible = true;
        }

        protected void btnSupportingVehicle_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            SqlParameter[] sp3 =
            {
                new SqlParameter("@product_id", SqlDbType.BigInt) { Value = grdrow.Cells[0].Text },
            };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select t3.name as 'Maker',t2.name as 'Model', t1.myear as 'Manufacture Year',t1.chesis_no as 'Chesis No',t1.eng_no as 'Engine No' from opmodelproductrels t1 join opmodels t2 on t1.opmodel_id=t2.id join opmakers t3 on t2.opmaker_id=t3.id where t1.product_id=@product_id", sp3), GridView3);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#SupportVehicleModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }
        //Search For Edit
        protected void Button4_Click(object sender, EventArgs e)
        {
            SqlParameter[] sp4_1 =
                {
                    new SqlParameter("@SearchText", SqlDbType.VarChar, 64) { Value = TextBox8.Text }
                };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select t1.id,((select name from categories where id = t3.category_id) + ' - ' + t3.name) as category,t1.part_no,t1.alter_part_no,t1.part_name,t1.short_description,t4.name as brand,t5.name as unit,t1.rack_level,t1.green_limit,t1.yellow_limit,t1.red_limit from products t1 join subcategories t3 on t1.category_id=t3.id left join brands t4 on t1.brand_id=t4.id left join units t5 on t1.unit_id=t5.id where (t1.part_no like @SearchText + '%' or t1.alter_part_no like @SearchText + '%') and t1.product_type=1", sp4_1), GridView2);
            var categoryId = DropDownList1.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }

        protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox1.Checked)
            {
                TextBox4.Text = "0";
                TextBox5.Text = "0";
                TextBox6.Text = "0";

                TextBox4.Enabled = false;
                TextBox5.Enabled = false;
                TextBox6.Enabled = false;
            }
            else
            {
                TextBox4.Text = "0";
                TextBox5.Text = "0";
                TextBox6.Text = "0";

                TextBox4.Enabled = true;
                TextBox5.Enabled = true;
                TextBox6.Enabled = true;
            }
        }
    }
}