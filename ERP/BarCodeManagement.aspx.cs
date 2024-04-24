using DAL;
using ERP.App_Code;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class BarCodeManagement : System.Web.UI.Page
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
                else if (Session["barcode_purchases_id"] == null)
                {
                    Response.Redirect("PurchaseBillView.aspx");
                }
                else
                {
                    strnewrecord = "";
                    strnewrecord = strnewrecord + "select t1.id,ROW_NUMBER() over (order by t1.id) as sl,t2.part_no,t2.part_name,t1.quantity,cast(t1.cost_price as decimal(16,2)) as cost_price,cast(t1.sailing_price as decimal(16,2)) as sailing_price,cast(t1.mrp as decimal(16,2)) as mrp from purchasedetails t1 join products t2 on t1.product_id=t2.id where t1.purchase_id='" + Session["barcode_purchases_id"].ToString() + "'";
                    myBaseClass.PopulateGrid(dbConnection.GetDataSetWithoutParameter(strnewrecord),GridView1);
                }
            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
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

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["barcode_purchasedetails_id"] = GridView1.SelectedRow.Cells[0].Text;
            Session["barcode_quantity"] = GridView1.SelectedRow.Cells[4].Text;
            var alertScript = "window.open('PrintBarCode.aspx');";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Key", alertScript, true);
        }
    }
}