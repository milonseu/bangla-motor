using DAL;
using ERP.App_Code;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection.Emit;
using System.Security.AccessControl;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERP
{
	public partial class ReturnStockIn : System.Web.UI.Page
	{
		string strnewrecord = "";
		DbConnection dbConnection = new DbConnection();
		BaseClass myBaseClass = new BaseClass();
		protected void Page_Load(object sender, EventArgs e)
		{
			if (Button1.Visible)
			{
				Button1.Visible = false;
				TextBox5.Text = DateTime.Now.ToString("dd/MM/yyyy");
				if (Request.Cookies["uid"] == null)
				{
					Response.Redirect("login.aspx");
				}
				else
				{
					if (Request.Cookies["utype"].Value == "Super Admin")
					{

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

						}
						else
						{
							ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('You need to check your mental condition...'); window.location='http://" + Request.Url.Authority + Request.ApplicationPath + "/DashBoard.aspx';", true);
						}
					}
				}
			}
		}
		//Submit Button


		//protected void Button2_Click(object sender, EventArgs e)
		//{
		//	SqlParameter[] spb2_1 =
		//		{
		//			new SqlParameter("@s_inv_no", SqlDbType.BigInt) { Value = TextBox1.Text },
		//		};
		//	strnewrecord = "";
		//	strnewrecord = "select id from sales where s_inv_no=@s_inv_no";
		//	string sale_id = dbConnection.GetColumnVal(strnewrecord, "id", spb2_1);
		//	if (sale_id == "")
		//	{
		//		string alertScript = "alert('Invalid invoice number!...');";
		//		ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
		//		return;
		//	}

		//	SqlParameter[] spb2_2 =
		//		{
		//			new SqlParameter("@PART_NO", SqlDbType.NVarChar, 20) { Value = TextBox2.Text },
		//		};
		//	strnewrecord = "";
		//	strnewrecord = "select id from products where PART_NO=@PART_NO";
		//	string product_id = dbConnection.GetColumnVal(strnewrecord, "id", spb2_2);
		//	if (product_id == "")
		//	{
		//		string alertScript = "alert('Invalid product code!...');";
		//		ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
		//		return;
		//	}

		//	SqlParameter[] spb2_3 =
		//		{
		//			new SqlParameter("@sale_id", SqlDbType.BigInt) { Value = sale_id },
		//			new SqlParameter("@product_id", SqlDbType.BigInt) { Value = product_id },
		//		};
		//	strnewrecord = "";
		//	strnewrecord = "select sale_id,branch_id,customer_id,product_id,sum(quantity) as quantity,rate from saledetails where sale_id=@sale_id and product_id=@product_id group by sale_id,branch_id,customer_id,product_id,rate";
		//	DataTable dt = dbConnection.GetDataTableWithParameter(strnewrecord, spb2_3);
		//	if (dt.Rows.Count > 0)
		//	{
		//		if (int.Parse(TextBox3.Text) <= int.Parse(dt.Rows[0]["quantity"].ToString()))
		//		{
		//			int count = 0;
		//			long returnId = 0;
		//			string strconnection = dbConnection.strconnection;
		//			SqlConnection myConnection = new SqlConnection(strconnection);
		//			SqlTransaction transaction;
		//			myConnection.Open();
		//			transaction = myConnection.BeginTransaction();
		//			try
		//			{
		//				strnewrecord = "";
		//				strnewrecord = @"insert into salereturns (branch_id,sale_id,s_inv_no,product_id,product_code,quantity,rate,mobile_no,customer_id,return_date,user_id) 
		//                              values (@branch_id,@sale_id,@s_inv_no,@product_id,@product_code,@quantity,@rate,@mobile_no,@customer_id,@return_date,@user_id);SELECT CAST(scope_identity() AS bigint)";
		//				SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
		//				myCommand.Parameters.AddWithValue("@branch_id", dt.Rows[0]["branch_id"].ToString());
		//				myCommand.Parameters.AddWithValue("@sale_id", dt.Rows[0]["sale_id"].ToString());
		//				myCommand.Parameters.AddWithValue("@s_inv_no", TextBox1.Text);
		//				myCommand.Parameters.AddWithValue("@product_id", dt.Rows[0]["product_id"].ToString());
		//				myCommand.Parameters.AddWithValue("@product_code", TextBox2.Text.ToUpper());
		//				myCommand.Parameters.AddWithValue("@quantity", TextBox3.Text);
		//				myCommand.Parameters.AddWithValue("@rate", dt.Rows[0]["rate"].ToString());
		//				myCommand.Parameters.AddWithValue("@mobile_no", TextBox4.Text);
		//				myCommand.Parameters.AddWithValue("@customer_id", dt.Rows[0]["customer_id"].ToString());
		//				myCommand.Parameters.AddWithValue("@return_date", myBaseClass.getdate(TextBox5.Text));
		//				myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
		//				returnId = (long)myCommand.ExecuteScalar();

		//				//strnewrecord = "";
		//				//strnewrecord = @"insert into purchasedetails (purchase_id,branch_id,vendor_id,product_id,bill_date,grn_date,cost_price,sailing_price,mrp,quantity,salereturn_id) 
		//				//                          values (0,@branch_id,0,@product_id,@bill_date,@grn_date,0,0,0,@quantity,@salereturn_id)";
		//				//myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
		//				//myCommand.Parameters.AddWithValue("@branch_id", dt.Rows[0]["branch_id"].ToString());
		//				//myCommand.Parameters.AddWithValue("@product_id", dt.Rows[0]["product_id"].ToString());
		//				//myCommand.Parameters.AddWithValue("@bill_date", myBaseClass.getdate(TextBox5.Text));
		//				//myCommand.Parameters.AddWithValue("@grn_date", myBaseClass.getdate(TextBox5.Text));
		//				//myCommand.Parameters.AddWithValue("@quantity", TextBox3.Text);
		//				//myCommand.Parameters.AddWithValue("@salereturn_id", returnId);
		//				//myCommand.ExecuteNonQuery();

		//		//		SqlParameter[] spb2_55 =
		//  //      {
		//		//	new SqlParameter("@sale_id", SqlDbType.BigInt) { Value = sale_id },
		//		//	new SqlParameter("@product_id", SqlDbType.BigInt) { Value = product_id },
		//		//};
		//		//		strnewrecord = "";
		//		//		strnewrecord = "select QUANTITY from purchasedetails where product_id=@product_id";
		//		//		string quantity = dbConnection.GetColumnVal(strnewrecord, "QUANTITY", spb2_55);
		//		//		var totalqty = int.Parse(quantity) + int.Parse(TextBox3.Text);


		//		//		SqlParameter[] spb2_57 =
		//		//{
		//		//	new SqlParameter("@sale_id", SqlDbType.BigInt) { Value = sale_id },
		//		//	new SqlParameter("@product_id", SqlDbType.BigInt) { Value = product_id },
		//		//};

		//		//		strnewrecord = "";
		//		//		strnewrecord = "select VENDOR_ID from purchasedetails where product_id=@product_id";
		//		//		string VENDOR_ID = dbConnection.GetColumnVal(strnewrecord, "VENDOR_ID", spb2_57);

		//		//		strnewrecord = "";
		//		//		strnewrecord = @"update purchasedetails set QUANTITY=@QUANTITY where PRODUCT_ID=" + product_id + "  and VENDOR_ID=" + VENDOR_ID + " ";
		//		//		myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
		//		//		myCommand.Parameters.AddWithValue("@QUANTITY", totalqty);
		//		//		myCommand.ExecuteNonQuery();


		//				transaction.Commit();
		//				myConnection.Close();

		//				//Edokan Stock Update

		//				//strnewrecord = "";
		//				//strnewrecord = strnewrecord + "select t1.code as product_code, ";
		//				//strnewrecord = strnewrecord + "(case when (select sum(t2.quantity) from openingstocks t2 where t2.product_id=t1.id) is null then 0 else (select t2.quantity from openingstocks t2 where t2.product_id=t1.id) end)";
		//				//strnewrecord = strnewrecord + "+";
		//				//strnewrecord = strnewrecord + "(";
		//				//strnewrecord = strnewrecord + "(case when (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) is null then 0 else (select sum(t3.quantity) from purchasedetails t3 where t3.product_id=t1.id) end)";
		//				//strnewrecord = strnewrecord + "-";
		//				//strnewrecord = strnewrecord + "(case when (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) is null then 0 else (select sum(t4.quantity) from saledetails t4 where t4.product_id=t1.id) end)";
		//				//strnewrecord = strnewrecord + ")";
		//				//strnewrecord = strnewrecord + " as quantity";
		//				//strnewrecord = strnewrecord + " from products t1 where t1.id='" + dt.Rows[0]["product_id"].ToString() + "'";

		//				//UpdateEdocanStock(dbConnection.GetColumnValWithoutParameter(strnewrecord, "product_code"), dbConnection.GetColumnValWithoutParameter(strnewrecord, "quantity"));

		//				count = 1;
		//			}
		//			catch (SqlException sqlError)
		//			{
		//				transaction.Rollback();
		//				myConnection.Close();
		//				string alertScript = sqlError.Message;
		//				ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
		//			}
		//			if (count > 0)
		//			{
		//				string alertScript = "alert('Data Submitted Successfully!...');";
		//				ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
		//				Button3_Click(sender, e);
		//			}
		//		}
		//		else
		//		{
		//			string alertScript = "alert('Invalid quantity!...');";
		//			ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
		//		}
		//	}
		//	else
		//	{
		//		string alertScript = "alert('No Data Found!...');";
		//		ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
		//	}
		//}
		

		//Submit Button
		protected void Button2_Click(object sender, EventArgs e)
		{

            SqlParameter[] spb2_2 =
                {
                    new SqlParameter("@PART_NO", SqlDbType.NVarChar, 40) { Value = TextBox2.Text },
                };
            strnewrecord = "";
            strnewrecord = "select id from products where PART_NO=@PART_NO";
            string product_id = dbConnection.GetColumnVal(strnewrecord, "id", spb2_2);

            SqlParameter[] spb2_1 =
				{
					new SqlParameter("@s_inv_no", SqlDbType.BigInt) { Value = TextBox1.Text },
				};
			strnewrecord = "";
			strnewrecord = "SELECT t1.ID FROM SALES t1 INNER JOIN SALEDETAILS t2 ON t1.ID = t2.SALE_ID WHERE t1.S_INV_NO = @s_inv_no AND t2.PRODUCT_ID = '" + product_id + "'";
			string sale_id = dbConnection.GetColumnVal(strnewrecord, "id", spb2_1);
			if (sale_id == "")
			{
				string alertScript = "alert('Invalid invoice number!...');";
				ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
				return;
			}

			
			if (product_id == "")
			{
				string alertScript = "alert('Invalid product code!...');";
				ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
				return;
			}

            string R_S_INV_NO = dbConnection.GetColumnVal("select max(R_S_INV_NO) as R_S_INV_NO from SALERETURNS ", "R_S_INV_NO");
            if (R_S_INV_NO == "")
            {
                R_S_INV_NO = Convert.ToDateTime(myBaseClass.getdate(TextBox5.Text)).ToString("yy") + Convert.ToDateTime(myBaseClass.getdate(TextBox5.Text)).ToString("MM") + "000001";
            }
            else
            {
                R_S_INV_NO = (Int64.Parse(R_S_INV_NO) + 1).ToString();
            }

            SqlParameter[] spb2_3 =
				{
					new SqlParameter("@sale_id", SqlDbType.BigInt) { Value = sale_id },
					new SqlParameter("@product_id", SqlDbType.BigInt) { Value = product_id },
				};
			strnewrecord = "";
			strnewrecord = "select sale_id,branch_id,customer_id,product_id,sum(quantity) as quantity,rate from saledetails where sale_id=@sale_id and product_id=@product_id group by sale_id,branch_id,customer_id,product_id,rate";
			DataTable dt = dbConnection.GetDataTableWithParameter(strnewrecord, spb2_3);
			if (dt.Rows.Count > 0)
			{
				
				if (int.Parse(TextBox3.Text) <= int.Parse(dt.Rows[0]["quantity"].ToString()))
				{
					int count = 0;
					long returnId = 0;
					string strconnection = dbConnection.strconnection;
					SqlConnection myConnection = new SqlConnection(strconnection);
					SqlTransaction transaction;
					myConnection.Open();
					transaction = myConnection.BeginTransaction();
					try
					{
						strnewrecord = "";
						strnewrecord = @"insert into salereturns (branch_id,sale_id,s_inv_no,product_id,product_code,quantity,rate,mobile_no,customer_id,return_date,user_id,UNIT_PRICE,R_S_INV_NO) 
                                values (@branch_id,@sale_id,@s_inv_no,@product_id,@product_code,@quantity,@rate,@mobile_no,@customer_id,@return_date,@user_id,@UNIT_PRICE,@R_S_INV_NO);SELECT CAST(scope_identity() AS bigint)";
						SqlCommand myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
						myCommand.Parameters.AddWithValue("@branch_id", dt.Rows[0]["branch_id"].ToString());
						myCommand.Parameters.AddWithValue("@sale_id", dt.Rows[0]["sale_id"].ToString());
						myCommand.Parameters.AddWithValue("@s_inv_no", TextBox1.Text);
						myCommand.Parameters.AddWithValue("@product_id", dt.Rows[0]["product_id"].ToString());
						myCommand.Parameters.AddWithValue("@product_code", TextBox2.Text.ToUpper());
						myCommand.Parameters.AddWithValue("@quantity", TextBox3.Text);
						myCommand.Parameters.AddWithValue("@rate", TextBox7.Text);
						myCommand.Parameters.AddWithValue("@mobile_no", TextBox4.Text);
						myCommand.Parameters.AddWithValue("@customer_id", dt.Rows[0]["customer_id"].ToString());
						myCommand.Parameters.AddWithValue("@return_date", myBaseClass.getdate(TextBox5.Text));
						myCommand.Parameters.AddWithValue("@user_id", Request.Cookies["uid"].Value);
                        myCommand.Parameters.AddWithValue("@UNIT_PRICE", TextBox7.Text);
                        myCommand.Parameters.AddWithValue("@R_S_INV_NO", R_S_INV_NO);
                        returnId = (long)myCommand.ExecuteScalar();

						strnewrecord = "";
						strnewrecord = @"insert into purchasedetails (purchase_id,branch_id,vendor_id,product_id,bill_date,grn_date,cost_price,sailing_price,mrp,quantity,salereturn_id) 
                                values (0,@branch_id,0,@product_id,@bill_date,@grn_date,0,0,@mrp,@quantity,@salereturn_id)";
						myCommand = new SqlCommand(strnewrecord, myConnection, transaction);
						myCommand.Parameters.AddWithValue("@branch_id", dt.Rows[0]["branch_id"].ToString());
						myCommand.Parameters.AddWithValue("@product_id", dt.Rows[0]["product_id"].ToString());
						myCommand.Parameters.AddWithValue("@bill_date", myBaseClass.getdate(TextBox5.Text));
						myCommand.Parameters.AddWithValue("@grn_date", myBaseClass.getdate(TextBox5.Text));
						myCommand.Parameters.AddWithValue("@quantity", TextBox3.Text);
						myCommand.Parameters.AddWithValue("@salereturn_id", returnId);
						myCommand.Parameters.AddWithValue("@mrp", dt.Rows[0]["rate"].ToString());
						myCommand.ExecuteNonQuery();

						transaction.Commit();
						myConnection.Close();

						count = 1;
					}
					catch (SqlException sqlError)
					{
						transaction.Rollback();
						myConnection.Close();
						string alertScript = sqlError.Message;
						ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
					}
					if (count > 0)
					{
						string alertScript = "alert('Data Submitted Successfully!...');";
						ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
						Button3_Click(sender, e);
					}
				}
				else
				{
					string alertScript = "alert('Invalid quantity!...');";
					ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
				}
			}
			else
			{
				string alertScript = "alert('No Data Found!...');";
				ScriptManager.RegisterStartupScript(Page, GetType(), "Key", alertScript, true);
			}
		}
		//Refresh Button
		protected void Button3_Click(object sender, EventArgs e)
		{
			TextBox1.Text = "";
			TextBox2.Text = "";
			TextBox3.Text = "";
			TextBox4.Text = "";
			TextBox5.Text = DateTime.Now.ToString("dd/MM/yyyy");
		}

		protected void Button4_Click(object sender, EventArgs e)
		{
			GridView1.DataSource = null;
			GridView1.DataBind();

			SqlParameter[] sp4 =
					{
						new SqlParameter("@S_INV_NO", SqlDbType.NVarChar, 20) { Value = TextBox6.Text },
					};
			//strnewrecord = "select t2.s_inv_no,t3.PART_NO as PART_NO,t1.quantity,t1.rate,convert(varchar,t1.bill_date,103) as bill_date from saledetails t1 join sales t2 on t1.sale_id=t2.id join products t3 on t1.product_id=t3.id where t2.S_INV_NO=@S_INV_NO";
			//strnewrecord = "select t2.s_inv_no,t3.PART_NO as PART_NO,(case when (select S_INV_NO from SALERETURNS t4 where t4.S_INV_NO=t2.S_INV_NO and t4.PRODUCT_CODE=t3.PART_NO and t1.rate=t4.rate) is null then t1.QUANTITY else (select (t1.QUANTITY-t4.QUANTITY) as Quantity from SALERETURNS t4 where t4.S_INV_NO=t2.S_INV_NO and t4.PRODUCT_CODE=t3.PART_NO and t1.rate=t4.rate)end) as quantity, t1.rate,convert(varchar,t1.bill_date,103) as bill_date from saledetails t1 join sales t2 on t1.sale_id=t2.id join products t3 on t1.product_id=t3.id where t2.S_INV_NO=@S_INV_NO";
            strnewrecord = "SELECT  t2.s_inv_no, t3.PART_NO as PART_NO, (CASE WHEN (SELECT COUNT(*) FROM SALERETURNS t4 WHERE t4.S_INV_NO = t2.S_INV_NO AND t4.PRODUCT_CODE = t3.PART_NO AND t1.rate = t4.rate) = 0 THEN t1.QUANTITY ELSE (t1.QUANTITY - (SELECT SUM(t4.QUANTITY) FROM SALERETURNS t4 WHERE t4.S_INV_NO = t2.S_INV_NO AND t4.PRODUCT_CODE = t3.PART_NO AND t1.rate = t4.rate))END) AS quantity, t1.rate, CONVERT(varchar, t1.bill_date, 103) AS bill_date FROM saledetails t1 JOIN sales t2 ON t1.sale_id = t2.id JOIN products t3 ON t1.product_id = t3.id WHERE t2.S_INV_NO = @S_INV_NO ";
            myBaseClass.PopulateGrid(dbConnection.GetDataSetWithParameter(strnewrecord, sp4), GridView1);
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
		public void UpdateEdocanStock(string productCode, string quantity)
		{
			string jsonResponse = GetRefreshToken();

			string[] z = jsonResponse.Split(new[] { ":" }, StringSplitOptions.None);
			string z1 = z[1].Replace("\"", "");
			string z2 = z1.Replace("}", "");

			string remoteUrl = "https://api.edokan.co/v1/products/stock-update";

			ASCIIEncoding encoding = new ASCIIEncoding();
			string data = string.Format("sku={0}&stock={1}", productCode, quantity);
			byte[] bytes = encoding.GetBytes(data);
			HttpWebRequest httpRequest = (HttpWebRequest)WebRequest.Create(remoteUrl);
			httpRequest.Method = "PUT";
			httpRequest.ContentType = "application/x-www-form-urlencoded";
			//httpRequest.ContentType = "application/json";
			httpRequest.PreAuthenticate = true;
			httpRequest.Headers.Add("Authorization", "Bearer " + z2);
			httpRequest.ContentLength = bytes.Length;
			using (Stream stream = httpRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
				stream.Close();
			}
			//using (var response = (HttpWebResponse)httpRequest.GetResponse())
			//{
			//    if (response.StatusCode != HttpStatusCode.OK)
			//    {
			//        var message = String.Format("Request failed. Received HTTP {0}", response.StatusCode);
			//        throw new ApplicationException(message);
			//    }
			//    using (var responseStream = response.GetResponseStream())
			//    {
			//        if (responseStream != null)
			//        {
			//            using (var reader = new StreamReader(responseStream))
			//            {
			//                jsonResponse = reader.ReadToEnd();
			//            }
			//        }
			//    }
			//}
			//return jsonResponse;
		}
		public string GetRefreshToken()
		{
			string jsonResponse = string.Empty;
			string remoteUrl = "https://api.edokan.co/v1/generate-access-token";

			ASCIIEncoding encoding = new ASCIIEncoding();
			string data = string.Format("installedAddonId={0}&refreshToken={1}", "618a1b6ca53c8bd00ab271a0", "oophoa2zedeeNgeiN4Ohkei4aen8Bos6Yi0uthooB1");
			byte[] bytes = encoding.GetBytes(data);
			HttpWebRequest httpRequest = (HttpWebRequest)WebRequest.Create(remoteUrl);
			httpRequest.Method = "POST";
			httpRequest.ContentType = "application/x-www-form-urlencoded";
			//httpRequest.ContentType = "application/json";
			//httpRequest.Headers.Add("Authorization", "Basic dchZ2VudDM6cGFdGVzC5zc3dvmQ=");
			httpRequest.ContentLength = bytes.Length;
			using (Stream stream = httpRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
				stream.Close();
			}
			using (var response = (HttpWebResponse)httpRequest.GetResponse())
			{
				// Error
				if (response.StatusCode != HttpStatusCode.OK)
				{
					var message = String.Format("Request failed. Received HTTP {0}", response.StatusCode);
					throw new ApplicationException(message);
				}
				// Grab the response
				using (var responseStream = response.GetResponseStream())
				{
					if (responseStream != null)
					{
						using (var reader = new StreamReader(responseStream))
						{
							jsonResponse = reader.ReadToEnd();
						}
					}
				}
			}
			return jsonResponse;
		}
	}
}