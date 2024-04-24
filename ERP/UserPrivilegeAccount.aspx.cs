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
    public partial class UserPrivilegeAccount : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Button2.Visible == true)
            {
                Button2.Visible = false;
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
            myBaseClass.PopulateDropDownList11(dbConnection.GetDataSetWithoutParameter("select id,(name + ' ('+ user_name +')') as name from users where status=1 and user_type<>'Super Admin'"), DropDownList1, "name", "id");
            myBaseClass.PopulateCheckBoxList(dbConnection.GetDataSetWithoutParameter("select id,(name + ' ('+ user_name +')') as name from users where status=1 and user_type<>'Super Admin'"), CheckBoxList1, "name", "id");
            //Response.Write("select \"User ID\" from meghnahr.\"employee\" t1 join meghnahr.\"user_module\" t2 on t1.\"Employee ID\"=t2.\"Employee ID\" where t1.\"User ID\"='" + Request.Cookies["devadmuid"].Value + "' and t2.\"Module ID\"='3'");
            if (DropDownList1.Items.Count > 0)
            {
                int j;
                for (j = 0; j <= CheckBoxList1.Items.Count - 1; j++)
                {
                    if (CheckBoxList1.Items[j].Value == DropDownList1.SelectedItem.Value)
                    {
                        CheckBoxList1.Items[j].Selected = true;
                    }
                }

                Load_tree();
            }
        }
        public void Load_tree()
        {
            DataSet PrSet = dbConnection.GetDataSetWithoutParameter("SELECT * FROM menus  where menu_type=3 order by MENU_ID");
            TreeView1.Nodes.Clear();
            foreach (DataRow dr in PrSet.Tables[0].Rows)
            {
                if (Convert.ToInt64(dr["PARENT_MENU_ID"].ToString()) == 0)
                {
                    TreeNode tnParent = new TreeNode();
                    tnParent.Text = dr["TITLE"].ToString();
                    tnParent.NavigateUrl = dr["NURL"].ToString();
                    string value = dr["MENU_ID"].ToString();
                    tnParent.Expand();
                    TreeView1.Nodes.Add(tnParent);
                    FillChild(tnParent, value);
                }
            }
        }

        public int FillChild(TreeNode parent, string IID)
        {
            SqlParameter[] sp1 =
                        {
                            new SqlParameter("@PARENT_MENU_ID", SqlDbType.Int) { Value = IID },
                        };
            DataSet ds = dbConnection.GetDataSetWithParameter("SELECT * FROM menus WHERE PARENT_MENU_ID =@PARENT_MENU_ID and menu_type=3  order by MENU_ID", sp1);
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    TreeNode child = new TreeNode();
                    child.Text = dr["TITLE"].ToString();
                    child.NavigateUrl = dr["NURL"].ToString();
                    string temp = dr["MENU_ID"].ToString();
                    child.Collapse();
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
        public void countmenu(TreeNode mnu, string usr)
        {
            foreach (TreeNode mnc in mnu.ChildNodes)
            {
                if (mnc.ChildNodes.Count > 0)
                {
                    countmenu(mnc, usr);
                }
                else
                {
                    if (mnc.Checked == true)
                    {
                        strnewrecord = "INSERT INTO accuserpermissions (user_id,child, parent, nurl,entry_user_id) VALUES (@user_id,@child,@parent,@nurl,@entry_user_id)";
                        SqlParameter[] sp3 =
                        {
                            new SqlParameter("@user_id", SqlDbType.NVarChar, 64) { Value = usr.ToString() },
                            new SqlParameter("@child", SqlDbType.NVarChar, 64) { Value = mnc.Text },
                            new SqlParameter("@parent", SqlDbType.NVarChar, 64) { Value = mnc.Parent.Text },
                            new SqlParameter("@nurl", SqlDbType.NVarChar, 64) { Value = mnc.NavigateUrl },
                            new SqlParameter("@entry_user_id", SqlDbType.BigInt) { Value = Request.Cookies["uid"].Value }
                        };
                        dbConnection.ExecuteQuery(strnewrecord, sp3);
                        if (mnc.Parent != null)
                        {
                            countprnt(mnc.Parent, usr);
                        }
                    }
                }
            }
        }
        public void countprnt(TreeNode mnu, string usr)
        {
            if (mnu.Parent != null)
            {
                strnewrecord = "";
                strnewrecord = "select * from accuserpermissions where user_id=@user_id and child=@child and parent=@parent";
                SqlParameter[] sp4 =
                        {
                            new SqlParameter("@user_id", SqlDbType.NVarChar, 64) { Value = usr.ToString() },
                            new SqlParameter("@child", SqlDbType.NVarChar, 64) { Value = mnu.Text },
                            new SqlParameter("@parent", SqlDbType.NVarChar, 64) { Value = mnu.Parent.Text }
                        };
                DataSet ds = dbConnection.GetDataSetWithParameter(strnewrecord, sp4);
                DataView dv = new DataView();
                dv.Table = ds.Tables[0];
                if (dv.Count == 0)
                {
                    strnewrecord = "INSERT INTO accuserpermissions (user_id,child, parent, nurl,entry_user_id) VALUES (@user_id,@child,@parent,@nurl,@entry_user_id)";
                    SqlParameter[] sp5 =
                    {
                            new SqlParameter("@user_id", SqlDbType.NVarChar, 64) { Value = usr.ToString() },
                            new SqlParameter("@child", SqlDbType.NVarChar, 64) { Value = mnu.Text },
                            new SqlParameter("@parent", SqlDbType.NVarChar, 64) { Value = mnu.Parent.Text },
                            new SqlParameter("@nurl", SqlDbType.NVarChar, 64) { Value = mnu.NavigateUrl },
                            new SqlParameter("@entry_user_id", SqlDbType.BigInt) { Value = Request.Cookies["uid"].Value }
                        };
                    dbConnection.ExecuteQuery(strnewrecord, sp5);
                }
                dv.Table.Clear();
                ds.Tables.Clear();
                countprnt(mnu.Parent, usr);
            }
            else
            {
                strnewrecord = "";
                strnewrecord = "select * from accuserpermissions where user_id=@user_id and child=@child and parent=@parent";
                SqlParameter[] sp6 =
                        {
                            new SqlParameter("@user_id", SqlDbType.NVarChar, 64) { Value = usr.ToString() },
                            new SqlParameter("@child", SqlDbType.NVarChar, 64) { Value = mnu.Text },
                            new SqlParameter("@parent", SqlDbType.NVarChar, 64) { Value = mnu.Text }
                        };
                DataSet ds = dbConnection.GetDataSetWithParameter(strnewrecord, sp6);
                DataView dv = new DataView();
                dv.Table = ds.Tables[0];
                if (dv.Count == 0)
                {
                    strnewrecord = "INSERT INTO accuserpermissions (user_id,child, parent, nurl,entry_user_id) VALUES (@user_id,@child,@parent,@nurl,@entry_user_id)";
                    SqlParameter[] sp7 =
                    {
                            new SqlParameter("@user_id", SqlDbType.NVarChar, 64) { Value = usr.ToString() },
                            new SqlParameter("@child", SqlDbType.NVarChar, 64) { Value = mnu.Text },
                            new SqlParameter("@parent", SqlDbType.NVarChar, 64) { Value = mnu.Text },
                            new SqlParameter("@nurl", SqlDbType.NVarChar, 64) { Value = mnu.NavigateUrl },
                            new SqlParameter("@entry_user_id", SqlDbType.BigInt) { Value = Request.Cookies["uid"].Value }
                        };
                    dbConnection.ExecuteQuery(strnewrecord, sp7);
                }
                dv.Table.Clear();
                ds.Tables.Clear();
                return;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int i;
            int check = 0;
            for (i = 0; i <= CheckBoxList1.Items.Count - 1; i++)
            {
                if (CheckBoxList1.Items[i].Selected == true)
                {
                    check = 1;
                    strnewrecord = "";
                    strnewrecord = "delete from accuserpermissions where user_id=@user_id";
                    SqlParameter[] sp8 =
                        {
                            new SqlParameter("@user_id", SqlDbType.NVarChar, 64) { Value = CheckBoxList1.Items[i].Value }
                        };
                    dbConnection.ExecuteQuery(strnewrecord, sp8);
                    foreach (TreeNode mnp in TreeView1.Nodes)
                    {
                        countmenu(mnp, CheckBoxList1.Items[i].Value);
                    }
                }
            }
            if (check > 0)
            {
                string alertScript = "alert('Data Submitted Successfully...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
                DropDownList1_SelectedIndexChanged(sender, e);
            }
            else
            {
                string alertScript = "alert('Please select atleast one checkbox...');";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
            }
        }
        public void countmenu1(TreeNode mnu)
        {

            foreach (TreeNode mnc in mnu.ChildNodes)
            {
                if (mnc.ChildNodes.Count > 0)
                {
                    countmenu1(mnc);
                }
                else if (CheckBox2.Checked == false)
                {
                    strnewrecord = "";
                    strnewrecord = "select * from accuserpermissions where user_id=@user_id and child=@child and parent=@parent";
                    SqlParameter[] sp9 =
                            {
                            new SqlParameter("@user_id", SqlDbType.NVarChar, 64) { Value = DropDownList1.SelectedItem.Value },
                            new SqlParameter("@child", SqlDbType.NVarChar, 64) { Value = mnc.Text },
                            new SqlParameter("@parent", SqlDbType.NVarChar, 64) { Value = mnc.Parent.Text }
                        };
                    DataSet ds = dbConnection.GetDataSetWithParameter(strnewrecord, sp9);
                    DataView dv = new DataView();
                    dv.Table = ds.Tables[0];
                    if (dv.Count > 0)
                    {
                        mnc.Checked = true;
                    }
                    else
                    {
                        mnc.Checked = false;
                    }

                    dv.Table.Clear();
                    ds.Tables.Clear();
                }
                else
                {
                    mnc.Checked = true;
                }
            }
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i;
            for (i = 0; i <= CheckBoxList1.Items.Count - 1; i++)
            {
                if (CheckBoxList1.Items[i].Value == DropDownList1.SelectedItem.Value)
                {
                    CheckBoxList1.Items[i].Selected = true;
                }
                else
                {
                    CheckBoxList1.Items[i].Selected = false;
                }
            }

            foreach (TreeNode mnp1 in TreeView1.Nodes)
            {
                countmenu1(mnp1);
            }
        }

        protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            int i;
            for (i = 0; i <= CheckBoxList1.Items.Count - 1; i++)
            {
                if (CheckBox1.Checked == true)
                {
                    CheckBoxList1.Items[i].Selected = true;
                }
                else
                {
                    if (CheckBoxList1.Items[i].Value == DropDownList1.SelectedItem.Value)
                    {
                        CheckBoxList1.Items[i].Selected = true;
                    }
                    else
                    {
                        CheckBoxList1.Items[i].Selected = false;
                    }
                }
            }
        }

        protected void CheckBox2_CheckedChanged(object sender, EventArgs e)
        {
            foreach (TreeNode mnp1 in TreeView1.Nodes)
            {
                countmenu1(mnp1);
            }
        }
    }
}