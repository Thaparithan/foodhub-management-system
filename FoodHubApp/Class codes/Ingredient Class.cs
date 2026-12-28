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
    internal class Ingredient_Class : Database_connection
    {
        SqlConnection con = GetConnection();
        IUD_Codes iud = new IUD_Codes();

        // INSERT
        public bool InsertIngredient(int ingredientNo, string ingredientName)
        {
            string query = @"INSERT INTO ingredient_table
                             (ingredient_no, ingredient_name)
                             VALUES (@ingredient_no, @ingredient_name)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ingredient_no", ingredientNo);
            cmd.Parameters.AddWithValue("@ingredient_name", ingredientName);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            return result > 0;
        }

        // UPDATE (confirmation from IUD_Codes)
        public bool UpdateIngredient(int ingredientNo, string ingredientName)
        {
            string sql = $@"UPDATE ingredient_table SET
                            ingredient_name = '{ingredientName}'
                            WHERE ingredient_no = {ingredientNo}";

            return iud.update(sql);
        }

        // DELETE (confirmation from IUD_Codes)
        public bool DeleteIngredient(int ingredientNo)
        {
            string sql = $"DELETE FROM ingredient_table WHERE ingredient_no = {ingredientNo}";
            return iud.delete(sql);
        }

        // LOAD INGREDIENTS
        public DataTable GetIngredients()
        {
            string query = "SELECT * FROM ingredient_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
