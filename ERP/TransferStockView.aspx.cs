using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;
using ERP.App_Code;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class TransferStockView : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        int totalQuantity = 0;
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
                    if (Request.Cookies["utype"].Value == "Super Admin" || Request.Cookies["utype"].Value == "Admin")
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
        public void GetData()
        {
            TextBox1.Text = DateTime.Now.ToString("dd/MM/yyyy");
            TextBox2.Text = DateTime.Now.ToString("dd/MM/yyyy");

            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from branches where status=1"), DropDownList1, "name", "id");
        }
        //From Branch Change Event
        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            myBaseClass.PopulateDropDownList(dbConnection.GetDataSetWithoutParameter("select id,name from branches where status=1 and id<>'" + DropDownList1.SelectedValue + "'"), DropDownList2, "name", "id");
        }
        //Search Button
        protected void Button2_Click(object sender, EventArgs e)
        {
            GridView1.SelectedIndex = -1;
            if (DropDownList2.SelectedValue == "")
            {
                SqlParameter[] sp2 =
                    {
                        new SqlParameter("@challan_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@challan_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@from_branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                    };
                strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,(select t3.name from branches t3 where t3.id=t1.to_branch_id) as to_branch,convert(varchar,t1.challan_date,103) as challan_date,t1.folio_no,t1.quantity,t1.status from transfers t1 where t1.challan_date>=@challan_date1 and t1.challan_date<=@challan_date2 and t1.from_branch_id=@from_branch_id";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp2), GridView1);
            }
            else
            {
                SqlParameter[] sp22 =
                    {
                        new SqlParameter("@challan_date1", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox1.Text) },
                        new SqlParameter("@challan_date2", SqlDbType.Date) { Value = myBaseClass.getdate(TextBox2.Text) },
                        new SqlParameter("@from_branch_id", SqlDbType.BigInt) { Value = DropDownList1.SelectedValue },
                        new SqlParameter("@to_branch_id", SqlDbType.BigInt) { Value = DropDownList2.SelectedValue },
                    };
                strnewrecord = "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,(select t3.name from branches t3 where t3.id=t1.to_branch_id) as to_branch,convert(varchar,t1.challan_date,103) as challan_date,t1.folio_no,t1.quantity,t1.status from transfers t1 where t1.challan_date>=@challan_date1 and t1.challan_date<=@challan_date2 and t1.from_branch_id=@from_branch_id and t1.to_branch_id=@to_branch_id";
                myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp22), GridView1);
            }
        }
        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;
                totalQuantity = totalQuantity + int.Parse(e.Row.Cells[7].Text);
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[e.Row.Cells.Count - 1].Visible = false;

                e.Row.Cells[6].Text = "Total: ";
                e.Row.Cells[7].Text = totalQuantity.ToString("N0", new CultureInfo("bn-BD"));

                e.Row.Cells[6].CssClass = "text-right font-weight-bold";

                e.Row.Cells[7].CssClass = "text-right font-weight-bold";
            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["edit_transfer_stock_id"] = GridView1.SelectedRow.Cells[0].Text;
            var alertScript = "window.open('TransferStockEdit.aspx');";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
        }

        protected void GridView1_PreRender(object sender, EventArgs e)
        {
            GridView gv = (GridView)sender;
            if ((gv.ShowHeader == true && gv.Rows.Count > 0))
            {
                gv.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            if (gv.ShowFooter == true && gv.Rows.Count > 0)
            {
                gv.FooterRow.TableSection = TableRowSection.TableFooter;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Request.Cookies["utype"].Value == "Super Admin" || Request.Cookies["utype"].Value == "Admin")
            {
                GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;

                int count = 0;
                string strconnection = dbConnection.strconnection;
                SqlConnection myConnection = new SqlConnection(strconnection);
                SqlTransaction transaction;
                myConnection.Open();
                transaction = myConnection.BeginTransaction();

                try
                {
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "delete from transfers where id=@id";
                    SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@id", grdrow.Cells[0].Text);
                    myCommand.ExecuteNonQuery();

                    strnewrecord = "";
                    strnewrecord = strnewrecord + "delete from saledetails where transfer_id=@transfer_id";
                    myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@transfer_id", grdrow.Cells[0].Text);
                    myCommand.ExecuteNonQuery();

                    strnewrecord = "";
                    strnewrecord = strnewrecord + "delete from purchasedetails where transfer_id=@transfer_id";
                    myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
                    myCommand.Parameters.AddWithValue("@transfer_id", grdrow.Cells[0].Text);
                    myCommand.ExecuteNonQuery();

                    transaction.Commit();
                    myConnection.Close();

                    count = 1;
                }
                catch (SqlException sqlError)
                {
                    transaction.Rollback();
                    myConnection.Close();
                    string check = sqlError.Message;
                }
                if (count == 1)
                {
                    var alertScript = "alert('Delete Successfully...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                }
                else
                {
                    var alertScript = "alert('Error...');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
                }
                Button2_Click(sender, e);
            }
            else
            {
                var alertScript = "alert('You dont have permission!...');";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            Print(Convert.ToInt64(grdrow.Cells[0].Text));
        }

        protected void btnProductList_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            SqlParameter[] sp3 =
            {
                new SqlParameter("@transfer_id", SqlDbType.BigInt) { Value = grdrow.Cells[0].Text },
            };
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter("select ROW_NUMBER() over (order by t1.id) as 'Sl',concat(t3.name,' ## ',t2.name) as 'Product Info'," +
                "t1.quantity as 'Quantity'" +
                " from saledetails t1 join products t2 on t1.product_id=t2.id " +
                "join subcategories t3 on t2.category_id=t3.id where t1.transfer_id=@transfer_id", sp3), GridView2);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script type='text/javascript'>");
            sb.Append("$('#TransferProductModal').modal('show');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(Page, GetType(), "StatusModalScript", sb.ToString(), false);
        }
        public void Print(long transferId)
        {
            DataTable dtZahid = dbConnection.GetDataTableWithoutParameter("select name,address,contact_no,vat_reg_no,license_no,website from companysetup");

            DataTable transferTable = dbConnection.GetDataTableWithoutParameter("select t1.id,convert(varchar,t1.challan_date,103) as challan_date,t1.folio_no,(select t2.name from branches t2 where t2.id=t1.from_branch_id) as from_branch,(select t3.name from branches t3 where t3.id=t1.to_branch_id) as to_branch from transfers t1 where t1.id='" + transferId + "'");

            strnewrecord = "";
            strnewrecord = "select concat(t3.name,' - ',t2.name) as char2,t1.quantity as num1 from saledetails t1 join products t2 on t1.product_id=t2.id join subcategories t3 on t2.category_id=t3.id where t1.transfer_id='" + transferId + "'";

            DataTable dt = dbConnection.GetDataTableWithoutParameter(strnewrecord);

            ReportDocument crystalReport1 = new ReportDocument();

            crystalReport1.Load(Server.MapPath("~/CrystalReports/TransferStockChallan.rpt"));
            crystalReport1.DataDefinition.FormulaFields["CompanyName"].Text = "'" + dtZahid.Rows[0]["name"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Address"].Text = "'" + dtZahid.Rows[0]["address"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Info1"].Text = "'Phone No. : " + dtZahid.Rows[0]["contact_no"].ToString() + " Vat Reg. No. : " + dtZahid.Rows[0]["vat_reg_no"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Info2"].Text = "'TIN No. : " + dtZahid.Rows[0]["license_no"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Info3"].Text = "'Website : " + dtZahid.Rows[0]["website"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["Info4"].Text = "'Stock Transfer'";

            crystalReport1.DataDefinition.FormulaFields["ChallanNo"].Text = "'Challan No. : " + transferTable.Rows[0]["id"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["ChallanDate"].Text = "'Challan Date : " + transferTable.Rows[0]["challan_date"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["FolioNo"].Text = "'Folio No. : " + transferTable.Rows[0]["folio_no"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["FromBranch"].Text = "'From Branch : " + transferTable.Rows[0]["from_branch"].ToString() + "'";
            crystalReport1.DataDefinition.FormulaFields["ToBranch"].Text = "'To Branch : " + transferTable.Rows[0]["to_branch"].ToString() + "'";

            crystalReport1.SetDataSource(dt);

            try
            {
                string exportPath = "D:\\Transfer.pdf";
                crystalReport1.ExportToDisk(ExportFormatType.PortableDocFormat, exportPath);
                Response.Write("<script>");
                Response.Write("window.open('ViewPDF.aspx?reportFile=" + Server.UrlEncode(exportPath) + "','_blank')");
                Response.Write("<" + "/script>");
            }

            catch (Exception ex)
            {
                Response.Write(ex.Message.ToString());
            }
        }
    }
}