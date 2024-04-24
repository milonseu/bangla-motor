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
    public partial class AddImportVehicles : System.Web.UI.Page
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
                        DropDownList2_SelectedIndexChanged(sender, e);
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
                            DropDownList2_SelectedIndexChanged(sender, e);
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

            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from opmakers where status=1"), DropDownList2, "name", "id");
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("with years as (select 1945 as value union all select value + 1 from years where value + 1 <= year(DATEADD(year, 5, getdate()))) select years.value from years"), DropDownList4, "value", "value");
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from units where status=1"), DropDownList5, "name", "id");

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
        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList2.SelectedValue == "")
            {
                DropDownList3.Items.Clear();
            }
            else
            {
                myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from opmodels where status=1 and opmaker_id=" + DropDownList2.SelectedValue + ""), DropDownList3, "name", "id");
            }
            var categoryId = DropDownList1.SelectedValue;
            getCategoryData11(categoryId.ToString());
        }
        //Submit Button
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
                strnewrecord = "insert into products (category_id,part_no,part_name,rack_level,unit_id,eng_no,chesis_no, " +
                    "short_description,product_type,user_id) values( " +
                    "@category_id,@part_no,@part_name,@rack_level,@unit_id,@eng_no,@chesis_no, " +
                    "@short_description,2,@user_id);SELECT CAST(scope_identity() AS bigint)";
                SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@category_id", DropDownList1.SelectedValue);
                myCommand.Parameters.AddWithValue("@part_no", TextBox1.Text);
                myCommand.Parameters.AddWithValue("@part_name", TextBox2.Text);
                myCommand.Parameters.AddWithValue("@rack_level", TextBox3.Text);
                myCommand.Parameters.AddWithValue("@unit_id", DropDownList5.SelectedValue);
                myCommand.Parameters.AddWithValue("@eng_no", TextBox4.Text);
                myCommand.Parameters.AddWithValue("@chesis_no", TextBox5.Text);
                myCommand.Parameters.AddWithValue("@short_description", TextBox6.Text);
                myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                product_id = (long)myCommand.ExecuteScalar();

                strnewrecord = "";
                strnewrecord = "insert into opmodelproductrels (product_id,opmodel_id,myear) values(@product_id,@opmodel_id,@myear)";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@product_id", product_id);
                myCommand.Parameters.AddWithValue("@opmodel_id", DropDownList3.SelectedValue);
                myCommand.Parameters.AddWithValue("@myear", DropDownList4.SelectedValue);
                myCommand.ExecuteNonQuery();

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
                string alertScript = "alert('Import Vehicles Submitted Successfully...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                Button5_Click(sender, e);
            }
            else
            {
                string alertScript = "alert('Error...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }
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
                strnewrecord = "update products set category_id=@category_id,part_no=@part_no,part_name=@part_name,rack_level=@rack_level,unit_id=@unit_id,eng_no=@eng_no,chesis_no=@chesis_no, " +
                    "short_description=@short_description,user_id=@user_id where id=@id";
                SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@category_id", DropDownList1.SelectedValue);
                myCommand.Parameters.AddWithValue("@part_no", TextBox1.Text);
                myCommand.Parameters.AddWithValue("@part_name", TextBox2.Text);
                myCommand.Parameters.AddWithValue("@rack_level", TextBox3.Text);
                myCommand.Parameters.AddWithValue("@unit_id", DropDownList5.SelectedValue);
                myCommand.Parameters.AddWithValue("@eng_no", TextBox4.Text);
                myCommand.Parameters.AddWithValue("@chesis_no", TextBox5.Text);
                myCommand.Parameters.AddWithValue("@short_description", TextBox6.Text);
                myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                myCommand.Parameters.AddWithValue("@id", HiddenField1.Value);
                myCommand.ExecuteNonQuery();
                strnewrecord = "";
                strnewrecord = "delete from opmodelproductrels where product_id=@product_id";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@product_id", HiddenField1.Value);
                myCommand.ExecuteNonQuery();
                strnewrecord = "";
                strnewrecord = "insert into opmodelproductrels (product_id,opmodel_id,myear) values(@product_id,@opmodel_id,@myear)";
                myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                myCommand.Parameters.AddWithValue("@product_id", HiddenField1.Value);
                myCommand.Parameters.AddWithValue("@opmodel_id", DropDownList3.SelectedValue);
                myCommand.Parameters.AddWithValue("@myear", DropDownList4.SelectedValue);
                myCommand.ExecuteNonQuery();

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
                string alertScript = "alert('Import Vehicles Update Successfully...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                Button5_Click(sender, e);
            }
            else
            {
                string alertScript = "alert('Error...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }
        }
        //Refresh Button
        protected void Button5_Click(object sender, EventArgs e)
        {
            GetData();
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
            DropDownList2.SelectedValue = "";
            DropDownList3.Items.Clear();
            DropDownList4.SelectedValue = "";
            DropDownList5.SelectedValue = "";

            GridView2.SelectedIndex = -1;
            HiddenField1.Value = "";
        }
        //Search For Edit
        protected void Button4_Click(object sender, EventArgs e)
        {
            SqlParameter[] sp4_1 =
                {
                    new SqlParameter("@part_no", SqlDbType.VarChar, 64) { Value = TextBox7.Text }
                };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select t1.id,((select name from categories where id = t2.category_id) + ' - ' + t2.name) as category,t1.part_no,t1.part_name,t1.rack_level,t6.name as unit,t5.name as maker,t4.name as model,t3.myear as myear,t1.eng_no,t1.chesis_no,t1.short_description from products t1 join subcategories t2 on t1.category_id=t2.id join opmodelproductrels t3 on t1.id=t3.product_id join opmodels t4 on t3.opmodel_id=t4.id join opmakers t5 on t4.opmaker_id=t5.id join units t6 on t1.unit_id=t6.id where t1.part_no=@part_no and t1.product_type=2", sp4_1), GridView2);
            var categoryId = DropDownList1.SelectedValue;
            getCategoryData11(categoryId.ToString());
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
            DataTable dt = dbConnection.GetDataTableWithoutParameter("select t1.id,t1.category_id,t1.part_no,t1.part_name,t1.rack_level,t1.unit_id,t4.id as maker_id,t3.id as model_id,t2.myear,t1.eng_no,t1.chesis_no,t1.short_description from products t1 join opmodelproductrels t2 on t1.id=t2.product_id join opmodels t3 on t2.opmodel_id=t3.id join opmakers t4 on t3.opmaker_id=t4.id where t1.id='" + GridView2.SelectedRow.Cells[0].Text +"'");
            HiddenField1.Value = dt.Rows[0]["id"].ToString();
            for (int i = 0; i < DropDownList1.Items.Count; i++)
            {
                if (DropDownList1.Items[i].Value == dt.Rows[0]["category_id"].ToString())
                {
                    DropDownList1.SelectedIndex = i;
                }
            }
            TextBox1.Text = dt.Rows[0]["part_no"].ToString();
            TextBox2.Text = dt.Rows[0]["part_name"].ToString();
            TextBox3.Text = dt.Rows[0]["rack_level"].ToString();
            for (int i = 0; i < DropDownList5.Items.Count; i++)
            {
                if (DropDownList5.Items[i].Value == dt.Rows[0]["unit_id"].ToString())
                {
                    DropDownList5.SelectedIndex = i;
                }
            }
            for (int i = 0; i < DropDownList2.Items.Count; i++)
            {
                if (DropDownList2.Items[i].Value == dt.Rows[0]["maker_id"].ToString())
                {
                    DropDownList2.SelectedIndex = i;
                }
            }
            DropDownList2_SelectedIndexChanged(sender, e);
            for (int i = 0; i < DropDownList3.Items.Count; i++)
            {
                if (DropDownList3.Items[i].Value == dt.Rows[0]["model_id"].ToString())
                {
                    DropDownList3.SelectedIndex = i;
                }
            }
            for (int i = 0; i < DropDownList4.Items.Count; i++)
            {
                if (DropDownList4.Items[i].Value == dt.Rows[0]["myear"].ToString())
                {
                    DropDownList4.SelectedIndex = i;
                }
            }

            TextBox4.Text = dt.Rows[0]["eng_no"].ToString();
            TextBox5.Text = dt.Rows[0]["chesis_no"].ToString();
            TextBox6.Text = dt.Rows[0]["short_description"].ToString();

            var categoryId = DropDownList1.SelectedValue;
            getCategoryData11(categoryId.ToString());

            Button2.Visible = false;
            Button3.Visible = true;
        }
    }
}