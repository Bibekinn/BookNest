using System;
using System.Globalization;

namespace BookNest.Data
{
    public static class BookDisplay
    {
        private const int SummaryLength = 180;

        public static string GetSummary(object descriptionValue)
        {
            string description = Convert.ToString(descriptionValue);
            if (string.IsNullOrWhiteSpace(description))
            {
                return "No description available.";
            }

            description = description.Trim();
            if (description.Length <= SummaryLength)
            {
                return description;
            }

            int cutAt = description.LastIndexOf(' ', SummaryLength);
            if (cutAt < SummaryLength / 2)
            {
                cutAt = SummaryLength;
            }

            return description.Substring(0, cutAt).TrimEnd() + "\u2026";
        }

        public static string GetPrice(object priceValue)
        {
            try
            {
                decimal price = Convert.ToDecimal(priceValue, CultureInfo.CurrentCulture);
                return price.ToString("C", CultureInfo.CurrentCulture);
            }
            catch (Exception)
            {
                return "-";
            }
        }

        public static string GetStockLabel(object stockValue)
        {
            int stock = GetStockQuantity(stockValue);
            if (stock <= 0)
            {
                return "Out of stock";
            }

            if (stock <= 5)
            {
                return stock == 1 ? "Only 1 left" : "Only " + stock + " left";
            }

            return "In stock";
        }

        public static string GetStockCssClass(object stockValue)
        {
            int stock = GetStockQuantity(stockValue);
            if (stock <= 0)
            {
                return "stock-badge stock-out";
            }

            if (stock <= 5)
            {
                return "stock-badge stock-low";
            }

            return "stock-badge stock-in";
        }

        private static int GetStockQuantity(object stockValue)
        {
            try
            {
                return Math.Max(0, Convert.ToInt32(stockValue, CultureInfo.CurrentCulture));
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}
