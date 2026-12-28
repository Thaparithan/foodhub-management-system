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
    internal class Item_Class : Database_connection
    {
        SqlConnection con = GetConnection();
        IUD_Codes iud = new IUD_Codes();

        // INSERT
        public bool InsertItem(int itemNo, string name, string category, decimal price)
        {
            string query = @"INSERT INTO item_table
                             (item_no, name, category, price)
                             VALUES (@item_no, @name, @category, @price)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@item_no", itemNo);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@category", category);
            cmd.Parameters.AddWithValue("@price", price);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            return result > 0;
        }

        // UPDATE (confirmation from IUD_Codes)
        public bool UpdateItem(int itemNo, string name, string category, decimal price)
        {
            string sql = $@"UPDATE item_table SET
                            name = '{name}',
                            category = '{category}',
                            price = {price}
                            WHERE item_no = {itemNo}";

            return iud.update(sql);
        }

        // DELETE (confirmation from IUD_Codes)
        public bool DeleteItem(int itemNo)
        {
            string sql = $"DELETE FROM item_table WHERE item_no = {itemNo}";
            return iud.delete(sql);
        }

        // LOAD ITEMS
        public DataTable GetItems()
        {
            string query = "SELECT * FROM item_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
