using DAL;
using ERP.App_Code;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class PrintBarCode : System.Web.UI.Page
    {
        string strnewrecord = "";
        DbConnection dbConnection = new DbConnection();
        BaseClass myBaseClass = new BaseClass();
        SqlConnection con;
        SqlCommand com,com1;
        SqlDataAdapter sda,sda1;
        DataSet dataSet = new DataSet();
        DataSet dataSet1 = new DataSet();
        DataView dv1 = new DataView();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Button1.Visible)
            {
                Button1.Visible = false;
                if (Request.Cookies["uid"] == null)
                {
                    Response.Redirect("login.aspx");
                }
                else if (Session["barcode_purchasedetails_id"] == null)
                {
                    Response.Redirect("PurchaseBillView.aspx");
                }
                else
                {
                    TextBox1.Text = Session["barcode_purchasedetails_id"].ToString();
                    TextBox2.Text = Session["barcode_quantity"].ToString();
                    con = new SqlConnection(dbConnection.strconnection);
                    con.Open();
                    for (int i = 0; i < int.Parse(TextBox2.Text); i++)
                    {
                        strnewrecord = "select t3.p_inv_no,t2.part_no,t2.part_name,t2.rack_level,cast(t1.cost_price as decimal(16,2)) as cost_price,cast(t1.sailing_price as decimal(16,2)) as sailing_price,cast(t1.mrp as decimal(16,2)) as mrp from purchasedetails t1 join products t2 on t1.product_id=t2.id join purchases t3 on t1.purchase_id=t3.id where t1.id='" + TextBox1.Text + "'";
                        com = new SqlCommand(strnewrecord, con);
                        sda = new SqlDataAdapter(com);
                        sda.Fill(dataSet, "snm");
                    }
                    DataList1.DataSource = dataSet.Tables[0];
                    DataList1.DataBind();
                    dataSet.Tables.Clear();
                    con.Close();
                }
            }
        }

        protected void DataList1_ItemDataBound(object sender, DataListItemEventArgs e)
        {
            //Image img = (Image) e.Item.FindControl("Image3");
            //img.ImageUrl = "IDAutomationStreamingLinear.aspx?bacode=" + TextBox1.Text + "&CODE_TYPE=" + 50;

            Literal lit3 = (Literal)e.Item.FindControl("Literal3");
            if (TextBox1.Text.Length == 1)
            {
                lit3.Text = "*0000" + TextBox1.Text + "*";
            }
            else if (TextBox1.Text.Length == 2)
            {
                lit3.Text = "*000" + TextBox1.Text + "*";
            }
            else if (TextBox1.Text.Length == 3)
            {
                lit3.Text = "*00" + TextBox1.Text + "*";
            }
            else if (TextBox1.Text.Length == 4)
            {
                lit3.Text = "*0" + TextBox1.Text + "*";
            }
            else
            {
                lit3.Text = "*" + TextBox1.Text + "*";
            }

            Label lab4 = (Label)e.Item.FindControl("Label4");
            char[] CP = lab4.Text.ToArray();

            string costPrice = "";
            for (int i = 0; i < CP.Length; i++)
            {
                strnewrecord = "select alp from pricemap where [val]='" + CP[i] + "'";
                com1 = new SqlCommand(strnewrecord, con);
                sda1 = new SqlDataAdapter(com1);
                sda1.Fill(dataSet1, "snm");
                dv1.Table = dataSet1.Tables[0];
                if (dv1.Count > 0)
                {
                    costPrice = costPrice + dv1[0][0].ToString();
                }
                dv1.Table.Clear();
                dataSet1.Tables.Clear();
            }
            lab4.Text = costPrice;

            Label lab13 = (Label)e.Item.FindControl("Label13");
            char[] SP = lab13.Text.ToArray();

            string MRP = "";
            for (int i = 0; i < CP.Length; i++)
            {
                strnewrecord = "select alp from pricemap where [val]='" + SP[i] + "'";
                com1 = new SqlCommand(strnewrecord, con);
                sda1 = new SqlDataAdapter(com1);
                sda1.Fill(dataSet1, "snm");
                dv1.Table = dataSet1.Tables[0];
                if (dv1.Count > 0)
                {
                    MRP = MRP + dv1[0][0].ToString();
                }
                dv1.Table.Clear();
                dataSet1.Tables.Clear();
            }
            lab13.Text = MRP;

            Literal lt2 = (Literal)e.Item.FindControl("Literal2");
            Literal lt4 = (Literal)e.Item.FindControl("Literal4");

            if ((e.Item.ItemIndex + 1) % 2 == 1 && e.Item.ItemIndex>0)
            {
                lt2.Text = "<p style='page-break-after:always;'><p><div align='center' style=' width:4.75cm; border: 0px solid #000000; overflow: hidden;  left:0; top:0; font-size: xx-small; font-weight: normal; padding-left:19pt; padding-top:4pt;  '><table  style='border: 1px solid #000000; font-size: xx-small; font-weight: normal; width:95%; ' cellpadding='1' cellspacing='0'>";
                lt4.Text = "</table></div>";
            }
            else
            {
                if ((e.Item.ItemIndex + 1) % 2 == 1)
                {
                    lt2.Text = "<div align='center' style=' padding-left:19pt;  padding-top:4pt; width:4.75cm; border: 0px solid #000000;  left:0; top:0;overflow: hidden;  font-size: xx-small; font-weight: normal; '><table   style='border: 1px solid #000000;  font-size: xx-small; font-weight: normal; width:95%;  ' cellpadding='1' cellspacing='0'>";
                }
                if ((e.Item.ItemIndex + 1) % 2 == 0)
                {
                    if (e.Item.ItemIndex > 1)
                    {
                        lt2.Text = "<p style='page-break-after:always;'><p><div align='center' style='padding-left:19pt;  padding-top:4pt; width:4.75cm;  border: 0px solid #000000; overflow: hidden;  left:0; top:0; font-size: xx-small; font-weight: normal;  '><table  style='border: 1px solid #000000; font-size: xx-small; font-weight: normal; width:95%;   ' cellpadding='1' cellspacing='0'>";
                    }
                    else
                    {
                        lt2.Text = "<div align='center' style='padding-left:19pt;  padding-top:4pt; width:4.75cm; border: 0px solid #000000; left:0; top:0; overflow: hidden;  font-size: xx-small; font-weight: normal;'><table  style='border: 1px solid #000000; font-size: xx-small; font-weight: normal; width:95%;   ' cellpadding='1' cellspacing='0'>";
                    }
                }
                lt4.Text = "</table></div>";
            }
        }
    }
}