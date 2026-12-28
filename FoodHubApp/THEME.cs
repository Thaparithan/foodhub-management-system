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
    public partial class THEME : Form
    {

        Theme_Class theme = new Theme_Class();
        public THEME()
        {
            InitializeComponent();
        }
        private void LoadTheme()
        {
            dgvTheme.DataSource = theme.GetThemes();
        }

        private void THEME_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }
        private void LoadGrid()
        {
            dgvTheme.DataSource = theme.GetThemes();
        }
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtThemeId.Text))
            {
                MessageBox.Show(
                    "Please enter Theme ID to Insert.",
                    "Insert Message",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }


            bool result = theme.InsertTheme(
                Convert.ToInt32(txtThemeId.Text),
                txtColorName.Text,
                txtColorDescription.Text
            );

            if (result)
            {
                MessageBox.Show("Theme Inserted Successfully");
                LoadTheme();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtThemeId.Text))
            {
                MessageBox.Show(
                    "Please select a Theme from the table to Update.",
                    "Do you what Update?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = theme.UpdateTheme(
                Convert.ToInt32(txtThemeId.Text),
                txtColorName.Text,
                txtColorDescription.Text
            );

            if (result)
            {
                MessageBox.Show("Theme Updated Successfully");
                LoadTheme();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtThemeId.Text))
            {
                MessageBox.Show(
                    "Please select a Theme from the table to Delete.",
                    "Delete Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = theme.DeleteTheme(Convert.ToInt32(txtThemeId.Text));

            if (result)
            {
                MessageBox.Show("Theme Deleted Successfully");
                LoadTheme();
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new HOMEPAGE());
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new CUSTOMER());
        }

        private void btnOrder_Click(object sender, EventArgs e)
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

        private void dgvTheme_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                DataGridViewRow row = dgvTheme.Rows[e.RowIndex];

                txtThemeId.Text = row.Cells["theme_id"].Value.ToString();
                txtColorName.Text = row.Cells["color_name"].Value.ToString();
                txtColorDescription.Text = row.Cells["color_description"].Value.ToString();
            }
        }
    }
}
