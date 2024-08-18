using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;

namespace ERP
{
    [System.Web.Script.Services.ScriptService]
    public class API_PartNoWithPrice : System.Web.Services.WebService
    {
        protected string CS = ConfigurationManager.AppSettings["ConnectionString1"];
        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string[] GetParts(string prefix)
        {
            List<string> customers = new List<string>();
            using (SqlConnection conn = new SqlConnection(CS))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    //Salebill Entry te MRP Add 31/07/24
                    cmd.CommandText = "select concat(t2.part_no,' - ',t2.part_name,' (',t1.MRP,')') as name,t2.id from purchasedetails t1 join products t2 on t1.product_id=t2.id where " +
                                            " (t2.part_no like '%' + @SearchText + '%' or t2.alter_part_no like @SearchText + '%' or t2.part_name like @SearchText + '%') group by t2.part_no,t2.part_name,t1.MRP,t2.id";

                    //cmd.CommandText = "select t2.part_no as name,t2.id from purchasedetails t1 join products t2 on t1.product_id=t2.id where " +
                    //						" (t2.part_no like '%' + @SearchText + '%' or t2.alter_part_no like @SearchText + '%' or t2.part_name like @SearchText + '%') group by t2.part_no,t2.part_name,t1.mrp,t2.id";
                    cmd.Parameters.AddWithValue("@SearchText", prefix);
                    cmd.Connection = conn;
                    conn.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            customers.Add(string.Format("{0},{1}", sdr["name"], sdr["id"]));
                        }
                    }
                    conn.Close();
                }
                return customers.ToArray();
            }
        }
    }
}
