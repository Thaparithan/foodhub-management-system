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
    internal class OrderItem_Class : Database_connection
    {
        SqlConnection con = GetConnection();
        IUD_Codes iud = new IUD_Codes();

        // INSERT
        public bool InsertOrderItem(int orderItemId, int orderNo, int itemNo, int quantity)
        {
            string query = @"INSERT INTO order_item_table
                             (order_item_id, order_no, item_no, quantity)
                             VALUES (@order_item_id, @order_no, @item_no, @quantity)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@order_item_id", orderItemId);
            cmd.Parameters.AddWithValue("@order_no", orderNo);
            cmd.Parameters.AddWithValue("@item_no", itemNo);
            cmd.Parameters.AddWithValue("@quantity", quantity);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            return result > 0;
        }

        // UPDATE (confirmation from IUD_Codes)
        public bool UpdateOrderItem(int orderItemId, int orderNo, int itemNo, int quantity)
        {
            string sql = $@"UPDATE order_item_table SET
                            order_no = {orderNo},
                            item_no = {itemNo},
                            quantity = {quantity}
                            WHERE order_item_id = {orderItemId}";

            return iud.update(sql);
        }

        // DELETE (confirmation from IUD_Codes)
        public bool DeleteOrderItem(int orderItemId)
        {
            string sql = $"DELETE FROM order_item_table WHERE order_item_id = {orderItemId}";
            return iud.delete(sql);
        }

        // LOAD ORDER ITEMS
        public DataTable GetOrderItems()
        {
            string query = "SELECT * FROM order_item_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // LOAD ORDER NOS
        public DataTable GetOrders()
        {
            string query = "SELECT order_no FROM order_table";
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
    }
}
