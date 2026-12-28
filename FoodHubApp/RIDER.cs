using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using foodhub.Class_codes;
using foodhub.Com_codes;

namespace foodhub
{
    public partial class RIDER : Form
    {
        Rider_Class rider = new Rider_Class();
        public RIDER()
        {
            InitializeComponent();
            LoadRiders();
        }
        private void LoadRiders()
        {
            dgvRider.DataSource = rider.GetRiders();
        }

        private void RIDER_Load(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void INSERBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeId.Text))
            {
                MessageBox.Show(
                    "Please enter Employee ID to Insert.",
                    "Insert Message?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            bool result = rider.InsertRider(
                Convert.ToInt32(txtEmployeeId.Text),
                txtFirstName.Text,
                txtMiddleName.Text,
                txtLastName.Text,
                txtNIC.Text,
                txtLicenseNo.Text,
                txtLicenseNo.Text,
                txtLocationNo.Text,
                txtLane.Text,
                txtStreet.Text,
                txtCity.Text,
                dtpDOB.Value,
                Convert.ToInt32(txtAge.Text)
            );

            if (result)
            {
                MessageBox.Show("Rider Inserted Successfully");
                LoadRiders();
            }
        }

        private void UPDATEBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeId.Text))
            {
                MessageBox.Show(
                    "Please select a Rider from the table to Update.",
                    "Do you what Update?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = rider.UpdateRider(
                Convert.ToInt32(txtEmployeeId.Text),
                txtFirstName.Text,
                txtMiddleName.Text,
                txtLastName.Text,
                txtNIC.Text,
                txtLicenseNo.Text,
                txtLicenseNo.Text,
                txtLocationNo.Text,
                txtLane.Text,
                txtStreet.Text,
                txtCity.Text,
                dtpDOB.Value,
                Convert.ToInt32(txtAge.Text)
            );

            if (result)
            {
                MessageBox.Show("Rider Updated Successfully");
                LoadRiders();
            }
        }

        private void DELETEBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeId.Text))
            {
                MessageBox.Show(
                    "Please select a Rider from the table to Delete.",
                    "Delete Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = rider.DeleteRider(
                Convert.ToInt32(txtEmployeeId.Text)
            );

            if (result)
            {
                MessageBox.Show("Rider Deleted Successfully");
                LoadRiders();
            }
        }

        private void dgvRider_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRider.Rows[e.RowIndex];

                txtEmployeeId.Text = row.Cells["employee_id"].Value.ToString();
                txtFirstName.Text = row.Cells["first_name"].Value.ToString();
                txtMiddleName.Text = row.Cells["middle_name"].Value?.ToString();
                txtLastName.Text = row.Cells["last_name"].Value.ToString();
                txtNIC.Text = row.Cells["NIC"].Value.ToString();
                txtLicenseNo.Text = row.Cells["contact_no"].Value.ToString();
                txtLicenseNo.Text = row.Cells["license_no"].Value.ToString();
                txtLocationNo.Text = row.Cells["location_no"].Value?.ToString();
                txtLane.Text = row.Cells["lane"].Value?.ToString();
                txtStreet.Text = row.Cells["street"].Value?.ToString();
                txtCity.Text = row.Cells["city"].Value?.ToString();
                dtpDOB.Value = Convert.ToDateTime(row.Cells["DOB"].Value);
                txtAge.Text = row.Cells["age"].Value.ToString();
            }
        }

        private void HOMEBTN_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new HOMEPAGE());
        }

        private void CUSTOMERBTN_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new CUSTOMER());
        }

        private void ORDERBTN_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new ORDER());
        }

        private void ITEMBTN_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new ITEM());
        }

        private void INGREDIANTBTN_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new INGREDIANT());
        }

        private void RIDERBTN_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new RIDER());
        }

        private void DEPENDENTBTN_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new DEPENDENT());
        }

        private void RIDERASSINGNMENTBTN_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new RIDER_ASSINGNMENT());
        }

        private void BIKEBTN_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new BIKE());
        }

        private void THEMEBTN_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new THEME());
        }

        private void ORDERITEMBTN_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new ORDER_ITEM());
        }

        private void RIDER_Load_1(object sender, EventArgs e)
        {

        }

        private void ITEMINGREDIENTBTN_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new ITEM_INGREDIENT());
        }

        private void STAFFBTN_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new STAFF());
        }
    }
}
