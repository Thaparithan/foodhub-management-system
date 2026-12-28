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
    public partial class RIDER_ASSINGNMENT : Form
    {
        RiderAssignment_Class assignment = new RiderAssignment_Class();
        public RIDER_ASSINGNMENT()
        {
            InitializeComponent();
            LoadRiders();
            LoadBikes();
            LoadAssignments();
        }
        private void LoadAssignments()
        {
            dgvAssignment.DataSource = assignment.GetAssignments();
        }

        private void LoadRiders()
        {
            DataTable dt = assignment.GetRiders();
            cmbEmployeeId.DataSource = dt;
            cmbEmployeeId.DisplayMember = "employee_id";
            cmbEmployeeId.ValueMember = "employee_id";
            cmbEmployeeId.SelectedIndex = -1;
        }

        private void LoadBikes()
        {
            DataTable dt = assignment.GetBikes();
            cmbBikeNo.DataSource = dt;
            cmbBikeNo.DisplayMember = "bike_no";
            cmbBikeNo.ValueMember = "bike_no";
            cmbBikeNo.SelectedIndex = -1;
        }

        private void RIDER_ASSINGNMENT_Load(object sender, EventArgs e)
        {

        }

        private void INSERBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAssignmentId.Text) ||
               cmbEmployeeId.SelectedIndex == -1 ||
               cmbBikeNo.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please enter Assignment ID and select Rider & Bike to Insert.",
                    "Insert Message?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            bool result = assignment.InsertAssignment(
                Convert.ToInt32(txtAssignmentId.Text),
                dtpAssignDate.Value,
                Convert.ToInt32(txtStartMeter.Text),
                Convert.ToInt32(txtEndMeter.Text),
                Convert.ToInt32(cmbEmployeeId.SelectedValue),
                cmbBikeNo.SelectedValue.ToString()
            );

            if (result)
            {
                MessageBox.Show("Rider Assignment Inserted Successfully");
                LoadAssignments();
            }
        }

        private void UPDATEBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAssignmentId.Text))
            {
                MessageBox.Show(
                    "Please select an Assignment from the table to Update.",
                    "Do you what Update?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = assignment.UpdateAssignment(
                Convert.ToInt32(txtAssignmentId.Text),
                dtpAssignDate.Value,
                Convert.ToInt32(txtStartMeter.Text),
                Convert.ToInt32(txtEndMeter.Text),
                Convert.ToInt32(cmbEmployeeId.SelectedValue),
                cmbBikeNo.SelectedValue.ToString()
            );

            if (result)
            {
                MessageBox.Show("Rider Assignment Updated Successfully");
                LoadAssignments();
            }
        }

        private void DELETEBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAssignmentId.Text))
            {
                MessageBox.Show(
                    "Please select an Assignment from the table to Delete.",
                    "Delete Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = assignment.DeleteAssignment(
                Convert.ToInt32(txtAssignmentId.Text)
            );

            if (result)
            {
                MessageBox.Show("Rider Assignment Deleted Successfully");
                LoadAssignments();
            }
        }

        private void dgvAssignment_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAssignment.Rows[e.RowIndex];

                txtAssignmentId.Text = row.Cells["assignment_id"].Value.ToString();
                dtpAssignDate.Value = Convert.ToDateTime(row.Cells["assign_date"].Value);
                txtStartMeter.Text = row.Cells["start_meter"].Value.ToString();
                txtEndMeter.Text = row.Cells["end_meter"].Value.ToString();
                cmbEmployeeId.SelectedValue = row.Cells["employee_id"].Value;
                cmbBikeNo.SelectedValue = row.Cells["bike_no"].Value;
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
