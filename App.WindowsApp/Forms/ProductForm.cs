using App.core.Models;
using App.core.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App.WindowsApp.Forms
{
    public partial class ProductForm : Form
    {
        public ProductForm(ProductFormModeEnum mode, Product? p)
        {
            InitializeComponent();

            numPrice.Maximum = Decimal.MaxValue;
            numStock.Maximum = Int32.MaxValue;

            cmbCategory.Items.Clear();
            cmbCategory.DataSource = Enum.GetValues(typeof(ProductCategoryEnum));
            cmbCategory.SelectedIndex = 0;

            cmbStatus.Items.Clear();
            cmbStatus.DataSource = (Enum.GetValues(typeof(ProductStatusEnum)));
            cmbStatus.SelectedIndex = 0;

            if (mode == ProductFormModeEnum.Edit)
            {
                btnSave.Text = "Update";

            }
            else if (mode == ProductFormModeEnum.View)
            {
                btnSave.Visible = false;

            }

            if (mode == ProductFormModeEnum.Edit || mode == ProductFormModeEnum.View)
            {
                if (p != null)
                {
                    txtID.Text = p.Id.ToString();
                    txtName.Text = p.Name;
                    cmbCategory.SelectedItem = p.Category;
                    cmbStatus.SelectedItem = p.Status;
                    numPrice.Value = p.Price;
                    numStock.Value = p.Stock;

                }


            }


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblCategory_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Product p = new Product
            {
                Id = txtID.Text,
                Name = txtName.Text,
                Category = (ProductCategoryEnum)cmbCategory.SelectedItem!,
                Status = (ProductStatusEnum)cmbStatus.SelectedItem!,
                Price = numPrice.Value,
                Stock = (int)numStock.Value
            };

            this.Tag = p;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}