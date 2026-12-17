using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Shoe1
{
    public partial class FootwearCatalog
    {
        public string HeaderText
        {
            get
            {
                string category = ShoeCategory != null ? ShoeCategory.CategoryName : string.Empty;
                return $"{category} | {ProductTitle}";
            }
        }

        public int TotalStock => WarehouseBalances != null
            ? WarehouseBalances.Sum(b => b.AvailableQty)
            : 0;

        public bool HasDiscount => DiscountPercent > 0;

        public Visibility DiscountVisibility => HasDiscount ? Visibility.Visible : Visibility.Collapsed;

        public decimal FinalPrice => UnitPrice * (100m - DiscountPercent) / 100m;

        public string OriginalPriceText => $"{UnitPrice:N2} ₽";

        public string FinalPriceText => $"{FinalPrice:N2} ₽";

        public string DiscountText => $"{DiscountPercent}%";

        public Brush CardBackground
        {
            get
            {
                if (TotalStock <= 0)
                {
                    return new SolidColorBrush(Color.FromRgb(173, 216, 230));
                }

                if (DiscountPercent > 15)
                {
                    return (Brush)new BrushConverter().ConvertFromString("#2E8B57");
                }

                return Brushes.White;
            }
        }

        public ImageSource ProductImage
        {
            get
            {
                string fileName = string.IsNullOrWhiteSpace(ImageFile) ? "picture.png" : ImageFile.Trim();

                try
                {
                    string localPath = System.IO.Path.IsPathRooted(fileName)
                        ? fileName
                        : System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);

                    if (System.IO.File.Exists(localPath))
                    {
                        var bmp = new BitmapImage();
                        bmp.BeginInit();
                        bmp.CacheOption = BitmapCacheOption.OnLoad;
                        bmp.UriSource = new Uri(localPath, UriKind.Absolute);
                        bmp.EndInit();
                        return bmp;
                    }

                    return new BitmapImage(new Uri($"pack://application:,,,/res/{fileName}", UriKind.Absolute));
                }
                catch
                {
                    return new BitmapImage(new Uri("pack://application:,,,/res/picture.png", UriKind.Absolute));
                }
            }
        }
    }
}
