using System.Linq;

namespace Shoe1
{
    public partial class CustomerOrder
    {
        public string OrderArticleText
        {
            get
            {
                if (OrderProducts == null || OrderProducts.Count == 0)
                {
                    return $"Заказ №{OrderNumber}";
                }

                return string.Join(", ", OrderProducts.Select(op =>
                    op.FootwearCatalog != null
                        ? $"{op.FootwearCatalog.SkuCode}, {op.OrderQty}"
                        : $"{op.ProductId}, {op.OrderQty}"));
            }
        }

        public string PickupAddressText
        {
            get
            {
                if (PickupLocation == null) return string.Empty;

                string city = $"г. {PickupLocation.CityName}";
                return string.IsNullOrWhiteSpace(PickupLocation.HouseNumber)
                    ? $"{PickupLocation.ZipCode}, {city}, {PickupLocation.StreetName}"
                    : $"{PickupLocation.ZipCode}, {city}, {PickupLocation.StreetName}, {PickupLocation.HouseNumber}";
            }
        }

        public string CreatedDateText => $"Дата заказа: {CreatedDate:dd.MM.yyyy}";

        public string DeliveryDateText => $"{DeliveryDate:dd.MM.yyyy}";
    }
}
