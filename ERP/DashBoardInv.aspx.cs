using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
    public partial class DashBoardInv : System.Web.UI.Page
    {
        DbConnection dbConnection = new DbConnection();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Button1.Visible == true)
            {
                Purchase();
                Sale();
                ShowData();
                Button1.Visible = false;
            }
        }
        private void Purchase()
        {
            Label1.Text = "Qty: " + dbConnection.GetColumnValWithoutParameter("select isnull(sum(quantity),0) as quantity from purchasedetails where convert(varchar,bill_date,103)=convert(varchar,getdate(),103) and transfer_id is null and salereturn_id is null", "quantity");
            string dailyBillAmount = dbConnection.GetColumnValWithoutParameter("select isnull(sum(bill_amount),0) as bill_amount from purchases where convert(varchar,bill_date,103)=convert(varchar,getdate(),103)", "bill_amount");

            double dailyBA = Convert.ToDouble(dailyBillAmount);
            Label2.Text = "Amt: " + dailyBA.ToString("N2", new CultureInfo("bn-BD"));

            Label3.Text = "Qty: " + dbConnection.GetColumnValWithoutParameter("select isnull(sum(quantity),0) as quantity from purchasedetails where year(bill_date)=year(getdate()) and month(bill_date)=month(getdate()) and transfer_id is null and salereturn_id is null", "quantity");
            string monthlyBillAmount = dbConnection.GetColumnValWithoutParameter("select isnull(sum(bill_amount),0) as bill_amount from purchases where year(bill_date)=year(getdate()) and month(bill_date)=month(getdate())", "bill_amount");

            double monthlyBA = Convert.ToDouble(monthlyBillAmount);
            Label4.Text = "Amt: " + monthlyBA.ToString("N2", new CultureInfo("bn-BD"));

            Label9.Text = "Qty: " + dbConnection.GetColumnValWithoutParameter("select isnull(sum(quantity),0) as quantity from purchasedetails where year(bill_date)=year(getdate()) and transfer_id is null and salereturn_id is null", "quantity");
            string yearllyBillAmount = dbConnection.GetColumnValWithoutParameter("select isnull(sum(bill_amount),0) as bill_amount from purchases where year(bill_date)=year(getdate())", "bill_amount");

            double yearlyBA = Convert.ToDouble(yearllyBillAmount);
            Label10.Text = "Amt: " + yearlyBA.ToString("N2", new CultureInfo("bn-BD"));
        }
        private void Sale()
        {
            Label5.Text = "Qty: " + dbConnection.GetColumnValWithoutParameter("select isnull(sum(quantity),0) as quantity from saledetails where convert(varchar,bill_date,103)=convert(varchar,getdate(),103) and transfer_id is null", "quantity");
            string dailyBillAmount = dbConnection.GetColumnValWithoutParameter("select isnull(sum(receive_amount),0) as bill_amount from sales where convert(varchar,bill_date,103)=convert(varchar,getdate(),103)", "bill_amount");

            double dailyBA = Convert.ToDouble(dailyBillAmount);
            Label6.Text = "Amt: " + dailyBA.ToString("N2", new CultureInfo("bn-BD"));

            Label7.Text = "Qty: " + dbConnection.GetColumnValWithoutParameter("select isnull(sum(quantity),0) as quantity from saledetails where year(bill_date)=year(getdate()) and month(bill_date)=month(getdate()) and transfer_id is null", "quantity");
            string monthlyBillAmount = dbConnection.GetColumnValWithoutParameter("select isnull(sum(receive_amount),0) as bill_amount from sales where year(bill_date)=year(getdate()) and month(bill_date)=month(getdate())", "bill_amount");

            double monthlyBA = Convert.ToDouble(monthlyBillAmount);
            Label8.Text = "Amt: " + monthlyBA.ToString("N2", new CultureInfo("bn-BD"));

            Label11.Text = "Qty: " + dbConnection.GetColumnValWithoutParameter("select isnull(sum(quantity),0) as quantity from saledetails where year(bill_date)=year(getdate()) and transfer_id is null", "quantity");
            string yearllyBillAmount = dbConnection.GetColumnValWithoutParameter("select isnull(sum(receive_amount),0) as bill_amount from sales where year(bill_date)=year(getdate())", "bill_amount");

            double yearlyBA = Convert.ToDouble(yearllyBillAmount);
            Label12.Text = "Amt: " + yearlyBA.ToString("N2", new CultureInfo("bn-BD"));
        }
        private void ShowData()
        {
            String myConnection = dbConnection.strconnection;
            SqlConnection con = new SqlConnection(myConnection);
            String query = "Select top 10 t2.part_no,isnull(sum(t1.quantity),0) as quantity from saledetails t1 join products t2 on t1.product_id=t2.id where year(t1.bill_date)=year(getdate()) and month(t1.bill_date)=month(getdate()) and transfer_id is null group by t2.part_no order by sum(t1.quantity) desc";
            SqlCommand cmd = new SqlCommand(query, con);
            DataTable tb = new DataTable();
            try
            {
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                tb.Load(dr, LoadOption.OverwriteChanges);
                con.Close();
            }
            catch { }

            if (tb.Rows.Count > 0)
            {
                String chart = "";
                // You can change your chart height by modify height value
                chart = "<canvas id=\"line-chart\" width =\"100%\" height=\"40\"></canvas>";
                chart += "<script>";
                chart += "new Chart(document.getElementById(\"line-chart\"), {type: 'bar', data:{labels:[";
                // more details in x-axis
                for (int i = 0; i < tb.Rows.Count; i++)
                    chart += "'" + tb.Rows[i]["part_no"].ToString() + "',";
                chart = chart.Substring(0, chart.Length - 1);

                chart += "],datasets: [{ data: [";

                // put data from database to chart
                String value = "";
                for (int i = 0; i < tb.Rows.Count; i++)
                    value += tb.Rows[i]["quantity"].ToString() + ",";
                value = value.Substring(0, value.Length - 1);

                chart += value;

                chart += "],label: \"Monthly Top 10 Product Sales\",borderColor: \"red\",backgroundColor:\"rgba(255, 99, 132, 0.2)\",stack: 'combined'}"; // Chart color
                chart += "]},options: { title: { display: true,text: 'Monthly Sales'}}"; // Chart title
                chart += "});";
                chart += "</script>";

                //Response.Write(chart);

                //String chart = "";
                //// You can change your chart height by modify height value
                //chart = "<canvas id=\"line-chart\" width =\"100%\" height=\"40\"></canvas>";
                //chart += "<script>";
                //chart += "new Chart(document.getElementById(\"line-chart\"), { type: 'line', data:{labels:[";

                //// more details in x-axis
                //for (int i = 0; i < tb.Rows.Count; i++)
                //    chart += "'" + tb.Rows[i]["code"].ToString() + "',";
                //chart = chart.Substring(0, chart.Length - 1);

                //chart += "],datasets: [{ data: [";

                //// put data from database to chart
                //String value = "";
                //for (int i = 0; i < tb.Rows.Count; i++)
                //    value += tb.Rows[i]["quantity"].ToString() + ",";
                //value = value.Substring(0, value.Length - 1);

                //chart += value;

                //chart += "],label: \"Air Temperature\",borderColor: \"#3e95cd\",fill: true}"; // Chart color
                //chart += "]},options: { title: { display: true,text: 'Air Temperature (oC)'}}"; // Chart title
                //chart += "});";
                //chart += "</script>";

                ltChart.Text = chart;
            }
        }
    }
}