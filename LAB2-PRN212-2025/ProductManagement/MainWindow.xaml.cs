using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BusinessObjects.Models;
using Services.Implementations;
using Services.Interfaces;

namespace WPFApp
{
    public partial class MainWindow : Window
    {
        private readonly IProductService _productService = new ProductService();
        private readonly ICategoryService _categoryService = new CategoryService();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCategories();
            LoadProducts();
        }

        private void LoadCategories()
        {
            var cats = _categoryService.GetCategories();
            cboCategory.ItemsSource = cats;
            cboCategory.DisplayMemberPath = "CategoryName";
            cboCategory.SelectedValuePath = "CategoryId";
            if (cats.Any()) cboCategory.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            dgData.ItemsSource = _productService.GetProducts();
        }

        private void dgData_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgData.SelectedItem is Product p)
            {
                txtProductID.Text = p.ProductId.ToString();
                txtProductName.Text = p.ProductName;
                txtPrice.Text = p.Price.ToString();
                txtUnitsInStock.Text = p.UnitsInStock.ToString();
                cboCategory.SelectedValue = p.CategoryId;
            }
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text)) { MessageBox.Show("Product name required"); return; }
            if (!decimal.TryParse(txtPrice.Text, out var price)) { MessageBox.Show("Invalid price"); return; }
            if (!int.TryParse(txtUnitsInStock.Text, out var units)) { MessageBox.Show("Invalid units"); return; }
            var catId = cboCategory.SelectedValue is int v ? v : 0;

            var p = new Product { ProductName = txtProductName.Text.Trim(), Price = price, UnitsInStock = units, CategoryId = catId };
            _productService.AddProduct(p);
            LoadProducts();
            ClearInputs();
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtProductID.Text, out var id)) { MessageBox.Show("Select a product to update"); return; }
            if (!decimal.TryParse(txtPrice.Text, out var price)) { MessageBox.Show("Invalid price"); return; }
            if (!int.TryParse(txtUnitsInStock.Text, out var units)) { MessageBox.Show("Invalid units"); return; }
            var catId = cboCategory.SelectedValue is int v ? v : 0;

            var p = _productService.GetProductById(id);
            if (p == null) { MessageBox.Show("Product not found"); return; }

            p.ProductName = txtProductName.Text.Trim();
            p.Price = price;
            p.UnitsInStock = units;
            p.CategoryId = catId;

            _productService.UpdateProduct(p);
            LoadProducts();
            ClearInputs();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtProductID.Text, out var id)) { MessageBox.Show("Select a product to delete"); return; }
            var res = MessageBox.Show("Are you sure to delete this product?","Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res == MessageBoxResult.Yes)
            {
                _productService.DeleteProduct(id);
                LoadProducts();
                ClearInputs();
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ClearInputs()
        {
            txtProductID.Text = string.Empty;
            txtProductName.Text = string.Empty;
            txtPrice.Text = string.Empty;
            txtUnitsInStock.Text = string.Empty;
            if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
        }
    }
}
