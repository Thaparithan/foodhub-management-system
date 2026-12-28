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
    public partial class INGREDIANT : Form
    {
        Ingredient_Class ingredient = new Ingredient_Class();
        public INGREDIANT()
        {
            InitializeComponent();
            LoadIngredient();
        }
        private void LoadIngredient()
        {
            dgvIngredient.DataSource = ingredient.GetIngredients();
        }

        private void INGREDIANT_Load(object sender, EventArgs e)
        {

        }

        private void INSERBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIngredientNo.Text))
            {
                MessageBox.Show(
                    "Please enter Ingredient No to Insert.",
                    "Insert Message?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            bool result = ingredient.InsertIngredient(
                Convert.ToInt32(txtIngredientNo.Text),
                txtIngredientName.Text
            );

            if (result)
            {
                MessageBox.Show("Ingredient Inserted Successfully");
                LoadIngredient();
            }
        }

        private void UPDATEBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIngredientNo.Text))
            {
                MessageBox.Show(
                    "Please select an Ingredient from the table to Update.",
                    "Do you what Update?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = ingredient.UpdateIngredient(
                Convert.ToInt32(txtIngredientNo.Text),
                txtIngredientName.Text
            );

            if (result)
            {
                MessageBox.Show("Ingredient Updated Successfully");
                LoadIngredient();
            }
        }

        private void DELETEBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIngredientNo.Text))
            {
                MessageBox.Show(
                    "Please select an Ingredient from the table to Delete.",
                    "Delete Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = ingredient.DeleteIngredient(
                Convert.ToInt32(txtIngredientNo.Text)
            );

            if (result)
            {
                MessageBox.Show("Ingredient Deleted Successfully");
                LoadIngredient();
            }


        }

        private void dgvIngredient_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvIngredient.Rows[e.RowIndex];

                txtIngredientNo.Text = row.Cells["ingredient_no"].Value.ToString();
                txtIngredientName.Text = row.Cells["ingredient_name"].Value.ToString();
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
