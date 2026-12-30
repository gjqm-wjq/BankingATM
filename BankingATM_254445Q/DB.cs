using MySql.Data.MySqlClient;
using System.Data;

namespace BankingATM_254445Q
{
    internal static class DB
    {
        public static string ConnString =
            "server=localhost;user id=root;password=YOUR_PASSWORD_HERE;database=abcBANK;sslMode=0;";

        /*
         * Shared database helper methods.
         * SQL parameters are passed separately so user input is not directly joined into SQL strings.
         */
        public static DataTable Select(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection conn = new MySqlConnection(ConnString))
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    AddParameters(cmd, parameters);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        return dt;
                    }
                }
            }
        }

        public static int Execute(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection conn = new MySqlConnection(ConnString))
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    AddParameters(cmd, parameters);

                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static object Scalar(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection conn = new MySqlConnection(ConnString))
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    AddParameters(cmd, parameters);

                    return cmd.ExecuteScalar();
                }
            }
        }

        private static void AddParameters(MySqlCommand cmd, MySqlParameter[] parameters)
        {
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
        }
    }
}
