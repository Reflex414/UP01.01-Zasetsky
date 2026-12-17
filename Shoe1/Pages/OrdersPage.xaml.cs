using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Shoe1.Pages
{
    public partial class OrdersPage : Page
    {
        private readonly bool _isAdmin;

        public OrdersPage(AccountUser user)
        {
            InitializeComponent();

            _isAdmin = user?.UserRole?.RoleName == "Администратор";
            BtnAddOrder.Visibility = _isAdmin ? Visibility.Visible : Visibility.Collapsed;
            BtnDeleteOrder.Visibility = _isAdmin ? Visibility.Visible : Visibility.Collapsed;

            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                using (var db = new ShoeStoreDBEntities())
                {
                    LvOrders.ItemsSource = db.CustomerOrders
                        .Include(o => o.OrderState)
                        .Include(o => o.PickupLocation)
                        .Include(o => o.OrderProducts.Select(op => op.FootwearCatalog))
                        .AsNoTracking()
                        .OrderBy(o => o.OrderNumber)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;

            var window = new OrderEditWindow(null)
            {
                Owner = Application.Current.MainWindow
            };

            if (window.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void LvOrders_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (!_isAdmin) return;

            if (LvOrders.SelectedItem is CustomerOrder selected)
            {
                var window = new OrderEditWindow(selected.OrderId)
                {
                    Owner = Application.Current.MainWindow
                };

                if (window.ShowDialog() == true)
                {
                    LoadOrders();
                }
            }
        }

        private void BtnDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;

            if (!(LvOrders.SelectedItem is CustomerOrder selected))
            {
                MessageBox.Show("Выберите заказ для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить заказ №{selected.OrderNumber}?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                using (var db = new ShoeStoreDBEntities())
                {
                    var order = db.CustomerOrders.FirstOrDefault(o => o.OrderId == selected.OrderId);
                    if (order != null)
                    {
                        db.CustomerOrders.Remove(order);
                        db.SaveChanges();
                    }
                }

                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
