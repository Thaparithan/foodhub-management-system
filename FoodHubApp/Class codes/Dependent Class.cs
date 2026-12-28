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
    internal class Dependent_Class : Database_connection
    {
        SqlConnection con = GetConnection();
        IUD_Codes iud = new IUD_Codes();

        // INSERT
        public bool InsertDependent(int employeeId, string dependentName,
                                    DateTime dob, string relationship)
        {
            string query = @"INSERT INTO dependent_table
                            (employee_id, dependent_name, DOB, relationship)
                            VALUES
                            (@employee_id, @dependent_name, @DOB, @relationship)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@employee_id", employeeId);
            cmd.Parameters.AddWithValue("@dependent_name", dependentName);
            cmd.Parameters.AddWithValue("@DOB", dob);
            cmd.Parameters.AddWithValue("@relationship", relationship);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            return result > 0;
        }

        public bool UpdateDependent(int employeeId, string dependentName,
                                    DateTime dob, string relationship)
        {
            string sql = $@"UPDATE dependent_table SET
                            DOB = '{dob:yyyy-MM-dd}',
                            relationship = '{relationship}'
                            WHERE employee_id = {employeeId}
                            AND dependent_name = '{dependentName}'";

            return iud.update(sql);
        }

        // DELETE (confirmation from IUD_Codes)
        public bool DeleteDependent(int employeeId, string dependentName)
        {
            string sql = $@"DELETE FROM dependent_table
                            WHERE employee_id = {employeeId}
                            AND dependent_name = '{dependentName}'";

            return iud.delete(sql);
        }

        // LOAD DEPENDENTS
        public DataTable GetDependents()
        {
            string query = "SELECT * FROM dependent_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // LOAD EMPLOYEE IDs (from rider_table)
        public DataTable GetEmployees()
        {
            string query = "SELECT employee_id FROM rider_table";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}

