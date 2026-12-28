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
    public partial class ITEM_INGREDIENT : Form
    {
        ItemIngredient_Class itemIngredient = new ItemIngredient_Class();
        public ITEM_INGREDIENT()
        {
            InitializeComponent(); 
            LoadItems();
            LoadIngredients();
            LoadItemIngredients();
        }
        private void LoadItemIngredients()
        {
            dgvItemIngredient.DataSource = itemIngredient.GetItemIngredients();
        }

        private void LoadItems()
        {
            DataTable dt = itemIngredient.GetItems();
            cmbItem.DataSource = dt;
            cmbItem.DisplayMember = "name";
            cmbItem.ValueMember = "item_no";
            cmbItem.SelectedIndex = -1;
        }

        private void LoadIngredients()
        {
            DataTable dt = itemIngredient.GetIngredients();
            cmbIngredient.DataSource = dt;
            cmbIngredient.DisplayMember = "ingredient_name";
            cmbIngredient.ValueMember = "ingredient_no";
            cmbIngredient.SelectedIndex = -1;
        }

        private void ITEM_INGREDIENT_Load(object sender, EventArgs e)
        {

        }

        private void INSERBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemIngredientId.Text) ||
                cmbItem.SelectedIndex == -1 || cmbIngredient.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please enter ID and select Item & Ingredient to Insert.",
                    "Insert Message?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            bool result = itemIngredient.InsertItemIngredient(
                Convert.ToInt32(txtItemIngredientId.Text),
                Convert.ToInt32(cmbItem.SelectedValue),
                Convert.ToInt32(cmbIngredient.SelectedValue)
            );

            if (result)
            {
                MessageBox.Show("Item Ingredient Inserted Successfully");
                LoadItemIngredients();
            }
        }

        private void UPDATEBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemIngredientId.Text))
            {
                MessageBox.Show(
                    "Please select an Item Ingredient from the table to Update.",
                    "Do you what Update?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = itemIngredient.UpdateItemIngredient(
                Convert.ToInt32(txtItemIngredientId.Text),
                Convert.ToInt32(cmbItem.SelectedValue),
                Convert.ToInt32(cmbIngredient.SelectedValue)
            );

            if (result)
            {
                MessageBox.Show("Item Ingredient Updated Successfully");
                LoadItemIngredients();
            }
        }

        private void DELETEBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemIngredientId.Text))
            {
                MessageBox.Show(
                    "Please select an Item Ingredient from the table to Delete.",
                    "Delete Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = itemIngredient.DeleteItemIngredient(
                Convert.ToInt32(txtItemIngredientId.Text)
            );

            if (result)
            {
                MessageBox.Show("Item Ingredient Deleted Successfully");
                LoadItemIngredients();
            }
        }

        private void dgvItemIngredient_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvItemIngredient.Rows[e.RowIndex];

                txtItemIngredientId.Text = row.Cells["item_ingredient_id"].Value.ToString();
                cmbItem.SelectedValue = row.Cells["item_no"].Value;
                cmbIngredient.SelectedValue = row.Cells["ingredient_no"].Value;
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
