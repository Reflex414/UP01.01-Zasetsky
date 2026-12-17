using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Shoe1.Pages
{
    public partial class ProductsPage : Page
    {
        private List<FootwearCatalog> _allProducts = new List<FootwearCatalog>();
        private readonly AccountUser _currentUser;
        private bool _isInitialized = false;
        private readonly bool _isAdmin = false;

        public ProductsPage(AccountUser user)
        {
            InitializeComponent();
            _currentUser = user;

            string roleName = user != null && user.UserRole != null
                ? user.UserRole.RoleName
                : "Гость";

            _isAdmin = roleName == "Администратор";
            bool isManagerOrAdmin = roleName == "Менеджер" || _isAdmin;
            SearchPanel.Visibility = isManagerOrAdmin ? Visibility.Visible : Visibility.Collapsed;
            BtnOrders.Visibility = isManagerOrAdmin ? Visibility.Visible : Visibility.Collapsed;
            BtnAddProduct.Visibility = _isAdmin ? Visibility.Visible : Visibility.Collapsed;
            BtnDeleteProduct.Visibility = _isAdmin ? Visibility.Visible : Visibility.Collapsed;

            LoadData();
            _isInitialized = true;
            ApplyFilterAndSort();
        }

        private void LoadData()
        {
            try
            {
                using (var db = new ShoeStoreDBEntities())
                {
                    var vendors = new List<string> { "Все поставщики" };
                    vendors.AddRange(db.Vendors.OrderBy(v => v.VendorName).Select(v => v.VendorName));
                    CmbVendor.ItemsSource = vendors;
                    CmbVendor.SelectedIndex = 0;

                    _allProducts = db.FootwearCatalogs
                        .Include(p => p.ShoeCategory)
                        .Include(p => p.Brand)
                        .Include(p => p.Vendor)
                        .Include(p => p.MeasureUnit)
                        .Include(p => p.WarehouseBalances)
                        .AsNoTracking()
                        .OrderBy(p => p.ProductId)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!_isInitialized) return;
            ApplyFilterAndSort();
        }

        private void CmbVendor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isInitialized) return;
            ApplyFilterAndSort();
        }

        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isInitialized) return;
            ApplyFilterAndSort();
        }

        private void ApplyFilterAndSort()
        {
            IEnumerable<FootwearCatalog> result = _allProducts;

            string query = TxtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(query))
            {
                string[] words = query.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                result = result.Where(p =>
                {
                    string text = $"{p.SkuCode} {p.ProductTitle} {p.FullDescription} {p.ShoeCategory?.CategoryName} {p.Brand?.BrandName} {p.Vendor?.VendorName} {p.MeasureUnit?.UnitTitle}".ToLower();
                    return words.All(w => text.Contains(w));
                });
            }

            if (CmbVendor.SelectedIndex > 0 && CmbVendor.SelectedItem is string vendorName)
            {
                result = result.Where(p => p.Vendor != null && p.Vendor.VendorName == vendorName);
            }

            switch (CmbSort.SelectedIndex)
            {
                case 1:
                    result = result.OrderBy(p => p.TotalStock);
                    break;
                case 2:
                    result = result.OrderByDescending(p => p.TotalStock);
                    break;
                default:
                    result = result.OrderBy(p => p.ProductId);
                    break;
            }

            LvProducts.ItemsSource = result.ToList();
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new OrdersPage(_currentUser));
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;

            var window = new ProductEditWindow(null)
            {
                Owner = Application.Current.MainWindow
            };

            if (window.ShowDialog() == true)
            {
                LoadData();
                ApplyFilterAndSort();
            }
        }

        private void LvProducts_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (!_isAdmin) return;

            if (LvProducts.SelectedItem is FootwearCatalog selected)
            {
                var window = new ProductEditWindow(selected.ProductId)
                {
                    Owner = Application.Current.MainWindow
                };

                if (window.ShowDialog() == true)
                {
                    LoadData();
                    ApplyFilterAndSort();
                }
            }
        }

        private void BtnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;

            if (!(LvProducts.SelectedItem is FootwearCatalog selected))
            {
                MessageBox.Show("Выберите товар в списке для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new ShoeStoreDBEntities())
                {
                    // Товар, присутствующий в заказе, удалить нельзя
                    if (db.OrderProducts.Any(op => op.ProductId == selected.ProductId))
                    {
                        MessageBox.Show(
                            $"Товар «{selected.ProductTitle}» ({selected.SkuCode}) присутствует в заказе и не может быть удалён.",
                            "Удаление невозможно",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    if (MessageBox.Show(
                        $"Вы уверены, что хотите удалить товар «{selected.ProductTitle}»?\nЭто действие необратимо.",
                        "Подтверждение удаления",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question) != MessageBoxResult.Yes)
                    {
                        return;
                    }

                    var product = db.FootwearCatalogs.FirstOrDefault(p => p.ProductId == selected.ProductId);
                    if (product != null)
                    {
                        db.FootwearCatalogs.Remove(product);
                        db.SaveChanges();
                    }
                }

                LoadData();
                ApplyFilterAndSort();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
