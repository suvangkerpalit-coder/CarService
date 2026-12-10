using System.Data;
using System.Data.SqlClient;

namespace CarService
{
    class DB
    {
        static string cs = @"Data Source=localhost;Initial Catalog=CarServiceDB;Integrated Security=True;TrustServerCertificate=True";

        // SELECT এর জন্য: table ফেরত দেয়
        public static DataTable GetData(string sql, params SqlParameter[] p)
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, cs);
            da.SelectCommand.Parameters.AddRange(p);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // INSERT, UPDATE, DELETE এর জন্য
        public static void Run(string sql, params SqlParameter[] p)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddRange(p);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}