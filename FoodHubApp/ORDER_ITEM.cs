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
    public partial class ORDER_ITEM : Form
    {
        OrderItem_Class orderItem = new OrderItem_Class();
        public ORDER_ITEM()
        {
            InitializeComponent();
            LoadOrders();
            LoadItems();
            LoadOrderItems();
        }
        private void LoadOrderItems()
        {
            dgvOrderItem.DataSource = orderItem.GetOrderItems();
        }

        private void LoadOrders()
        {
            DataTable dt = orderItem.GetOrders();
            cmbOrderNo.DataSource = dt;
            cmbOrderNo.DisplayMember = "order_no";
            cmbOrderNo.ValueMember = "order_no";
            cmbOrderNo.SelectedIndex = -1;
        }

        private void LoadItems()
        {
            DataTable dt = orderItem.GetItems();
            cmbItem.DataSource = dt;
            cmbItem.DisplayMember = "name";
            cmbItem.ValueMember = "item_no";
            cmbItem.SelectedIndex = -1;
        }

        private void ORDER_ITEM_Load(object sender, EventArgs e)
        {

        }

        private void INSERBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrderItemId.Text) ||
                cmbOrderNo.SelectedIndex == -1 ||
                cmbItem.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show(
                    "Please enter ID, select Order No & Item and enter Quantity to Insert.",
                    "Insert Message?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            int qty;
            if (!int.TryParse(txtQuantity.Text, out qty))
            {
                MessageBox.Show(
                    "Please enter valid Quantity.",
                    "Insert Message?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            bool result = orderItem.InsertOrderItem(
                Convert.ToInt32(txtOrderItemId.Text),
                Convert.ToInt32(cmbOrderNo.SelectedValue),
                Convert.ToInt32(cmbItem.SelectedValue),
                qty
            );

            if (result)
            {
                MessageBox.Show("Order Item Inserted Successfully");
                LoadOrderItems();
            }
        }

        private void UPDATEBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrderItemId.Text))
            {
                MessageBox.Show(
                    "Please select an Order Item from the table to Update.",
                    "Do you what Update?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            int qty;
            if (!int.TryParse(txtQuantity.Text, out qty))
            {
                MessageBox.Show(
                    "Please enter valid Quantity.",
                    "Update Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = orderItem.UpdateOrderItem(
                Convert.ToInt32(txtOrderItemId.Text),
                Convert.ToInt32(cmbOrderNo.SelectedValue),
                Convert.ToInt32(cmbItem.SelectedValue),
                qty
            );

            if (result)
            {
                MessageBox.Show("Order Item Updated Successfully");
                LoadOrderItems();
            }
        }

        private void DELETEBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrderItemId.Text))
            {
                MessageBox.Show(
                    "Please select an Order Item from the table to Delete.",
                    "Delete Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = orderItem.DeleteOrderItem(
                Convert.ToInt32(txtOrderItemId.Text)
            );

            if (result)
            {
                MessageBox.Show("Order Item Deleted Successfully");
                LoadOrderItems();
            }
        }

        private void dgvOrderItem_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvOrderItem.Rows[e.RowIndex];

                txtOrderItemId.Text = row.Cells["order_item_id"].Value.ToString();
                cmbOrderNo.SelectedValue = row.Cells["order_no"].Value;
                cmbItem.SelectedValue = row.Cells["item_no"].Value;
                txtQuantity.Text = row.Cells["quantity"].Value.ToString();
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
            FormNavigator.OpenForm(this, new HOMEPAGE());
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
