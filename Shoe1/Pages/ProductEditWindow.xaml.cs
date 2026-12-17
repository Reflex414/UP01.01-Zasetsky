using System;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace Shoe1.Pages
{
    public partial class ProductEditWindow : Window
    {
        private readonly int? _productId;
        private string _oldImageFile;
        private string _pendingSourceImagePath;
        private string _currentImageFile;

        public ProductEditWindow(int? productId)
        {
            InitializeComponent();
            _productId = productId;

            Icon = BitmapFrame.Create(new Uri("pack://application:,,,/res/Icon.ico", UriKind.Absolute));
            LoadLookups();

            if (_productId.HasValue)
            {
                Title = "Редактирование товара";
                TxtHeader.Text = "Редактирование товара";
                PanelId.Visibility = Visibility.Visible;
                LoadProduct(_productId.Value);
            }
            else
            {
                Title = "Добавление товара";
                TxtHeader.Text = "Добавление товара";
                PanelId.Visibility = Visibility.Collapsed;
                TxtSkuCode.Text = $"NEW{DateTime.Now:HHmmss}";
                TxtDiscount.Text = "0";
                TxtStock.Text = "0";
                SetPreviewImage(null);
            }
        }

        private void LoadLookups()
        {
            using (var db = new ShoeStoreDBEntities())
            {
                CmbCategory.ItemsSource = db.ShoeCategories.OrderBy(c => c.CategoryName).ToList();
                CmbBrand.ItemsSource = db.Brands.OrderBy(b => b.BrandName).ToList();
                CmbVendor.ItemsSource = db.Vendors.OrderBy(v => v.VendorName).ToList();
                CmbUnit.ItemsSource = db.MeasureUnits.OrderBy(u => u.UnitTitle).ToList();

                if (CmbCategory.Items.Count > 0) CmbCategory.SelectedIndex = 0;
                if (CmbBrand.Items.Count > 0) CmbBrand.SelectedIndex = 0;
                if (CmbVendor.Items.Count > 0) CmbVendor.SelectedIndex = 0;
                if (CmbUnit.Items.Count > 0) CmbUnit.SelectedIndex = 0;
            }
        }

        private void LoadProduct(int productId)
        {
            using (var db = new ShoeStoreDBEntities())
            {
                var product = db.FootwearCatalogs
                    .Include(p => p.WarehouseBalances)
                    .FirstOrDefault(p => p.ProductId == productId);

                if (product == null)
                {
                    MessageBox.Show("Товар не найден в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                    return;
                }

                TxtProductId.Text = product.ProductId.ToString();
                TxtSkuCode.Text = product.SkuCode;
                TxtProductTitle.Text = product.ProductTitle;
                CmbCategory.SelectedValue = product.CategoryId;
                TxtDescription.Text = product.FullDescription;
                CmbBrand.SelectedValue = product.BrandId;
                CmbVendor.SelectedValue = product.VendorId;
                CmbUnit.SelectedValue = product.UnitId;
                TxtPrice.Text = product.UnitPrice.ToString("0.00", CultureInfo.InvariantCulture);
                TxtDiscount.Text = product.DiscountPercent.ToString();
                TxtStock.Text = product.WarehouseBalances.Sum(b => b.AvailableQty).ToString();

                _oldImageFile = product.ImageFile;
                SetPreviewImage(product.ImageFile);
            }
        }

        private void SetPreviewImage(string imageFile)
        {
            _currentImageFile = string.IsNullOrWhiteSpace(imageFile) ? null : imageFile.Trim();
            TxtPhotoName.Text = _currentImageFile ?? "picture.png";

            try
            {
                if (!string.IsNullOrEmpty(_currentImageFile))
                {
                    string localPath = Path.IsPathRooted(_currentImageFile)
                        ? _currentImageFile
                        : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _currentImageFile);

                    if (File.Exists(localPath))
                    {
                        var bmp = new BitmapImage();
                        bmp.BeginInit();
                        bmp.CacheOption = BitmapCacheOption.OnLoad;
                        bmp.UriSource = new Uri(localPath, UriKind.Absolute);
                        bmp.EndInit();
                        ImgPreview.Source = bmp;
                        return;
                    }

                    ImgPreview.Source = new BitmapImage(new Uri($"pack://application:,,,/res/{_currentImageFile}", UriKind.Absolute));
                    return;
                }
            }
            catch
            {
                // Fallback to picture.png below
            }

            ImgPreview.Source = new BitmapImage(new Uri("pack://application:,,,/res/picture.png", UriKind.Absolute));
        }

        private void BtnSelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg"
            };

            if (dialog.ShowDialog() == true)
            {
                _pendingSourceImagePath = dialog.FileName;
                SetPreviewImage(dialog.FileName);
            }
        }

        // Масштабирует и сохраняет изображение в папку приложения (не более 300x200)
        private static string SaveResizedImageToAppFolder(string sourcePath)
        {
            string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            Directory.CreateDirectory(imagesDir);

            string fileName = $"{Guid.NewGuid():N}.png";
            string destPath = Path.Combine(imagesDir, fileName);

            var original = new BitmapImage();
            original.BeginInit();
            original.CacheOption = BitmapCacheOption.OnLoad;
            original.UriSource = new Uri(sourcePath, UriKind.Absolute);
            original.EndInit();

            double scale = Math.Min(1.0, Math.Min(300.0 / original.PixelWidth, 200.0 / original.PixelHeight));
            BitmapSource finalBitmap = original;

            if (scale < 1.0)
            {
                finalBitmap = new TransformedBitmap(original, new ScaleTransform(scale, scale));
            }

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(finalBitmap));
            using (var fs = new FileStream(destPath, FileMode.Create))
            {
                encoder.Save(fs);
            }

            return Path.Combine("Images", fileName);
        }

        private static void DeleteOldImageIfLocal(string oldImageFile)
        {
            if (string.IsNullOrWhiteSpace(oldImageFile)) return;
            if (!oldImageFile.StartsWith("Images", StringComparison.OrdinalIgnoreCase)) return;

            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, oldImageFile);
            if (File.Exists(fullPath))
            {
                try
                {
                    File.Delete(fullPath);
                }
                catch
                {
                    // Не прерываем сохранение, если файл заблокирован
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtSkuCode.Text) || string.IsNullOrWhiteSpace(TxtProductTitle.Text))
            {
                MessageBox.Show("Заполните артикул и наименование товара.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CmbCategory.SelectedValue == null || CmbBrand.SelectedValue == null ||
                CmbVendor.SelectedValue == null || CmbUnit.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию, производителя, поставщика и единицу измерения.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string priceRaw = TxtPrice.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(priceRaw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) || price < 0)
            {
                MessageBox.Show("Цена должна быть неотрицательным числом (допускаются сотые части).", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TxtStock.Text.Trim(), out int stockQty) || stockQty < 0)
            {
                MessageBox.Show("Количество на складе не может быть отрицательным.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!byte.TryParse(TxtDiscount.Text.Trim(), out byte discount) || discount > 100)
            {
                MessageBox.Show("Скидка должна быть целым числом от 0 до 100.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string savedImageRelPath = _oldImageFile;
                if (!string.IsNullOrEmpty(_pendingSourceImagePath) && File.Exists(_pendingSourceImagePath))
                {
                    savedImageRelPath = SaveResizedImageToAppFolder(_pendingSourceImagePath);
                    DeleteOldImageIfLocal(_oldImageFile);
                }

                using (var db = new ShoeStoreDBEntities())
                {
                    FootwearCatalog product;

                    if (_productId.HasValue)
                    {
                        product = db.FootwearCatalogs
                            .Include(p => p.WarehouseBalances)
                            .FirstOrDefault(p => p.ProductId == _productId.Value);

                        if (product == null)
                        {
                            MessageBox.Show("Товар не найден в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }
                    else
                    {
                        product = new FootwearCatalog();
                        db.FootwearCatalogs.Add(product);
                    }

                    product.SkuCode = TxtSkuCode.Text.Trim();
                    product.ProductTitle = TxtProductTitle.Text.Trim();
                    product.CategoryId = (int)CmbCategory.SelectedValue;
                    product.FullDescription = TxtDescription.Text?.Trim();
                    product.BrandId = (int)CmbBrand.SelectedValue;
                    product.VendorId = (int)CmbVendor.SelectedValue;
                    product.UnitId = (int)CmbUnit.SelectedValue;
                    product.UnitPrice = Math.Round(price, 2);
                    product.DiscountPercent = discount;
                    product.ImageFile = savedImageRelPath;

                    db.SaveChanges();

                    var firstBalance = db.WarehouseBalances.FirstOrDefault(b => b.ProductId == product.ProductId);
                    if (firstBalance != null)
                    {
                        int otherQty = db.WarehouseBalances
                            .Where(b => b.ProductId == product.ProductId && b.BalanceId != firstBalance.BalanceId)
                            .Select(b => (int?)b.AvailableQty)
                            .Sum() ?? 0;

                        firstBalance.AvailableQty = Math.Max(0, stockQty - otherQty);
                    }
                    else
                    {
                        int defaultSizeId = db.ShoeSizes.OrderBy(s => s.SizeNumber).Select(s => s.SizeId).First();
                        db.WarehouseBalances.Add(new WarehouseBalance
                        {
                            ProductId = product.ProductId,
                            SizeId = defaultSizeId,
                            AvailableQty = stockQty
                        });
                    }

                    db.SaveChanges();
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
