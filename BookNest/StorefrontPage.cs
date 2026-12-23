using System;
using System.IO;
using System.Web.UI;
using BookNest.Data;
using BookNest.Security;

namespace BookNest
{
    public abstract class StorefrontPage : Page
    {
        protected string GetCoverUrl(object imageUrlValue)
        {
            string path = BookCoverView.GetDisplayPath(Convert.ToString(imageUrlValue));
            if (string.IsNullOrWhiteSpace(path))
            {
                return ResolveUrl(BookCoverView.DefaultCoverUrl);
            }

            if (IsRemoteUrl(path) || path.StartsWith("//", StringComparison.Ordinal))
            {
                return path;
            }

            try
            {
                if (!File.Exists(Server.MapPath(path)))
                {
                    return ResolveUrl(BookCoverView.DefaultCoverUrl);
                }
            }
            catch (Exception)
            {
                return ResolveUrl(BookCoverView.DefaultCoverUrl);
            }

            if (path.StartsWith("~/", StringComparison.Ordinal))
            {
                return ResolveUrl(path);
            }

            return path;
        }

        protected string GetBookDetailsUrl(object bookIdValue)
        {
            int bookId;
            if (!int.TryParse(Convert.ToString(bookIdValue), out bookId) || bookId <= 0)
            {
                return ResolveUrl("~/Books");
            }

            return ResolveUrl("~/BookDetails") + "?id=" + bookId;
        }

        protected string GetCategoryUrl(object categoryIdValue)
        {
            int categoryId;
            if (!int.TryParse(Convert.ToString(categoryIdValue), out categoryId) || categoryId <= 0)
            {
                return ResolveUrl("~/Books");
            }

            return ResolveUrl("~/Books") + "?category=" + categoryId;
        }

        protected string GetCategoryDescription(object descriptionValue)
        {
            string description = Convert.ToString(descriptionValue);
            return string.IsNullOrWhiteSpace(description)
                ? "Browse books in this category."
                : description.Trim();
        }

        protected string GetSummary(object descriptionValue)
        {
            return BookDisplay.GetSummary(descriptionValue);
        }

        protected string GetPrice(object priceValue)
        {
            return BookDisplay.GetPrice(priceValue);
        }

        protected string GetStockLabel(object stockValue)
        {
            return BookDisplay.GetStockLabel(stockValue);
        }

        protected string GetStockCssClass(object stockValue)
        {
            return BookDisplay.GetStockCssClass(stockValue);
        }

        private static bool IsRemoteUrl(string value)
        {
            Uri uri;
            return Uri.TryCreate(value, UriKind.Absolute, out uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}
