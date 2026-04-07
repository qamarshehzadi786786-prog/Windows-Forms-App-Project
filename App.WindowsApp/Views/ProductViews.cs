using App.core.Contracts;
using App.core.Models;
using App.core.Utilities;
using App.WindowsApp.Forms;
using System;
using System.Windows.Forms;
using App.core.Services;

namespace App.WindowsApp.Views
{
    public partial class ProductViews : UserControl
    {
        IProductService _productService = new InMemoryProductService();
        BindingSource _dgvBindingSource = new BindingSource();

        //public ProductViews() : this(new ProductService())
        //{
        //}




        public ProductViews(IProductService _ser)
        {
            _productService = _ser;
            InitializeComponent();
            dgvProducts.DataSource = _dgvBindingSource;
        }

        private void LoadData()
        {
            _dgvBindingSource.DataSource = null;
            _dgvBindingSource.DataSource = _productService.GetAll();
        }

        private void tblProducts_Load(object sender, EventArgs e)
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("--ALL--");
            cmbCategory.Items.AddRange(Enum.GetNames(typeof(ProductCategoryEnum)));
            cmbCategory.SelectedIndex = 0;

            cmbStackStatus.Items.Clear();
            cmbStackStatus.Items.Add("--ALL--");
            cmbStackStatus.Items.AddRange(Enum.GetNames(typeof(ProductStatusEnum)));
            cmbStackStatus.SelectedIndex = 0;

            if (_productService == null) return;

            LoadData();
        }

        private void tsbAdd_Click(object sender, EventArgs e)
        {
            ProductForm form = new ProductForm(ProductFormModeEnum.Add, null);

            if (form.ShowDialog() == DialogResult.OK)
            {
                if (form.Tag is Product p)
                {
                    _productService.Add(p);
                    LoadData();
                }
            }
        }

        private void tsbEdit_Click(object sender, EventArgs e)
        {

            if (_dgvBindingSource.Current is not Product selected) return;

            ProductForm form = new ProductForm(ProductFormModeEnum.Edit, selected);

            if (form.ShowDialog() == DialogResult.OK)
            {
                if (form.Tag is Product updated)
                {
                    _productService.Update(updated);
                    LoadData();
                }
            }
        }

        private void tsbView_Click(object sender, EventArgs e)
        {

            if (_dgvBindingSource.Current is not Product selected) return;

            ProductForm form = new ProductForm(ProductFormModeEnum.View, selected);
            form.ShowDialog();
        }

        
    }
}