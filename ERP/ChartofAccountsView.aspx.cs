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
    public partial class ChartofAccountsView : System.Web.UI.Page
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
        public void GetData()
        {
            Load_tree();
        }
        protected DataSet PDataset(string select_statement)
        {
            string strconnection = dbConnection.strconnection;
            SqlConnection myConnection = new SqlConnection(strconnection);
            myConnection.Open();
            SqlDataAdapter ad = new SqlDataAdapter(select_statement, myConnection);
            DataSet ds = new DataSet();
            ad.Fill(ds);
            myConnection.Close();
            return ds;
        }
        public void Load_tree()
        {
            DataSet PrSet = PDataset("select concat(name,' (',accno,')') as name,id,parent_id from chartofaccounts order by id");
            TreeView1.Nodes.Clear();
            foreach (DataRow dr in PrSet.Tables[0].Rows)
            {
                if (dr["parent_id"].ToString() == "")
                {
                    TreeNode tnParent = new TreeNode();
                    tnParent.Text = dr["name"].ToString();
                    string value = dr["id"].ToString();
                    tnParent.Expand();
                    TreeView1.Nodes.Add(tnParent);
                    FillChild(tnParent, value);
                }
            }
        }

        public int FillChild(TreeNode parent, string IID)
        {
            DataSet ds = PDataset("select concat(name,' (',accno,')') as name,id from chartofaccounts WHERE parent_id ='" + IID + "'  order by id");
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    TreeNode child = new TreeNode();
                    child.Text = dr["name"].ToString();
                    string temp = dr["id"].ToString();
                    child.Expand();
                    parent.ChildNodes.Add(child);
                    FillChild(child, temp);
                }
                return 0;
            }
            else
            {
                return 0;
            }
        }
    }
}