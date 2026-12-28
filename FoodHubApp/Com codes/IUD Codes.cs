using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using foodhub.Com_codes;

namespace foodhub.Com_codes
{
    internal class IUD_Codes : Database_connection
    {
        private SqlConnection conn = GetConnection();

        //INSERT//
        internal bool insert(string sql)
        {
            bool ret = false;

            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(sql, conn);
                int affectedRows = cmd.ExecuteNonQuery();

                if (affectedRows > 0)
                {
                    ret = true;
                }
                else
                {
                    MessageBox.Show("Please Contact System Administrator");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return ret;
        }

        //UPDATE//
        internal bool update(string sql)
        {
            bool ret = false;

            try
            {
                if (MessageBox.Show("Do you want to Update ?", "Update Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    int affectedRows = cmd.ExecuteNonQuery();

                    if (affectedRows > 0)
                    {
                        ret = true;
                    }
                    else
                    {
                        MessageBox.Show("Please Contact System Administrator");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return ret;
        }

        //DELETE//
        internal bool delete(string sql)
        {
            bool ret = false;

            try
            {
                if (MessageBox.Show("Do you want to Delete ?", "Delete Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    int affectedRows = cmd.ExecuteNonQuery();

                    if (affectedRows > 0)
                    {
                        ret = true;
                    }
                    else
                    {
                        MessageBox.Show("Please Contact System Administrator");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return ret;
        }

        //GRID VIEW//

        internal void view(string sql, DataGridView loadTable)
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                loadTable.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //GET DATA//
        internal DataTable GetData(string sql)
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}

