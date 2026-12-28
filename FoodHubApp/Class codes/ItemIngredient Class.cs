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
    internal class ItemIngredient_Class : Database_connection
    {
        SqlConnection con = GetConnection();
        IUD_Codes iud = new IUD_Codes();

        // INSERT
        public bool InsertItemIngredient(int itemIngredientId, int itemNo, int ingredientNo)
        {
            string query = @"INSERT INTO item_ingredient_table
                             (item_ingredient_id, item_no, ingredient_no)
                             VALUES (@item_ingredient_id, @item_no, @ingredient_no)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@item_ingredient_id", itemIngredientId);
            cmd.Parameters.AddWithValue("@item_no", itemNo);
            cmd.Parameters.AddWithValue("@ingredient_no", ingredientNo);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            return result > 0;
        }

        // UPDATE (confirmation from IUD_Codes)
        public bool UpdateItemIngredient(int itemIngredientId, int itemNo, int ingredientNo)
        {
            string sql = $@"UPDATE item_ingredient_table SET
                            item_no = {itemNo},
                            ingredient_no = {ingredientNo}
                            WHERE item_ingredient_id = {itemIngredientId}";

            return iud.update(sql);
        }

        // DELETE (confirmation from IUD_Codes)
        public bool DeleteItemIngredient(int itemIngredientId)
        {
            string sql = $"DELETE FROM item_ingredient_table WHERE item_ingredient_id = {itemIngredientId}";
            return iud.delete(sql);
        }

        // LOAD ITEM INGREDIENTS
        public DataTable GetItemIngredients()
        {
            string query = "SELECT * FROM item_ingredient_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // LOAD ITEMS
        public DataTable GetItems()
        {
            string query = "SELECT item_no, name FROM item_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // LOAD INGREDIENTS
        public DataTable GetIngredients()
        {
            string query = "SELECT ingredient_no, ingredient_name FROM ingredient_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}

