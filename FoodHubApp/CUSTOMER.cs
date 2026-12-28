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
    public partial class CUSTOMER : Form
    {
        Customer_Class customer = new Customer_Class();
        public CUSTOMER()
        {
            InitializeComponent();
            LoadCustomer();
        }
        private void LoadCustomer()
        {
            dgvCustomer.DataSource = customer.GetCustomers();
        }

        private void CUSTOMER_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerId.Text))
            {
                MessageBox.Show(
                    "Please select a Customer from the table to Delete.",
                    "Delete Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = customer.DeleteCustomer(Convert.ToInt32(txtCustomerId.Text));

            if (result)
            {
                MessageBox.Show("Customer Deleted Successfully");
                LoadCustomer();
            }
        }
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerId.Text))
            {
                MessageBox.Show(
                    "Please enter Customer ID to Insert.",
                    "Insert Message?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            bool result = customer.InsertCustomer(
                Convert.ToInt32(txtCustomerId.Text),
                txtCustomerName.Text,
                dtpDOB.Value,
                txtNIC.Text,
                txtContactNo.Text,
                txtLocationNo.Text,
                txtLane.Text,
                txtStreet.Text,
                txtCity.Text
            );

            if (result)
            {
                MessageBox.Show("Customer Inserted Successfully");
                LoadCustomer();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerId.Text))
            {
                MessageBox.Show(
                    "Please select a Customer from the table to Update.",
                    "Do you what Update?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = customer.UpdateCustomer(
                Convert.ToInt32(txtCustomerId.Text),
                txtCustomerName.Text,
                dtpDOB.Value,
                txtNIC.Text,
                txtContactNo.Text,
                txtLocationNo.Text,
                txtLane.Text,
                txtStreet.Text,
                txtCity.Text
            );

            if (result)
            {
                MessageBox.Show("Customer Updated Successfully");
                LoadCustomer();
            }
        }

        private void dgvCustomer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomer.Rows[e.RowIndex];

                txtCustomerId.Text = row.Cells["customer_id"].Value.ToString();
                txtCustomerName.Text = row.Cells["customer_name"].Value.ToString();
                txtNIC.Text = row.Cells["NIC"].Value.ToString();
                txtContactNo.Text = row.Cells["contact_no"].Value.ToString();
                txtLocationNo.Text = row.Cells["location_no"].Value?.ToString();
                txtLane.Text = row.Cells["lane"].Value?.ToString();
                txtStreet.Text = row.Cells["street"].Value?.ToString();
                txtCity.Text = row.Cells["city"].Value?.ToString();
                dtpDOB.Value = Convert.ToDateTime(row.Cells["DOB"].Value);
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
