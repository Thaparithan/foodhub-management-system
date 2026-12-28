using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using foodhub.Com_codes;

namespace foodhub.Class_codes
{

    internal class Bike_Class : Database_connection
    {
        SqlConnection con = GetConnection();
        IUD_Codes iud = new IUD_Codes();

        public bool InsertBike(string bikeNo, string brand, string model,
                               string engineNo, DateTime regDate, int themeId)
        {
            string query = @"INSERT INTO bike_table 
                            (bike_no, brand, model, engine_no, register_date, theme_id)
                            VALUES (@bike_no, @brand, @model, @engine_no, @reg_date, @theme_id)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@bike_no", bikeNo);
            cmd.Parameters.AddWithValue("@brand", brand);
            cmd.Parameters.AddWithValue("@model", model);
            cmd.Parameters.AddWithValue("@engine_no", engineNo);
            cmd.Parameters.AddWithValue("@reg_date", regDate);
            cmd.Parameters.AddWithValue("@theme_id", themeId);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            return result > 0;
        }

        public bool UpdateBike(string bikeNo, string brand, string model,
                               string engineNo, DateTime regDate, int themeId)
        {
            string sql = $@"UPDATE bike_table SET 
                            brand = '{brand}',
                            model = '{model}',
                            engine_no = '{engineNo}',
                            register_date = '{regDate:yyyy-MM-dd}',
                            theme_id = {themeId}
                            WHERE bike_no = '{bikeNo}'";

            return iud.update(sql);
        }

        public bool DeleteBike(string bikeNo)
        {
            string sql = $"DELETE FROM bike_table WHERE bike_no = '{bikeNo}'";
            return iud.delete(sql);
        }

        public DataTable GetBikes()
        {
            string query = "SELECT * FROM bike_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
