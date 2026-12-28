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
    internal class Customer_Class : Database_connection
    {
        SqlConnection con = GetConnection();
        IUD_Codes iud = new IUD_Codes();

        // INSERT
        public bool InsertCustomer(int customerId, string customerName, DateTime dob,
                                   string nic, string contactNo,
                                   string locationNo, string lane,
                                   string street, string city)
        {
            string query = @"INSERT INTO customer_table
                            (customer_id, NIC, customer_name, contact_no,
                             location_no, lane, street, city, DOB)
                            VALUES
                            (@customer_id, @NIC, @customer_name, @contact_no,
                             @location_no, @lane, @street, @city, @DOB)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@customer_id", customerId);
            cmd.Parameters.AddWithValue("@NIC", nic);
            cmd.Parameters.AddWithValue("@customer_name", customerName);
            cmd.Parameters.AddWithValue("@contact_no", contactNo);
            cmd.Parameters.AddWithValue("@location_no", locationNo);
            cmd.Parameters.AddWithValue("@lane", lane);
            cmd.Parameters.AddWithValue("@street", street);
            cmd.Parameters.AddWithValue("@city", city);
            cmd.Parameters.AddWithValue("@DOB", dob);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            return result > 0;
        }

        // UPDATE (confirmation from IUD_Codes)
        public bool UpdateCustomer(int customerId, string customerName, DateTime dob,
                                   string nic, string contactNo,
                                   string locationNo, string lane,
                                   string street, string city)
        {
            string sql = $@"UPDATE customer_table SET
                            NIC = '{nic}',
                            customer_name = '{customerName}',
                            contact_no = '{contactNo}',
                            location_no = '{locationNo}',
                            lane = '{lane}',
                            street = '{street}',
                            city = '{city}',
                            DOB = '{dob:yyyy-MM-dd}'
                            WHERE customer_id = {customerId}";

            return iud.update(sql);
        }

        // DELETE (confirmation from IUD_Codes)
        public bool DeleteCustomer(int customerId)
        {
            string sql = $"DELETE FROM customer_table WHERE customer_id = {customerId}";
            return iud.delete(sql);
        }

        // LOAD CUSTOMERS
        public DataTable GetCustomers()
        {
            string query = "SELECT * FROM customer_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
