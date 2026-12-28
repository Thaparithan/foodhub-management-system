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
    public partial class DEPENDENT : Form
    {
        Dependent_Class dependent = new Dependent_Class();
        public DEPENDENT()
        {
            InitializeComponent();
            LoadEmployees();
            LoadDependents();
        }
        private void LoadDependents()
        {
            dgvDependent.DataSource = dependent.GetDependents();
        }

        private void LoadEmployees()
        {
            DataTable dt = dependent.GetEmployees();
            cmbEmployeeId.DataSource = dt;
            cmbEmployeeId.DisplayMember = "employee_id";
            cmbEmployeeId.ValueMember = "employee_id";
            cmbEmployeeId.SelectedIndex = -1;
        }

        private void DEPENDENT_Load(object sender, EventArgs e)
        {

        }

        private void INSERBTN_Click(object sender, EventArgs e)
        {
            if (cmbEmployeeId.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtDependentName.Text))
            {
                MessageBox.Show(
                    "Please select Employee ID and enter Dependent Name to Insert.",
                    "Insert Message?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            bool result = dependent.InsertDependent(
                Convert.ToInt32(cmbEmployeeId.SelectedValue),
                txtDependentName.Text,
                dtpDOB.Value,
                txtRelationship.Text
            );

            if (result)
            {
                MessageBox.Show("Dependent Inserted Successfully");
                LoadDependents();
            }
        }

        private void UPDATEBTN_Click(object sender, EventArgs e)
        {
            if (cmbEmployeeId.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtDependentName.Text))
            {
                MessageBox.Show(
                    "Please select a Dependent from the table to Update.",
                    "Do you what Update?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = dependent.UpdateDependent(
                Convert.ToInt32(cmbEmployeeId.SelectedValue),
                txtDependentName.Text,
                dtpDOB.Value,
                txtRelationship.Text
            );

            if (result)
            {
                MessageBox.Show("Dependent Updated Successfully");
                LoadDependents();
            }
        }

        private void DELETEBTN_Click(object sender, EventArgs e)
        {
            if (cmbEmployeeId.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtDependentName.Text))
            {
                MessageBox.Show(
                    "Please select a Dependent from the table to Delete.",
                    "Delete Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = dependent.DeleteDependent(
                Convert.ToInt32(cmbEmployeeId.SelectedValue),
                txtDependentName.Text
            );

            if (result)
            {
                MessageBox.Show("Dependent Deleted Successfully");
                LoadDependents();
            }
        }

        private void dgvDependent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDependent.Rows[e.RowIndex];

                cmbEmployeeId.SelectedValue = row.Cells["employee_id"].Value;
                txtDependentName.Text = row.Cells["dependent_name"].Value.ToString();
                dtpDOB.Value = Convert.ToDateTime(row.Cells["DOB"].Value);
                txtRelationship.Text = row.Cells["relationship"].Value.ToString();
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
