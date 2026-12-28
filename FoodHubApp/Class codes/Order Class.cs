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
    internal class Order_Class : Database_connection
    {
        SqlConnection con = GetConnection();
        IUD_Codes iud = new IUD_Codes();

        // INSERT
        public bool InsertOrder(int orderNo, string orderStatus, decimal orderAmount, string paymentMethod,
                                DateTime orderDate, DateTime orderTime, DateTime? dispatchTime,
                                int customerId, int? employeeId, int? staffId)
        {
            string query = @"INSERT INTO order_table
                            (order_no, order_status, order_amount, payment_method,
                             order_date, order_time, dispatch_time,
                             customer_id, employee_id, staff_id)
                            VALUES
                            (@order_no, @order_status, @order_amount, @payment_method,
                             @order_date, @order_time, @dispatch_time,
                             @customer_id, @employee_id, @staff_id)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@order_no", orderNo);
            cmd.Parameters.AddWithValue("@order_status", orderStatus);
            cmd.Parameters.AddWithValue("@order_amount", orderAmount);
            cmd.Parameters.AddWithValue("@payment_method", paymentMethod);
            cmd.Parameters.AddWithValue("@order_date", orderDate.Date);
            cmd.Parameters.AddWithValue("@order_time", orderTime.TimeOfDay);

            if (dispatchTime.HasValue)
                cmd.Parameters.AddWithValue("@dispatch_time", dispatchTime.Value.TimeOfDay);
            else
                cmd.Parameters.AddWithValue("@dispatch_time", DBNull.Value);

            cmd.Parameters.AddWithValue("@customer_id", customerId);

            if (employeeId.HasValue)
                cmd.Parameters.AddWithValue("@employee_id", employeeId.Value);
            else
                cmd.Parameters.AddWithValue("@employee_id", DBNull.Value);

            if (staffId.HasValue)
                cmd.Parameters.AddWithValue("@staff_id", staffId.Value);
            else
                cmd.Parameters.AddWithValue("@staff_id", DBNull.Value);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            return result > 0;
        }

        // UPDATE (confirmation from IUD_Codes)
        public bool UpdateOrder(int orderNo, string orderStatus, decimal orderAmount, string paymentMethod,
                                DateTime orderDate, DateTime orderTime, DateTime? dispatchTime,
                                int customerId, int? employeeId, int? staffId)
        {
            string dispatchSql = dispatchTime.HasValue ? $"'{dispatchTime.Value:HH:mm:ss}'" : "NULL";
            string employeeSql = employeeId.HasValue ? employeeId.Value.ToString() : "NULL";
            string staffSql = staffId.HasValue ? staffId.Value.ToString() : "NULL";

            string sql = $@"UPDATE order_table SET
                            order_status = '{orderStatus}',
                            order_amount = {orderAmount},
                            payment_method = '{paymentMethod}',
                            order_date = '{orderDate:yyyy-MM-dd}',
                            order_time = '{orderTime:HH:mm:ss}',
                            dispatch_time = {dispatchSql},
                            customer_id = {customerId},
                            employee_id = {employeeSql},
                            staff_id = {staffSql}
                            WHERE order_no = {orderNo}";

            return iud.update(sql);
        }

        // DELETE (confirmation from IUD_Codes)
        public bool DeleteOrder(int orderNo)
        {
            string sql = $"DELETE FROM order_table WHERE order_no = {orderNo}";
            return iud.delete(sql);
        }

        // LOAD ORDERS
        public DataTable GetOrders()
        {
            string query = "SELECT * FROM order_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // LOAD CUSTOMER IDs
        public DataTable GetCustomers()
        {
            string query = "SELECT customer_id FROM customer_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // LOAD EMPLOYEE IDs (rider_table.employee_id)
        public DataTable GetEmployees()
        {
            string query = "SELECT employee_id FROM rider_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // LOAD STAFF IDs (staff_table.staff_id)
        public DataTable GetStaff()
        {
            string query = "SELECT staff_id FROM staff_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
