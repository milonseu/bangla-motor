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
    public partial class OpeningBalances : System.Web.UI.Page
    {
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        public static int buttonclick = 0;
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

            RadioButton1.Checked = true;

            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from businessyear where status=1 and closing_status=0"), DropDownList1, "name", "id");
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,('('+accno+') ' + name) as name from chartofaccounts where status=1 and alevel>2 and groupby=0 order by name"), DropDownList2, "name", "id");
            //myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter("select t1.id,ROW_NUMBER() over (order by t1.id) as Sl,t1.no_of_coupon,t1.coupon_code,(select top 1 convert(varchar,expired,103) from coupondetails where coupon_id=t1.id) as expired,(case when t1.status=1 then 'Active' else 'Inactive' end) as status,t1.status as status1 from coupons t1"), GridView1);
        }
        //Sister Concern Change
        protected void DropDownList3_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList2.SelectedIndex = 0;
            GridView1.DataSource = null;
            GridView1.DataBind();
        }
        //Business Year Change
        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList2.SelectedIndex = 0;
            GridView1.DataSource = null;
            GridView1.DataBind();
        }
        //Chart of Accounts Change
        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlParameter[] sqlParameter =
            {
                new SqlParameter("fyear", SqlDbType.BigInt) {Value = DropDownList1.SelectedValue},
                new SqlParameter("chartofaccount_id", SqlDbType.BigInt) {Value = DropDownList2.SelectedValue},
            };
            if (DropDownList1.SelectedValue == "")
            {

            }
            else
            {
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select t1.id,ROW_NUMBER() over (order by t1.accno) as sl,t1.accno,t1.name,t1.opndebit,t1.opncredit,t3.name as fyear from openingbalances t1 join businessyear t3 on t1.fyear=t3.id where t1.fyear=@fyear and t1.chartofaccount_id=@chartofaccount_id", sqlParameter), GridView1);
            }
        }
        //Submit
        protected void Button2_Click(object sender, EventArgs e)
        {
            bool check = false;
            string query = "";
            SqlParameter[] sp1 =
            {
                new SqlParameter("fyear", SqlDbType.BigInt) {Value = DropDownList1.SelectedValue},
                new SqlParameter("chartofaccount_id", SqlDbType.BigInt) {Value = DropDownList2.SelectedValue},
            };
            query = "select * from openingbalances where fyear=@fyear and chartofaccount_id=@chartofaccount_id";
            if (dbConnection.IsExistWithParameter(query, sp1))
            {
                var alertScript = "alert('Opening Balance is already added...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                return;
            }
            SqlParameter[] sp11 =
            {
                new SqlParameter("id", SqlDbType.BigInt) {Value = DropDownList2.SelectedValue},
                new SqlParameter("opndebit", SqlDbType.Money) {Value = TextBox1.Text},
                new SqlParameter("fyear", SqlDbType.BigInt) {Value = DropDownList1.SelectedValue},
                new SqlParameter("user_id", SqlDbType.BigInt) {Value = Request.Cookies["uid"].Value},
            };
            query = "";
            if (RadioButton1.Checked)
            {
                query = "insert into openingbalances (chartofaccount_id,accno,name,parent_id,alevel,ditype,whereto,groupby,opndebit,opncredit,fyear,user_id) select id,accno,name,parent_id,alevel,ditype,whereto,groupby,@opndebit,0,@fyear,@user_id from chartofaccounts where id=@id";
            }
            else
            {
                query = "insert into openingbalances (chartofaccount_id,accno,name,parent_id,alevel,ditype,whereto,groupby,opndebit,opncredit,fyear,user_id) select id,accno,name,parent_id,alevel,ditype,whereto,groupby,0,@opndebit,@fyear,@user_id from chartofaccounts where id=@id";
            }
            check = dbConnection.ExecuteQuery(query, sp11);
            if (check)
            {
                string alertScript = "alert('Opening Balance Added Successfully...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                DropDownList2_SelectedIndexChanged(sender, e);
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
            SqlParameter[] sp3 =
            {
                new SqlParameter("id", SqlDbType.BigInt) {Value=GridView1.SelectedRow.Cells[0].Text}
            };

            DataSet ds = dbConnection.GetDataSetWithParameter("select * from openingbalances where id=@id", sp3);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < DropDownList1.Items.Count; i++)
                {
                    if (DropDownList1.Items[i].Value == ds.Tables[0].Rows[0]["fyear"].ToString())
                    {
                        DropDownList1.SelectedIndex = i;
                    }
                }
                for (int i = 0; i < DropDownList2.Items.Count; i++)
                {
                    if (DropDownList2.Items[i].Value == ds.Tables[0].Rows[0]["chartofaccount_id"].ToString())
                    {
                        DropDownList2.SelectedIndex = i;
                    }
                }
                if (Convert.ToDecimal(ds.Tables[0].Rows[0]["opndebit"].ToString()) > 0)
                {
                    RadioButton1.Checked = true;
                    TextBox1.Text = ds.Tables[0].Rows[0]["opndebit"].ToString();
                }
                else
                {
                    RadioButton2.Checked = true;
                    TextBox1.Text = ds.Tables[0].Rows[0]["opncredit"].ToString();
                }
            }
            DropDownList1.Enabled = false;
            DropDownList2.Enabled = false;

            Button2.Visible = false;
            Button3.Visible = true;
            Button4.Visible = true;
            Button5.Visible = true;
        }
        //Edit
        protected void Button3_Click(object sender, EventArgs e)
        {
            bool check = false;
            string query = "";
            SqlParameter[] sp111 =
            {
                new SqlParameter("opndebit", SqlDbType.Money) {Value = TextBox1.Text},
                new SqlParameter("id", SqlDbType.BigInt) {Value = txtHiddenId.Text},
            };
            if (RadioButton1.Checked)
            {
                query = "update openingbalances set opndebit=@opndebit,opncredit=0 where id=@id";
            }
            else
            {
                query = "update openingbalances set opndebit=0,opncredit=@opndebit where id=@id";
            }
            check = dbConnection.ExecuteQuery(query, sp111);
            if (check)
            {
                string alertScript = "alert('Opening Balance Editted Successfully...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                DropDownList2_SelectedIndexChanged(sender, e);
                Button5_Click(sender, e);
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

            DropDownList1.Enabled = true;
            DropDownList2.Enabled = true;
        }
        //Delete
        protected void Button4_Click(object sender, EventArgs e)
        {

        }
    }
}