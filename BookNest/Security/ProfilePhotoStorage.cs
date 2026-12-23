using System;
using System.IO;
using System.Web;

namespace BookNest.Security
{
    public static class ProfilePhotoStorage
    {
        public const int MaxFileSizeBytes = BookCoverStorage.MaxFileSizeBytes;
        public const string UploadFolder = "~/Uploads/Profiles";
        public const string PlaceholderImageUrl = "~/Content/Images/profile-placeholder.svg";

        private const string UploadFolderPrefix = "~/Uploads/Profiles/";

        public static bool TrySave(
            HttpPostedFile file,
            string physicalUploadDirectory,
            out string savedPath,
            out string errorMessage)
        {
            return BookCoverStorage.TrySave(
                file,
                physicalUploadDirectory,
                UploadFolderPrefix,
                out savedPath,
                out errorMessage);
        }

        public static bool TryDelete(string imagePath, string physicalUploadDirectory)
        {
            return BookCoverStorage.TryDelete(imagePath, physicalUploadDirectory, UploadFolderPrefix);
        }

        public static string GetDisplayUrl(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return PlaceholderImageUrl;
            }

            string normalized = imagePath.Trim().Replace('\\', '/');
            if (!normalized.StartsWith(UploadFolderPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return PlaceholderImageUrl;
            }

            string fileName = normalized.Substring(UploadFolderPrefix.Length);
            if (string.IsNullOrWhiteSpace(fileName) ||
                fileName == "." ||
                fileName == ".." ||
                fileName.IndexOf('/') >= 0 ||
                fileName.IndexOf('\\') >= 0)
            {
                return PlaceholderImageUrl;
            }

            string extension = Path.GetExtension(fileName);
            if (!string.Equals(extension, ".jpg", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(extension, ".png", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(extension, ".webp", StringComparison.OrdinalIgnoreCase))
            {
                return PlaceholderImageUrl;
            }

            return UploadFolderPrefix + fileName;
        }
    }
}
