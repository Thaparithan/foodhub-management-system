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
    public partial class BIKE : Form
    {

        Bike_Class bike = new Bike_Class();
        public BIKE()
        {
            InitializeComponent();
            LoadThemes();
            LoadBike();
        }


        private void LoadBike()
        {
            dgvBike.DataSource = bike.GetBikes();
        }
        private void LoadThemes()
        {
            Theme_Class theme = new Theme_Class();
            DataTable dt = theme.GetThemes();

            cmbTheme.DataSource = dt;
            cmbTheme.DisplayMember = "color_name";  
            cmbTheme.ValueMember = "theme_id";       
            cmbTheme.SelectedIndex = -1;
        }


        private void BIKE_Load(object sender, EventArgs e)
        {

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbTheme.Text))
            {
                MessageBox.Show(
                    "Please select a Theme from the table to Insert.",
                    "Insert Message?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            bool result = bike.InsertBike(
                txtBikeNo.Text,
                txtBrand.Text,
                txtModel.Text,
                txtEngineNo.Text,
                dtpRegisterDate.Value,
                Convert.ToInt32(cmbTheme.SelectedValue)
            );

            if (result)
            {
                MessageBox.Show("Bike Inserted Successfully");
                LoadBike();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBikeNo.Text))
            {
                MessageBox.Show(
                    "Please select a Bike from the table to Update.",
                    "Do you what Update?",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = bike.UpdateBike(
                txtBikeNo.Text,
                txtBrand.Text,
                txtModel.Text,
                txtEngineNo.Text,
                dtpRegisterDate.Value,
                Convert.ToInt32(cmbTheme.SelectedValue)
            );

            if (result)
            {
                MessageBox.Show("Bike Updated Successfully");
                LoadBike();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBikeNo.Text))
            {
                MessageBox.Show(
                    "Please select a Bike from the table to Delete.",
                    "Delete Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool result = bike.DeleteBike(txtBikeNo.Text);

            if (result)
            {
                MessageBox.Show("Bike Deleted Successfully");
                LoadBike();
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new HOMEPAGE());
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormNavigator.Logout(this);
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new STAFF());
        }

        private void btnOrderItem_Click(object sender, EventArgs e)
        {
            FormNavigator. OpenForm (this, new ORDER());
        }

        private void btnTheme_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new THEME());
        }

        private void btnRiderAssign_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new RIDER_ASSINGNMENT());
        }

        private void btnDependent_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new DEPENDENT());
        }

        private void btnRider_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new RIDER());
        }

        private void btnIngredient_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new INGREDIANT());
        }

        private void btnItem_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new ITEM());
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new ORDER());
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            FormNavigator.OpenForm(this, new CUSTOMER());
        }

        private void dgvBike_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                DataGridViewRow row = dgvBike.Rows[e.RowIndex];

                txtBikeNo.Text = row.Cells["bike_no"].Value.ToString();
                txtBrand.Text = row.Cells["brand"].Value.ToString();
                txtModel.Text = row.Cells["model"].Value.ToString();
                txtEngineNo.Text = row.Cells["engine_no"].Value.ToString();
                dtpRegisterDate.Value = Convert.ToDateTime(row.Cells["register_date"].Value);
                cmbTheme.SelectedValue = row.Cells["theme_id"].Value;
            }
        }
    }
    }

