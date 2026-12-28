using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using foodhub.Com_codes;

namespace foodhub
{
    public partial class LOGINPAGE : Form
    {
        public LOGINPAGE()
        {
            InitializeComponent();
        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void LOGINBTN_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please enter Username and Password");
                return;
            }

            IUD_Codes iud = new IUD_Codes();

            string sql = "SELECT * FROM staff_table WHERE " +
                         "staff_id='" + txtUsername.Text + "' AND " +
                         "password='" + txtPassword.Text + "'";

            DataTable dt = iud.GetData(sql);

            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Login Successful");
                //ghbvgybvbgh//

                HOMEPAGE hp = new HOMEPAGE();
                hp.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password");
                txtPassword.Text = "";
                txtPassword.Focus();
            }
        }

        private void FORGETPASSBTN_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Contect Your IT Department");
        }
    }
}
