using System;

namespace WSUniversalLib
{
    public class Calculation
    {
        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            if (count <= 0 || price <= 0 || discount < 0 || discount >= 100)
            {
                return -1;
            }

            double categoryCoefficient;
            switch (categoryId)
            {
                case 1:
                    categoryCoefficient = 2.3;
                    break;
                case 2:
                    categoryCoefficient = 4.5;
                    break;
                default:
                    return -1;
            }

            double lossPercentage;
            switch (supplierId)
            {
                case 1:
                    lossPercentage = 0.001; 
                    break;
                case 2:
                    lossPercentage = 0.005; 
                    break;
                default:
                    return -1;
            }

            double priceWithDiscount = price * (1.0 - discount / 100.0);
            double baseVolume = count * priceWithDiscount * categoryCoefficient;
            double totalWithSafety = baseVolume / (1.0 - lossPercentage);

            return (int)Math.Ceiling(totalWithSafety);
        }
    }
}
