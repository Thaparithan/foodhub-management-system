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
    public partial class ORDER : Form
    {
        Order_Class order = new Order_Class();
        public ORDER()
        {
            InitializeComponent();
            LoadCustomerIds();
            LoadEmployeeIds();
            LoadStaffIds();
            LoadOrders();
        }
        private void LoadOrders()
        {
            dgvOrder.DataSource = order.GetOrders();
        }

        private void LoadCustomerIds()
        {
            DataTable dt = order.GetCustomers();
            cmbCustomerId.DataSource = dt;
            cmbCustomerId.DisplayMember = "customer_id";
            cmbCustomerId.ValueMember = "customer_id";
            cmbCustomerId.SelectedIndex = -1;
        }

        private void LoadEmployeeIds()
        {
            DataTable dt = order.GetEmployees();
            cmbEmployeeId.DataSource = dt;
            cmbEmployeeId.DisplayMember = "employee_id";
            cmbEmployeeId.ValueMember = "employee_id";
            cmbEmployeeId.SelectedIndex = -1;
        }

        private void LoadStaffIds()
        {
            DataTable dt = order.GetStaff();
            cmbStaffId.DataSource = dt;
            cmbStaffId.DisplayMember = "staff_id";
            cmbStaffId.ValueMember = "staff_id";
            cmbStaffId.SelectedIndex = -1;
        }

        private void ORDER_Load(object sender, EventArgs e)
        {

        }

        private void INSERBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrderNo.Text) || cmbCustomerId.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please enter Order No and select Customer ID to Insert.",
                    "Insert Message?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtOrderAmount.Text, out amount))
            {
                MessageBox.Show(
                    "Please enter valid Order Amount.",
                    "Insert Message?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            int? empId = (cmbEmployeeId.SelectedIndex == -1) ? (int?)null : Convert.ToInt32(cmbEmployeeId.SelectedValue);
            int? staffId = (cmbStaffId.SelectedIndex == -1) ? (int?)null : Convert.ToInt32(cmbStaffId.SelectedValue);

            bool result = order.InsertOrder(
                Convert.ToInt32(txtOrderNo.Text),
                txtOrderStatus.Text,
                amount,
                txtPaymentMethod.Text,
                dtpOrderDate.Value,
                dtpOrderTime.Value,
                dtpDispatchTime.Value,
                Convert.ToInt32(cmbCustomerId.SelectedValue),
                empId,
                staffId
            );

            if (result)
            {
                MessageBox.Show("Order Inserted Successfully");
                LoadOrders();
            }
        }

        private void UPDATEBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrderNo.Text))
            {
                MessageBox.Show(
                    "Please select an Order from the table to Update.",
                    "Do you what Update?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtOrderAmount.Text, out amount))
            {
                MessageBox.Show(
                    "Please enter valid Order Amount.",
                    "Update Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (cmbCustomerId.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select Customer ID to Update.",
                    "Update Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            int? empId = (cmbEmployeeId.SelectedIndex == -1) ? (int?)null : Convert.ToInt32(cmbEmployeeId.SelectedValue);
            int? staffId = (cmbStaffId.SelectedIndex == -1) ? (int?)null : Convert.ToInt32(cmbStaffId.SelectedValue);

            bool result = order.UpdateOrder(
                Convert.ToInt32(txtOrderNo.Text),
                txtOrderStatus.Text,
                amount,
                txtPaymentMethod.Text,
                dtpOrderDate.Value,
                dtpOrderTime.Value,
                dtpDispatchTime.Value,
                Convert.ToInt32(cmbCustomerId.SelectedValue),
                empId,
                staffId
            );

            if (result)
            {
                MessageBox.Show("Order Updated Successfully");
                LoadOrders();
            }
        }

        private void DELETEBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrderNo.Text))
            {
                MessageBox.Show(
                    "Please select an Order from the table to Delete.",
                    "Delete Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = order.DeleteOrder(Convert.ToInt32(txtOrderNo.Text));

            if (result)
            {
                MessageBox.Show("Order Deleted Successfully");
                LoadOrders();
            }
        }

        private void dgvOrder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvOrder.Rows[e.RowIndex];

                txtOrderNo.Text = row.Cells["order_no"].Value.ToString();
                txtOrderStatus.Text = row.Cells["order_status"].Value.ToString();
                txtOrderAmount.Text = row.Cells["order_amount"].Value.ToString();
                txtPaymentMethod.Text = row.Cells["payment_method"].Value.ToString();

                dtpOrderDate.Value = Convert.ToDateTime(row.Cells["order_date"].Value);

                DateTime ot;
                if (DateTime.TryParse(row.Cells["order_time"].Value.ToString(), out ot))
                    dtpOrderTime.Value = ot;

                if (row.Cells["dispatch_time"].Value != DBNull.Value)
                {
                    DateTime dt;
                    if (DateTime.TryParse(row.Cells["dispatch_time"].Value.ToString(), out dt))
                        dtpDispatchTime.Value = dt;
                }

                cmbCustomerId.SelectedValue = row.Cells["customer_id"].Value;

                if (row.Cells["employee_id"].Value == DBNull.Value)
                    cmbEmployeeId.SelectedIndex = -1;
                else
                    cmbEmployeeId.SelectedValue = row.Cells["employee_id"].Value;

                if (row.Cells["staff_id"].Value == DBNull.Value)
                    cmbStaffId.SelectedIndex = -1;
                else
                    cmbStaffId.SelectedValue = row.Cells["staff_id"].Value;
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
