using System;

namespace BookNest.Security
{
    public static class BookCoverView
    {
        public const string DefaultCoverUrl = "~/Content/Images/book-placeholder.svg";

        public static string GetDisplayPath(string imageUrl)
        {
            string normalized;
            if (!TryNormalizeImageUrl(imageUrl, out normalized) || string.IsNullOrWhiteSpace(normalized))
            {
                return DefaultCoverUrl;
            }

            return normalized;
        }

        private static bool TryNormalizeImageUrl(string imageUrl, out string normalized)
        {
            normalized = null;

            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return true;
            }

            string value = imageUrl.Trim();
            if (value.Length > 500)
            {
                return false;
            }

            foreach (char character in value)
            {
                if (character == '\r' || character == '\n' || character == '\0')
                {
                    return false;
                }
            }

            if (value.StartsWith("~/", StringComparison.Ordinal) ||
                value.StartsWith("/", StringComparison.Ordinal))
            {
                normalized = value;
                return true;
            }

            Uri uri;
            if (Uri.TryCreate(value, UriKind.Absolute, out uri))
            {
                if (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                {
                    normalized = value;
                    return true;
                }

                return false;
            }

            if (value.IndexOf(':') >= 0)
            {
                return false;
            }

            normalized = value;
            return true;
        }
    }
}
