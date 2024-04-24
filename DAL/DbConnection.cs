using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class DbConnection
    {
        public string strconnection = ConfigurationManager.AppSettings["ConnectionString1"];
        //SqlConnection con = new SqlConnection("server=DESKTOP-58M3RVM;user id=sa;password=bou;database=erpdb; Connect Timeout=2000; pooling='true'; Max Pool Size=2000");

        public bool ExecuteQuery(string cmdtext, SqlParameter[] p)
        {
            try
            {
                SqlConnection con = new SqlConnection(strconnection);
                SqlCommand cmd = new SqlCommand(cmdtext, con);
                foreach (object obj in p)
                {
                    cmd.Parameters.Add(obj);
                }
                con.Open();
                int res = cmd.ExecuteNonQuery();
                con.Close();
                if (res != 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                throw;
            }
        }
        public Int64 ExecuteQueryGetIdentityNumber(string cmdtext, SqlParameter[] p)
        {
            try
            {
                SqlConnection con = new SqlConnection(strconnection);
                SqlCommand cmd = new SqlCommand(cmdtext, con);
                foreach (object obj in p)
                {
                    cmd.Parameters.Add(obj);
                }
                con.Open();
                Int64 res = (long)cmd.ExecuteScalar();
                con.Close();
                if (res != 0)
                {
                    return res;
                }
                else
                    return 0;
            }
            catch
            {
                throw;
            }
        }
        public bool IsExistWithOutParameter(string cmdtext)
        {
            bool check = false;
            SqlConnection connection = new SqlConnection(strconnection);
            using (connection)
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                using (command)
                {
                    command.CommandText = cmdtext;
                    SqlDataReader dataReader1 = command.ExecuteReader();
                    using (dataReader1)
                    {
                        while (dataReader1.Read())
                        {
                            check = true;
                            break;
                        }
                    }
                }
            }
            return check;
        }
        public bool IsExistWithParameter(string cmdtext, params IDataParameter[] sqlParams)
        {
            bool check = false;
            SqlConnection connection = new SqlConnection(strconnection);
            using (connection)
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                using (command)
                {
                    command.CommandText = cmdtext;
                    if (sqlParams != null)
                    {
                        foreach (IDataParameter para in sqlParams)
                        {
                            command.Parameters.Add(para);
                        }
                    }
                    SqlDataReader dataReader1 = command.ExecuteReader();
                    using (dataReader1)
                    {
                        while (dataReader1.Read())
                        {
                            check = true;
                            break;
                        }
                    }
                }
            }
            return check;
        }
        public string GetColumnVal(string cmdtext, string ColumnName, params IDataParameter[] sqlParams)
        {
            string RetVal = "";
            SqlConnection connection = new SqlConnection(strconnection);
            using (connection)
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                using (command)
                {
                    command.CommandText = cmdtext;
                    if (sqlParams != null)
                    {
                        foreach (IDataParameter para in sqlParams)
                        {
                            command.Parameters.Add(para);
                        }
                    }
                    SqlDataReader dataReader2 = command.ExecuteReader();
                    using (dataReader2)
                    {
                        while (dataReader2.Read())
                        {
                            RetVal = dataReader2[ColumnName].ToString();
                            break;
                        }
                    }
                }
            }
            return RetVal;
        }
        public string GetColumnValWithoutParameter(string cmdtext, string ColumnName)
        {
            string RetVal = "";
            SqlConnection connection = new SqlConnection(strconnection);
            using (connection)
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                using (command)
                {
                    command.CommandText = cmdtext;
                    SqlDataReader dataReader2 = command.ExecuteReader();
                    using (dataReader2)
                    {
                        while (dataReader2.Read())
                        {
                            RetVal = dataReader2[ColumnName].ToString();
                            break;
                        }
                    }
                }
            }
            return RetVal;
        }
        public DataSet GetDataSetWithoutParameter(string cmdtext)
        {
            try
            {
                SqlConnection con = new SqlConnection(strconnection);
                con.Open();
                SqlCommand cmd = new SqlCommand(cmdtext, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                con.Close();
                DataSet ds = new DataSet();
                da.Fill(ds);
                da.Dispose();
                return ds;
            }
            catch
            {
                throw;
            }
        }
        public DataSet GetDataSetWithParameter(string cmdtext, params IDataParameter[] sqlParams)
        {
            try
            {
                SqlConnection con = new SqlConnection(strconnection);
                con.Open();
                SqlCommand cmd = new SqlCommand(cmdtext, con);
                if (sqlParams != null)
                {
                    foreach (IDataParameter para in sqlParams)
                    {
                        cmd.Parameters.Add(para);
                    }
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                con.Close();
                da.Dispose();
                cmd.Parameters.Clear();
                return ds;
            }
            catch
            {
                throw;
            }
        }
        public DataTable GetDataTableWithoutParameter(string cmdtext)
        {
            try
            {
                SqlConnection con = new SqlConnection(strconnection);
                con.Open();
                SqlCommand cmd = new SqlCommand(cmdtext, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                con.Close();
                da.Dispose();
                return dt;
            }
            catch
            {
                throw;
            }
        }
        public DataTable GetDataTableWithParameter(string cmdtext, params IDataParameter[] sqlParams)
        {
            try
            {
                SqlConnection con = new SqlConnection(strconnection);
                con.Open();
                SqlCommand cmd = new SqlCommand(cmdtext, con);
                if (sqlParams != null)
                {
                    foreach (IDataParameter para in sqlParams)
                    {
                        cmd.Parameters.Add(para);
                    }
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                con.Close();
                da.Dispose();
                cmd.Parameters.Clear();
                return dt;
            }
            catch
            {
                throw;
            }
        }
    }
}
