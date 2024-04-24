using DAL;
using ERP.App_Code;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class MasterPage : System.Web.UI.MasterPage
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        JQueryUtils JQueryUtils = new JQueryUtils();
        protected void Page_Load(object sender, EventArgs e)
        {
            JQueryUtils.RegisterTextBoxForDatePicker(Page);
            if (Button1.Visible == true)
            {
                //int count = 0;
                //string path = HttpContext.Current.Request.Url.AbsolutePath;
                //var lastPart = path.Split('/').Last();
                //SqlParameter[] zsp =
                //{
                //    new SqlParameter("nurl", SqlDbType.NVarChar,128) {Value= "~/" + lastPart}
                //};
                //string title = dbConnection.GetColumnVal("select title from menus where nurl=@nurl", "title", zsp);
                //if (Session["URL"] == null)
                //{
                //    if (lastPart == "DashBoard.aspx")
                //    {
                //        Session["URL"] = null;
                //    }
                //    else
                //    {
                //        Session["URL"] = lastPart;
                //        Literal1.Text = "<a href='" + lastPart + "' class='btn btn-primary'>" + title + "  </a> ";
                //    }

                //}
                //else
                //{
                //    string[] url = Session["URL"].ToString().Split(',');
                //    if (url.Length == 1)
                //    {
                //        if (url[0].ToString() == lastPart)
                //        {
                //            Session["URL"] = Session["URL"];
                //            SqlParameter[] zsp1 =
                //            {
                //                new SqlParameter("nurl", SqlDbType.NVarChar,128) {Value= "~/" + url[0].ToString()}
                //            };
                //            string title1 = dbConnection.GetColumnVal("select title from menus where nurl=@nurl", "title", zsp1);
                //            Literal1.Text = "<a href='" + url[0].ToString() + "' class='btn btn-primary'>" + title1 + "</a> ";
                //        }
                //        else
                //        {
                //            if (lastPart == "DashBoard.aspx")
                //            {
                //                Session["URL"] = null;
                //            }
                //            else
                //            {
                //                Session["URL"] = Session["URL"] + "," + lastPart;
                //                SqlParameter[] zsp1 =
                //                {
                //                    new SqlParameter("nurl", SqlDbType.NVarChar,128) {Value= "~/" + url[0].ToString()}
                //                };
                //                string title1 = dbConnection.GetColumnVal("select title from menus where nurl=@nurl", "title", zsp1);
                //                if (url[0].ToString() == lastPart)
                //                {
                //                    Literal1.Text = "<a href='" + url[0].ToString() + "' class='btn btn-primary'>" + title1 + "</a> " + "<a href='" + lastPart + "'  class='btn btn-danger'>" + title + "  </a> ";
                //                }
                //                else
                //                {
                //                    Literal1.Text = "<a href='" + url[0].ToString() + "' class='btn btn-danger'>" + title1 + "</a> " + "<a href='" + lastPart + "'  class='btn btn-primary'>" + title + "  </a> ";
                //                }
                //            }
                //        }
                //    }
                //    else
                //    {
                //        string test = "";
                //        Session["URL"] = url[0].ToString();
                //        for (int i = 0; i < url.Length; i++)
                //        {
                //            if (i == url.Length - 1)
                //            {
                //            }
                //            else
                //            {
                //                Session["URL"] = Session["URL"] + "," + url[i + 1].ToString();
                //            }
                //            SqlParameter[] zsp1 =
                //            {
                //                new SqlParameter("nurl", SqlDbType.NVarChar,128) {Value= "~/" + url[i].ToString()}
                //            };
                //            string title1 = dbConnection.GetColumnVal("select title from menus where nurl=@nurl", "title", zsp1);
                //            if (url[i].ToString() == lastPart)
                //            {
                //                count = 1;
                //                test = test + "<a href='" + url[i].ToString() + "'  class='btn btn-primary'>" + title1 + " </a> ";
                //            }
                //            else
                //            {
                //                test = test + "<a href='" + url[i].ToString() + "'  class='btn btn-danger'>" + title1 + " </a> ";
                //            }
                //        }
                //        if (count == 1)
                //        {
                //            Session["URL"] = Session["URL"];
                //            Literal1.Text = test;
                //        }
                //        else
                //        {
                //            if (lastPart == "DashBoard.aspx")
                //            {
                //                Session["URL"] = null;
                //            }
                //            else
                //            {
                //                Session["URL"] = Session["URL"] + "," + lastPart;
                //                Literal1.Text = test + "<a href='" + lastPart + "'  class='btn btn-primary'>" + title + "  </a> ";
                //            }
                //        }
                //    }
                //}

                if (Request.Cookies["uid"] == null)
                {
                    Response.Redirect("Login.aspx");
                }
                else
                {

                    Label2.Text = Request.Cookies["uusername"].Value;
                    Label6.Text = Request.Cookies["uname"].Value;
                    Label4.Text = Request.Cookies["utype"].Value;


                    if (Request.Cookies["utype"].Value == "Super Admin")
                    {
                        Menu1.Visible = true;
                        DataTable dt1 = GetDataOperation();
                        PopulateMenuOperation(dt1);
                        if (dt1.Rows.Count > 0)
                        {
                            operationhide.Visible = true;
                        }
                        else
                        {
                            operationhide.Visible = false;
                        }

                        DataTable dt2 = GetDataInventory();
                        PopulateMenuInventory(dt2);
                        DataTable dt3 = GetDataAccounts();
                        PopulateMenuAccounts(dt3);
                        Menu2.Visible = false;
                        Menu4.Visible = false;
                        Menu6.Visible = false;
                        Label8.Text = "Head Office";
                    }
                    else
                    {
                        Load_tree_Operation();
                        if (Menu2.Items.Count > 0)
                        {
                            Menu1.Visible = false;
                            Menu2.Visible = true;
                            operationhide.Visible = true;
                        }
                        else
                        {
                            Menu1.Visible = false;
                            Menu2.Visible = false;
                            operationhide.Visible = false;
                        }

                        Load_tree_Inventory();

                        if (Menu4.Items.Count > 0)
                        {
                            Menu3.Visible = false;
                            Menu4.Visible = true;
                            inventoryhide.Visible = true;
                        }
                        else
                        {
                            Menu3.Visible = false;
                            Menu4.Visible = false;
                            inventoryhide.Visible = false;
                        }

                        Load_tree_Account();

                        if (Menu6.Items.Count > 0)
                        {
                            Menu5.Visible = false;
                            Menu6.Visible = true;
                            accounthide.Visible = true;
                        }
                        else
                        {
                            Menu5.Visible = false;
                            Menu6.Visible = false;
                            accounthide.Visible = false;
                        }

                        SqlParameter[] sp =
                        {
                            new SqlParameter("@id", SqlDbType.BigInt) {Value = Request.Cookies["uid"].Value},
                        };
                        strnewrecord = "";
                        strnewrecord = "select t1.name from branches t1 join users t2 on t1.id=t2.branch_id  where t2.id=@id";
                        Label8.Text = dbConnection.GetColumnVal(strnewrecord, "name", sp);
                    }
                }
                Button1.Visible = false;
            }
        }

        private DataTable GetDataOperation()
        {
            string query = "SELECT MENU_ID, PARENT_MENU_ID, TITLE, DESCRIPTION, NURL FROM menus where menu_type=1 order by MENU_ID";
            DataTable dt = dbConnection.GetDataTableWithoutParameter(query);
            return dt;
        }
        private void PopulateMenuOperation(DataTable dt)
        {
            string currentPage = Path.GetFileName(Request.Url.AbsolutePath);
            DataView view = new DataView(dt)
            {
                RowFilter = "PARENT_MENU_ID=0"
            };
            foreach (DataRowView row in view)
            {
                MenuItem menuItem = new MenuItem
                {
                    Value = row["MENU_ID"].ToString(),
                    Text = row["TITLE"].ToString(),
                    NavigateUrl = row["NURL"].ToString(),
                    Selected = row["NURL"].ToString().EndsWith(currentPage, StringComparison.CurrentCultureIgnoreCase)
                };
                Menu1.Items.Add(menuItem);
                AddChildItemsOperation(dt, menuItem);
            }
        }

        private void AddChildItemsOperation(DataTable table, MenuItem menuItem)
        {
            DataView viewItem = new DataView(table)
            {
                RowFilter = "PARENT_MENU_ID=" + menuItem.Value
            };
            foreach (DataRowView childView in viewItem)
            {
                MenuItem childmenuItem = new MenuItem
                {
                    Value = childView["MENU_ID"].ToString(),
                    Text = " " + childView["TITLE"].ToString(),
                    NavigateUrl = childView["NURL"].ToString(),
                    ImageUrl = "~/Images/arrow2.png"
                };
                menuItem.ChildItems.Add(childmenuItem);
                AddChildItemsOperation(table, childmenuItem);
            }
        }
        public void Load_tree_Operation()
        {
            strnewrecord = "";
            strnewrecord = "select parent,nurl,id from opuserpermissions where user_id=@user_id and child=parent order by id";
            SqlParameter[] sp1 =
                {
                    new SqlParameter("@user_id", SqlDbType.NVarChar, 64) {Value = Request.Cookies["uid"].Value},
                };
            DataSet PrSet = dbConnection.GetDataSetWithParameter(strnewrecord, sp1);

            foreach (DataRow dr in PrSet.Tables[0].Rows)
            {
                MenuItem mnParent = new MenuItem();
                mnParent.Text = dr["PARENT"].ToString();

                string mnvalue;
                mnvalue = dr["PARENT"].ToString();
                mnParent.Value = mnvalue;
                mnParent.NavigateUrl = dr["NURL"].ToString();

                for (var i = 0; i <= Menu1.Items.Count - 1; i++)
                {
                    if (Menu1.Items[i].Value == mnParent.Value)
                        mnParent.ImageUrl = Menu1.Items[i].ImageUrl;
                }

                Menu2.Items.Add(mnParent);
                mnFillChildOperation(mnParent, mnvalue);
            }
        }
        public int mnFillChildOperation(MenuItem parent, string IID)
        {
            strnewrecord = "";
            strnewrecord = "select child, nurl,id from opuserpermissions where parent=@parent and user_id=@user_id and child<>parent order by id";
            SqlParameter[] sp2 =
                {
                    new SqlParameter("@parent", SqlDbType.NVarChar, 64) {Value = IID},
                    new SqlParameter("@user_id", SqlDbType.NVarChar, 64) {Value = Request.Cookies["uid"].Value},
                };
            DataSet ds = dbConnection.GetDataSetWithParameter(strnewrecord, sp2);

            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    MenuItem CHILD = new MenuItem();
                    CHILD.Text = " " + dr["CHILD"].ToString().Trim();
                    string mnvalue;
                    mnvalue = dr["CHILD"].ToString().Trim();
                    CHILD.Value = mnvalue;
                    CHILD.NavigateUrl = dr["NURL"].ToString().Trim();
                    CHILD.ImageUrl = "~/Images/arrow2.png";
                    mnFillChildOperation(CHILD, mnvalue);
                    parent.ChildItems.Add(CHILD);
                }

                return 0;
            }
            else
                return 0;
        }
        //Inventory Section
        private DataTable GetDataInventory()
        {
            string query = "SELECT MENU_ID, PARENT_MENU_ID, TITLE, DESCRIPTION, NURL FROM menus where menu_type=2 order by MENU_ID";
            DataTable dt = dbConnection.GetDataTableWithoutParameter(query);
            return dt;
        }
        private void PopulateMenuInventory(DataTable dt)
        {
            string currentPage = Path.GetFileName(Request.Url.AbsolutePath);
            DataView view = new DataView(dt)
            {
                RowFilter = "PARENT_MENU_ID=0"
            };
            foreach (DataRowView row in view)
            {
                MenuItem menuItem = new MenuItem
                {
                    Value = row["MENU_ID"].ToString(),
                    Text = row["TITLE"].ToString(),
                    NavigateUrl = row["NURL"].ToString(),
                    Selected = row["NURL"].ToString().EndsWith(currentPage, StringComparison.CurrentCultureIgnoreCase)
                };
                Menu3.Items.Add(menuItem);
                AddChildItemsInventory(dt, menuItem);
            }
        }

        private void AddChildItemsInventory(DataTable table, MenuItem menuItem)
        {
            DataView viewItem = new DataView(table)
            {
                RowFilter = "PARENT_MENU_ID=" + menuItem.Value
            };
            foreach (DataRowView childView in viewItem)
            {
                MenuItem childmenuItem = new MenuItem
                {
                    Value = childView["MENU_ID"].ToString(),
                    Text = " " + childView["TITLE"].ToString(),
                    NavigateUrl = childView["NURL"].ToString(),
                    ImageUrl = "~/Images/arrow2.png"
                };
                menuItem.ChildItems.Add(childmenuItem);
                AddChildItemsInventory(table, childmenuItem);
            }
        }
        public void Load_tree_Inventory()
        {
            strnewrecord = "";
            strnewrecord = "select parent,nurl,id from userpermissions where user_id=@user_id and child=parent order by id";
            SqlParameter[] sp3 =
                {
                    new SqlParameter("@user_id", SqlDbType.NVarChar, 64) {Value = Request.Cookies["uid"].Value},
                };
            DataSet PrSet = dbConnection.GetDataSetWithParameter(strnewrecord, sp3);

            foreach (DataRow dr in PrSet.Tables[0].Rows)
            {
                MenuItem mnParent = new MenuItem();
                mnParent.Text = dr["PARENT"].ToString();

                string mnvalue;
                mnvalue = dr["PARENT"].ToString();
                mnParent.Value = mnvalue;
                mnParent.NavigateUrl = dr["NURL"].ToString();

                for (var i = 0; i <= Menu1.Items.Count - 1; i++)
                {
                    if (Menu1.Items[i].Value == mnParent.Value)
                        mnParent.ImageUrl = Menu1.Items[i].ImageUrl;
                }

                Menu4.Items.Add(mnParent);
                mnFillChild_Inventory(mnParent, mnvalue);
            }
        }
        public int mnFillChild_Inventory(MenuItem parent, string IID)
        {
            strnewrecord = "";
            strnewrecord = "select child, nurl,id from userpermissions where parent=@parent and user_id=@user_id and child<>parent order by id";
            SqlParameter[] sp4 =
                {
                    new SqlParameter("@parent", SqlDbType.NVarChar, 64) {Value = IID},
                    new SqlParameter("@user_id", SqlDbType.NVarChar, 64) {Value = Request.Cookies["uid"].Value},
                };
            DataSet ds = dbConnection.GetDataSetWithParameter(strnewrecord, sp4);

            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    MenuItem CHILD = new MenuItem();
                    CHILD.Text = " " + dr["CHILD"].ToString().Trim();
                    string mnvalue;
                    mnvalue = dr["CHILD"].ToString().Trim();
                    CHILD.Value = mnvalue;
                    CHILD.NavigateUrl = dr["NURL"].ToString().Trim();
                    CHILD.ImageUrl = "~/Images/arrow2.png";
                    mnFillChild_Inventory(CHILD, mnvalue);
                    parent.ChildItems.Add(CHILD);
                }

                return 0;
            }
            else
                return 0;
        }
        //Accounts Section
        private DataTable GetDataAccounts()
        {
            string query = "SELECT MENU_ID, PARENT_MENU_ID, TITLE, DESCRIPTION, NURL FROM menus where menu_type=3 order by MENU_ID";
            DataTable dt = dbConnection.GetDataTableWithoutParameter(query);
            return dt;
        }
        private void PopulateMenuAccounts(DataTable dt)
        {
            string currentPage = Path.GetFileName(Request.Url.AbsolutePath);
            DataView view = new DataView(dt)
            {
                RowFilter = "PARENT_MENU_ID=0"
            };
            foreach (DataRowView row in view)
            {
                MenuItem menuItem = new MenuItem
                {
                    Value = row["MENU_ID"].ToString(),
                    Text = row["TITLE"].ToString(),
                    NavigateUrl = row["NURL"].ToString(),
                    Selected = row["NURL"].ToString().EndsWith(currentPage, StringComparison.CurrentCultureIgnoreCase)
                };
                Menu5.Items.Add(menuItem);
                AddChildItemsAccounts(dt, menuItem);
            }
        }

        private void AddChildItemsAccounts(DataTable table, MenuItem menuItem)
        {
            DataView viewItem = new DataView(table)
            {
                RowFilter = "PARENT_MENU_ID=" + menuItem.Value
            };
            foreach (DataRowView childView in viewItem)
            {
                MenuItem childmenuItem = new MenuItem
                {
                    Value = childView["MENU_ID"].ToString(),
                    Text = " " + childView["TITLE"].ToString(),
                    NavigateUrl = childView["NURL"].ToString(),
                    ImageUrl = "~/Images/arrow2.png"
                };
                menuItem.ChildItems.Add(childmenuItem);
                AddChildItemsAccounts(table, childmenuItem);
            }
        }
        public void Load_tree_Account()
        {
            strnewrecord = "";
            strnewrecord = "select parent,nurl,id from accuserpermissions where user_id=@user_id and child=parent order by id";
            SqlParameter[] sp3 =
                {
                    new SqlParameter("@user_id", SqlDbType.NVarChar, 64) {Value = Request.Cookies["uid"].Value},
                };
            DataSet PrSet = dbConnection.GetDataSetWithParameter(strnewrecord, sp3);

            foreach (DataRow dr in PrSet.Tables[0].Rows)
            {
                MenuItem mnParent = new MenuItem();
                mnParent.Text = dr["PARENT"].ToString();

                string mnvalue;
                mnvalue = dr["PARENT"].ToString();
                mnParent.Value = mnvalue;
                mnParent.NavigateUrl = dr["NURL"].ToString();

                for (var i = 0; i <= Menu1.Items.Count - 1; i++)
                {
                    if (Menu1.Items[i].Value == mnParent.Value)
                        mnParent.ImageUrl = Menu1.Items[i].ImageUrl;
                }

                Menu6.Items.Add(mnParent);
                mnFillChild_Account(mnParent, mnvalue);
            }
        }
        public int mnFillChild_Account(MenuItem parent, string IID)
        {
            strnewrecord = "";
            strnewrecord = "select child, nurl,id from accuserpermissions where parent=@parent and user_id=@user_id and child<>parent order by id";
            SqlParameter[] sp4 =
                {
                    new SqlParameter("@parent", SqlDbType.NVarChar, 64) {Value = IID},
                    new SqlParameter("@user_id", SqlDbType.NVarChar, 64) {Value = Request.Cookies["uid"].Value},
                };
            DataSet ds = dbConnection.GetDataSetWithParameter(strnewrecord, sp4);

            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    MenuItem CHILD = new MenuItem();
                    CHILD.Text = " " + dr["CHILD"].ToString().Trim();
                    string mnvalue;
                    mnvalue = dr["CHILD"].ToString().Trim();
                    CHILD.Value = mnvalue;
                    CHILD.NavigateUrl = dr["NURL"].ToString().Trim();
                    CHILD.ImageUrl = "~/Images/arrow2.png";
                    mnFillChild_Account(CHILD, mnvalue);
                    parent.ChildItems.Add(CHILD);
                }

                return 0;
            }
            else
                return 0;
        }
        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Response.Redirect("ChangePassword.aspx");
        }
    }
}