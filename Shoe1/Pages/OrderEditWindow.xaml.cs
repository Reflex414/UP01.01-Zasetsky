using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Shoe1.Pages
{
    public partial class OrderEditWindow : Window
    {
        private readonly int? _orderId;

        public OrderEditWindow(int? orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            Icon = BitmapFrame.Create(new Uri("pack://application:,,,/res/Icon.ico", UriKind.Absolute));

            LoadLookups();

            if (_orderId.HasValue)
            {
                Title = "Редактирование заказа";
                TxtHeader.Text = "Редактирование заказа";
                LoadOrder(_orderId.Value);
            }
            else
            {
                Title = "Добавление заказа";
                TxtHeader.Text = "Добавление заказа";
                InitNewOrder();
            }
        }

        private void LoadLookups()
        {
            using (var db = new ShoeStoreDBEntities())
            {
                CmbState.ItemsSource = db.OrderStates.OrderBy(s => s.StateId).ToList();

                CmbLocation.ItemsSource = db.PickupLocations
                    .OrderBy(l => l.LocationId)
                    .ToList()
                    .Select(l => new
                    {
                        l.LocationId,
                        DisplayAddress = string.IsNullOrWhiteSpace(l.HouseNumber)
                            ? $"{l.ZipCode}, г. {l.CityName}, {l.StreetName}"
                            : $"{l.ZipCode}, г. {l.CityName}, {l.StreetName}, {l.HouseNumber}"
                    })
                    .ToList();

                CmbUser.ItemsSource = db.AccountUsers
                    .OrderBy(u => u.Surname)
                    .ToList()
                    .Select(u => new
                    {
                        u.AccountId,
                        DisplayName = $"{u.Surname} {u.GivenName} {u.Patronymic}".Trim()
                    })
                    .ToList();

                CmbProduct.ItemsSource = db.FootwearCatalogs
                    .OrderBy(p => p.ProductId)
                    .ToList()
                    .Select(p => new
                    {
                        p.ProductId,
                        DisplayProduct = $"{p.SkuCode} — {p.ProductTitle}"
                    })
                    .ToList();

                if (CmbState.Items.Count > 0) CmbState.SelectedIndex = 0;
                if (CmbLocation.Items.Count > 0) CmbLocation.SelectedIndex = 0;
                if (CmbUser.Items.Count > 0) CmbUser.SelectedIndex = 0;
                if (CmbProduct.Items.Count > 0) CmbProduct.SelectedIndex = 0;
            }
        }

        private void InitNewOrder()
        {
            using (var db = new ShoeStoreDBEntities())
            {
                int nextNum = (db.CustomerOrders.Select(o => (int?)o.OrderNumber).Max() ?? 0) + 1;
                int nextPin = (db.CustomerOrders.Select(o => (int?)o.PickupPin).Max() ?? 900) + 1;

                TxtOrderNumber.Text = nextNum.ToString();
                TxtPickupPin.Text = nextPin.ToString();
                DpCreatedDate.SelectedDate = DateTime.Today;
                DpDeliveryDate.SelectedDate = DateTime.Today.AddDays(7);
                TxtOrderQty.Text = "1";
            }
        }

        private void LoadOrder(int orderId)
        {
            using (var db = new ShoeStoreDBEntities())
            {
                var order = db.CustomerOrders
                    .Include(o => o.OrderProducts)
                    .FirstOrDefault(o => o.OrderId == orderId);

                if (order == null)
                {
                    MessageBox.Show("Заказ не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                    return;
                }

                TxtOrderNumber.Text = order.OrderNumber.ToString();
                CmbState.SelectedValue = order.StateId;
                CmbLocation.SelectedValue = order.LocationId;
                CmbUser.SelectedValue = order.AccountId;
                DpCreatedDate.SelectedDate = order.CreatedDate;
                DpDeliveryDate.SelectedDate = order.DeliveryDate;
                TxtPickupPin.Text = order.PickupPin.ToString();

                var firstItem = order.OrderProducts.FirstOrDefault();
                if (firstItem != null)
                {
                    CmbProduct.SelectedValue = firstItem.ProductId;
                    TxtOrderQty.Text = firstItem.OrderQty.ToString();
                }
                else
                {
                    TxtOrderQty.Text = "1";
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbState.SelectedValue == null || CmbLocation.SelectedValue == null ||
                CmbUser.SelectedValue == null || CmbProduct.SelectedValue == null)
            {
                MessageBox.Show("Заполните все выпадающие списки.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!DpCreatedDate.SelectedDate.HasValue || !DpDeliveryDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Укажите дату заказа и дату выдачи.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime created = DpCreatedDate.SelectedDate.Value.Date;
            DateTime delivery = DpDeliveryDate.SelectedDate.Value.Date;
            if (delivery < created)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TxtOrderNumber.Text.Trim(), out int orderNum) ||
                !int.TryParse(TxtPickupPin.Text.Trim(), out int pickupPin) ||
                !int.TryParse(TxtOrderQty.Text.Trim(), out int orderQty) || orderQty <= 0)
            {
                MessageBox.Show("Проверьте код получения и количество (должно быть больше 0).", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new ShoeStoreDBEntities())
                {
                    CustomerOrder order;
                    if (_orderId.HasValue)
                    {
                        order = db.CustomerOrders
                            .Include(o => o.OrderProducts)
                            .FirstOrDefault(o => o.OrderId == _orderId.Value);

                        if (order == null)
                        {
                            MessageBox.Show("Заказ не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }
                    else
                    {
                        order = new CustomerOrder { OrderNumber = orderNum };
                        db.CustomerOrders.Add(order);
                    }

                    order.StateId = (int)CmbState.SelectedValue;
                    order.LocationId = (int)CmbLocation.SelectedValue;
                    order.AccountId = (int)CmbUser.SelectedValue;
                    order.CreatedDate = created;
                    order.DeliveryDate = delivery;
                    order.PickupPin = pickupPin;

                    db.SaveChanges();

                    int productId = (int)CmbProduct.SelectedValue;
                    var firstItem = db.OrderProducts.FirstOrDefault(op => op.OrderId == order.OrderId);
                    if (firstItem != null)
                    {
                        firstItem.ProductId = productId;
                        firstItem.OrderQty = orderQty;
                    }
                    else
                    {
                        db.OrderProducts.Add(new OrderProduct
                        {
                            OrderId = order.OrderId,
                            ProductId = productId,
                            OrderQty = orderQty
                        });
                    }

                    db.SaveChanges();
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
