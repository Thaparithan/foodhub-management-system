using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using foodhub.Com_codes;

namespace foodhub.Class_codes
{
        internal class Theme_Class : Database_connection
        {
            SqlConnection con = GetConnection();
            IUD_Codes iud = new IUD_Codes();

            public bool InsertTheme(int themeId, string colorName, string colorDescription)
            {
                string query = @"INSERT INTO theme_table
                             (theme_id, color_name, color_description)
                             VALUES (@theme_id, @color_name, @color_description)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@theme_id", themeId);
                cmd.Parameters.AddWithValue("@color_name", colorName);
                cmd.Parameters.AddWithValue("@color_description", colorDescription);

                con.Open();
                int result = cmd.ExecuteNonQuery();
                con.Close();

                return result > 0;
            }

            public bool UpdateTheme(int themeId, string colorName, string colorDescription)
            {
                string sql = $@"UPDATE theme_table SET
                            color_name = '{colorName}',
                            color_description = '{colorDescription}'
                            WHERE theme_id = {themeId}";

                return iud.update(sql);
            }

            public bool DeleteTheme(int themeId)
            {
                string sql = $"DELETE FROM theme_table WHERE theme_id = {themeId}";
                return iud.delete(sql);
            }

            public DataTable GetThemes()
            {
                string query = "SELECT * FROM theme_table";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }


