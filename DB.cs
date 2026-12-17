using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace responsi2
{
    public class DB
    {
        private static string cs = "Host=localhost;"+"port=5422, Uername=postgres;"+";Password=wGpcGr81728;Database=responsi2;";
        public static DataTable Get(string sql, params(string k, object v)[] ps)
        {
            DataTable dt = new DataTable();
            using (var con = new Npgsql.NpgsqlConnection(cs))
            {
                con.Open();
                using (var cmd = new Npgsql.NpgsqlCommand(sql, con))
                {
                    using (var da = new Npgsql.NpgsqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }
    }
}
