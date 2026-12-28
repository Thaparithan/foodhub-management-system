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
    internal class Staff_Class : Database_connection
    {
        SqlConnection con = GetConnection();
        IUD_Codes iud = new IUD_Codes();

        // INSERT
        public bool InsertStaff(int staffId, string staffName, string contact, string email, string password)
        {
            string query = @"INSERT INTO staff_table
                             (staff_id, staffname, email, contact, password)
                             VALUES (@staff_id, @staffname, @email, @contact, @password)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@staff_id", staffId);
            cmd.Parameters.AddWithValue("@staffname", staffName);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@contact", contact);
            cmd.Parameters.AddWithValue("@password", password);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            return result > 0;
        }

        // UPDATE (confirmation from IUD_Codes)
        public bool UpdateStaff(int staffId, string staffName, string contact, string email, string password)
        {
            string sql = $@"UPDATE staff_table SET
                            staffname = '{staffName}',
                            email = '{email}',
                            contact = '{contact}',
                            password = '{password}'
                            WHERE staff_id = {staffId}";

            return iud.update(sql);
        }

        // DELETE (confirmation from IUD_Codes)
        public bool DeleteStaff(int staffId)
        {
            string sql = $"DELETE FROM staff_table WHERE staff_id = {staffId}";
            return iud.delete(sql);
        }

        // LOAD STAFF
        public DataTable GetStaff()
        {
            string query = "SELECT * FROM staff_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
