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
    internal class RiderAssignment_Class : Database_connection
    {
        SqlConnection con = GetConnection();
        IUD_Codes iud = new IUD_Codes();

        // INSERT
        public bool InsertAssignment(int assignmentId, DateTime assignDate,
                                     int startMeter, int endMeter,
                                     int employeeId, string bikeNo)
        {
            string query = @"INSERT INTO rider_assignment_table
                             (assignment_id, assign_date, start_meter, end_meter, employee_id, bike_no)
                             VALUES (@assignment_id, @assign_date, @start_meter, @end_meter, @employee_id, @bike_no)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@assignment_id", assignmentId);
            cmd.Parameters.AddWithValue("@assign_date", assignDate);
            cmd.Parameters.AddWithValue("@start_meter", startMeter);
            cmd.Parameters.AddWithValue("@end_meter", endMeter);
            cmd.Parameters.AddWithValue("@employee_id", employeeId);
            cmd.Parameters.AddWithValue("@bike_no", bikeNo);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            return result > 0;
        }

        // UPDATE (confirmation from IUD_Codes)
        public bool UpdateAssignment(int assignmentId, DateTime assignDate,
                                     int startMeter, int endMeter,
                                     int employeeId, string bikeNo)
        {
            string sql = $@"UPDATE rider_assignment_table SET
                            assign_date = '{assignDate:yyyy-MM-dd}',
                            start_meter = {startMeter},
                            end_meter = {endMeter},
                            employee_id = {employeeId},
                            bike_no = '{bikeNo}'
                            WHERE assignment_id = {assignmentId}";

            return iud.update(sql);
        }

        // DELETE (confirmation from IUD_Codes)
        public bool DeleteAssignment(int assignmentId)
        {
            string sql = $"DELETE FROM rider_assignment_table WHERE assignment_id = {assignmentId}";
            return iud.delete(sql);
        }

        // LOAD ASSIGNMENTS
        public DataTable GetAssignments()
        {
            string query = "SELECT * FROM rider_assignment_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // LOAD RIDERS
        public DataTable GetRiders()
        {
            string query = "SELECT employee_id FROM rider_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // LOAD BIKES
        public DataTable GetBikes()
        {
            string query = "SELECT bike_no FROM bike_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}

