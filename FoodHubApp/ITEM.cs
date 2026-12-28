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
    public partial class ITEM : Form
    {
        Item_Class item = new Item_Class();

        public ITEM()
        {
            InitializeComponent();
            LoadItem();
        }
        private void LoadItem()
        {
            dgvItem.DataSource = item.GetItems();
        }

        private void ITEM_Load(object sender, EventArgs e)
        {

        }

        private void INSERBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemNo.Text))
            {
                MessageBox.Show(
                    "Please enter Item No to Insert.",
                    "Insert Message?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            decimal price;
            if (!decimal.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show(
                    "Please enter valid Price.",
                    "Insert Message?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            bool result = item.InsertItem(
                Convert.ToInt32(txtItemNo.Text),
                txtItemName.Text,
                txtCategory.Text,
                price
            );

            if (result)
            {
                MessageBox.Show("Item Inserted Successfully");
                LoadItem();
            }
        }

        private void UPDATEBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemNo.Text))
            {
                MessageBox.Show(
                    "Please select an Item from the table to Update.",
                    "Do you what Update?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            decimal price;
            if (!decimal.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show(
                    "Please enter valid Price.",
                    "Update Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = item.UpdateItem(
                Convert.ToInt32(txtItemNo.Text),
                txtItemName.Text,
                txtCategory.Text,
                price
            );

            if (result)
            {
                MessageBox.Show("Item Updated Successfully");
                LoadItem();
            }
        }

        private void DELETEBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemNo.Text))
            {
                MessageBox.Show(
                    "Please select an Item from the table to Delete.",
                    "Delete Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = item.DeleteItem(Convert.ToInt32(txtItemNo.Text));

            if (result)
            {
                MessageBox.Show("Item Deleted Successfully");
                LoadItem();
            }
        }

        private void dgvItem_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvItem.Rows[e.RowIndex];

                txtItemNo.Text = row.Cells["item_no"].Value.ToString();
                txtItemName.Text = row.Cells["name"].Value.ToString();
                txtCategory.Text = row.Cells["category"].Value.ToString();
                txtPrice.Text = row.Cells["price"].Value.ToString();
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
