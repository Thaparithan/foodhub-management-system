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
    internal class Rider_Class : Database_connection
    {
        SqlConnection con = GetConnection();
        IUD_Codes iud = new IUD_Codes();

        // INSERT
        public bool InsertRider(int employeeId, string firstName, string middleName, string lastName,
                                string nic, string contactNo, string licenseNo,
                                string locationNo, string lane, string street, string city,
                                DateTime dob, int age)
        {
            string query = @"INSERT INTO rider_table
                            (employee_id, first_name, middle_name, last_name,
                             NIC, contact_no, license_no,
                             location_no, lane, street, city, DOB, age)
                            VALUES
                            (@employee_id, @first_name, @middle_name, @last_name,
                             @NIC, @contact_no, @license_no,
                             @location_no, @lane, @street, @city, @DOB, @age)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@employee_id", employeeId);
            cmd.Parameters.AddWithValue("@first_name", firstName);
            cmd.Parameters.AddWithValue("@middle_name", middleName);
            cmd.Parameters.AddWithValue("@last_name", lastName);
            cmd.Parameters.AddWithValue("@NIC", nic);
            cmd.Parameters.AddWithValue("@contact_no", contactNo);
            cmd.Parameters.AddWithValue("@license_no", licenseNo);
            cmd.Parameters.AddWithValue("@location_no", locationNo);
            cmd.Parameters.AddWithValue("@lane", lane);
            cmd.Parameters.AddWithValue("@street", street);
            cmd.Parameters.AddWithValue("@city", city);
            cmd.Parameters.AddWithValue("@DOB", dob);
            cmd.Parameters.AddWithValue("@age", age);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            return result > 0;
        }

        // UPDATE (confirmation from IUD_Codes)
        public bool UpdateRider(int employeeId, string firstName, string middleName, string lastName,
                                string nic, string contactNo, string licenseNo,
                                string locationNo, string lane, string street, string city,
                                DateTime dob, int age)
        {
            string sql = $@"UPDATE rider_table SET
                            first_name = '{firstName}',
                            middle_name = '{middleName}',
                            last_name = '{lastName}',
                            NIC = '{nic}',
                            contact_no = '{contactNo}',
                            license_no = '{licenseNo}',
                            location_no = '{locationNo}',
                            lane = '{lane}',
                            street = '{street}',
                            city = '{city}',
                            DOB = '{dob:yyyy-MM-dd}',
                            age = {age}
                            WHERE employee_id = {employeeId}";

            return iud.update(sql);
        }

        // DELETE (confirmation from IUD_Codes)
        public bool DeleteRider(int employeeId)
        {
            string sql = $"DELETE FROM rider_table WHERE employee_id = {employeeId}";
            return iud.delete(sql);
        }

        // LOAD RIDERS
        public DataTable GetRiders()
        {
            string query = "SELECT * FROM rider_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
