using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;

namespace BookNest.Security
{
    public static class BookCoverStorage
    {
        public const int MaxFileSizeBytes = 2 * 1024 * 1024;
        public const string UploadFolder = "~/Uploads/Books";

        private const string UploadFolderPrefix = "~/Uploads/Books/";
        private const int MaximumImageDimension = 10000;

        private enum ImageKind
        {
            Unknown,
            Jpeg,
            Png,
            WebP
        }

        public static bool TrySave(HttpPostedFile file, string physicalUploadDirectory, out string savedPath, out string errorMessage)
        {
            return TrySave(file, physicalUploadDirectory, UploadFolderPrefix, out savedPath, out errorMessage);
        }

        internal static bool TrySave(
            HttpPostedFile file,
            string physicalUploadDirectory,
            string uploadFolderPrefix,
            out string savedPath,
            out string errorMessage)
        {
            if (file == null)
            {
                savedPath = null;
                errorMessage = "Please choose an image file to upload.";
                return false;
            }

            return TrySave(
                file.InputStream,
                file.FileName,
                file.ContentLength,
                physicalUploadDirectory,
                uploadFolderPrefix,
                out savedPath,
                out errorMessage);
        }

        public static bool TrySave(
            Stream inputStream,
            string originalFileName,
            long contentLength,
            string physicalUploadDirectory,
            out string savedPath,
            out string errorMessage)
        {
            return TrySave(
                inputStream,
                originalFileName,
                contentLength,
                physicalUploadDirectory,
                UploadFolderPrefix,
                out savedPath,
                out errorMessage);
        }

        internal static bool TrySave(
            Stream inputStream,
            string originalFileName,
            long contentLength,
            string physicalUploadDirectory,
            string uploadFolderPrefix,
            out string savedPath,
            out string errorMessage)
        {
            savedPath = null;
            errorMessage = null;

            if (inputStream == null || contentLength <= 0)
            {
                errorMessage = "Please choose an image file to upload.";
                return false;
            }

            if (contentLength > MaxFileSizeBytes)
            {
                errorMessage = "The image is too large. The maximum size is 2 MB.";
                return false;
            }

            uploadFolderPrefix = NormalizeUploadFolderPrefix(uploadFolderPrefix);

            ImageKind requestedKind;
            switch ((Path.GetExtension(originalFileName) ?? string.Empty).ToLowerInvariant())
            {
                case ".jpg":
                case ".jpeg":
                    requestedKind = ImageKind.Jpeg;
                    break;
                case ".png":
                    requestedKind = ImageKind.Png;
                    break;
                case ".webp":
                    requestedKind = ImageKind.WebP;
                    break;
                default:
                    errorMessage = "Only JPG, PNG, and WebP images are allowed.";
                    return false;
            }

            byte[] content;
            if (!TryReadAllBytes(inputStream, MaxFileSizeBytes, out content))
            {
                errorMessage = "The image is too large. The maximum size is 2 MB.";
                return false;
            }

            ImageKind detectedKind;
            string detectedExtension;
            if (!TryDetectImage(content, out detectedKind, out detectedExtension))
            {
                errorMessage = "The uploaded file is not a valid JPG, PNG, or WebP image.";
                return false;
            }

            if (detectedKind != requestedKind)
            {
                errorMessage = "The file content does not match its extension. Please upload a valid image.";
                return false;
            }

            if (!ValidateImageData(content, detectedKind))
            {
                errorMessage = "The uploaded image could not be read. Please choose a different file.";
                return false;
            }

            try
            {
                Directory.CreateDirectory(physicalUploadDirectory);

                string fileName;
                string physicalPath;
                do
                {
                    fileName = Guid.NewGuid().ToString("N") + detectedExtension;
                    physicalPath = Path.Combine(physicalUploadDirectory, fileName);
                }
                while (File.Exists(physicalPath));

                File.WriteAllBytes(physicalPath, content);
                savedPath = uploadFolderPrefix + fileName;
                return true;
            }
            catch (Exception)
            {
                errorMessage = "We could not save the uploaded image. Please try again.";
                return false;
            }
        }

        public static string GetPhysicalPath(string imagePath, string physicalUploadDirectory)
        {
            return GetPhysicalPath(imagePath, physicalUploadDirectory, UploadFolderPrefix);
        }

        internal static string GetPhysicalPath(string imagePath, string physicalUploadDirectory, string uploadFolderPrefix)
        {
            if (string.IsNullOrWhiteSpace(imagePath) || string.IsNullOrWhiteSpace(physicalUploadDirectory))
            {
                return null;
            }

            uploadFolderPrefix = NormalizeUploadFolderPrefix(uploadFolderPrefix);

            string normalized = imagePath.Trim().Replace('\\', '/');
            if (!normalized.StartsWith(uploadFolderPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            string fileName = normalized.Substring(uploadFolderPrefix.Length);
            if (fileName.Length == 0 ||
                fileName == "." ||
                fileName == ".." ||
                fileName.IndexOf('/') >= 0 ||
                fileName.IndexOf('\\') >= 0)
            {
                return null;
            }

            string fullDirectory = Path.GetFullPath(physicalUploadDirectory);
            if (!fullDirectory.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal))
            {
                fullDirectory += Path.DirectorySeparatorChar;
            }

            string fullPath = Path.GetFullPath(Path.Combine(fullDirectory, fileName));
            if (!fullPath.StartsWith(fullDirectory, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return fullPath;
        }

        public static bool TryDelete(string imagePath, string physicalUploadDirectory)
        {
            return TryDelete(imagePath, physicalUploadDirectory, UploadFolderPrefix);
        }

        internal static bool TryDelete(string imagePath, string physicalUploadDirectory, string uploadFolderPrefix)
        {
            string physicalPath = GetPhysicalPath(imagePath, physicalUploadDirectory, uploadFolderPrefix);
            if (physicalPath == null)
            {
                return false;
            }

            try
            {
                if (!File.Exists(physicalPath))
                {
                    return false;
                }

                File.Delete(physicalPath);
                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }

        private static string NormalizeUploadFolderPrefix(string uploadFolderPrefix)
        {
            if (string.IsNullOrWhiteSpace(uploadFolderPrefix))
            {
                throw new ArgumentException("An upload folder prefix is required.", "uploadFolderPrefix");
            }

            string prefix = uploadFolderPrefix.Trim().Replace('\\', '/');
            if (!prefix.StartsWith("~/", StringComparison.Ordinal))
            {
                throw new ArgumentException("The upload folder prefix must start with '~/'.", "uploadFolderPrefix");
            }

            if (!prefix.EndsWith("/", StringComparison.Ordinal))
            {
                prefix += "/";
            }

            return prefix;
        }

        private static bool TryReadAllBytes(Stream inputStream, int maxBytes, out byte[] content)
        {
            content = null;

            using (MemoryStream memory = new MemoryStream())
            {
                byte[] buffer = new byte[81920];
                int read;
                while ((read = inputStream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    if (memory.Length + read > maxBytes)
                    {
                        return false;
                    }

                    memory.Write(buffer, 0, read);
                }

                content = memory.ToArray();
                return content.Length > 0;
            }
        }

        private static bool TryDetectImage(byte[] content, out ImageKind kind, out string extension)
        {
            kind = ImageKind.Unknown;
            extension = null;

            if (content == null || content.Length < 12)
            {
                return false;
            }

            if (content[0] == 0xFF && content[1] == 0xD8 && content[2] == 0xFF)
            {
                kind = ImageKind.Jpeg;
                extension = ".jpg";
                return true;
            }

            if (content.Length >= 8 &&
                content[0] == 0x89 &&
                content[1] == 0x50 &&
                content[2] == 0x4E &&
                content[3] == 0x47 &&
                content[4] == 0x0D &&
                content[5] == 0x0A &&
                content[6] == 0x1A &&
                content[7] == 0x0A)
            {
                kind = ImageKind.Png;
                extension = ".png";
                return true;
            }

            if (content[0] == (byte)'R' &&
                content[1] == (byte)'I' &&
                content[2] == (byte)'F' &&
                content[3] == (byte)'F' &&
                content[8] == (byte)'W' &&
                content[9] == (byte)'E' &&
                content[10] == (byte)'B' &&
                content[11] == (byte)'P')
            {
                kind = ImageKind.WebP;
                extension = ".webp";
                return true;
            }

            return false;
        }

        private static bool ValidateImageData(byte[] content, ImageKind kind)
        {
            try
            {
                if (kind == ImageKind.Jpeg || kind == ImageKind.Png)
                {
                    using (MemoryStream headerStream = new MemoryStream(content, false))
                    using (Image header = Image.FromStream(headerStream, false, false))
                    {
                        if (!IsSupportedImage(header, kind))
                        {
                            return false;
                        }
                    }

                    using (MemoryStream stream = new MemoryStream(content, false))
                    using (Image image = Image.FromStream(stream, false, true))
                    {
                        if (!IsSupportedImage(image, kind))
                        {
                            return false;
                        }
                    }

                    return true;
                }

                if (kind == ImageKind.WebP)
                {
                    return ValidateWebP(content);
                }

                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
            catch (ExternalException)
            {
                return false;
            }
        }

        private static bool IsSupportedImage(Image image, ImageKind kind)
        {
            if (image.Width <= 0 ||
                image.Height <= 0 ||
                image.Width > MaximumImageDimension ||
                image.Height > MaximumImageDimension)
            {
                return false;
            }

            if (kind == ImageKind.Jpeg && image.RawFormat.Guid != ImageFormat.Jpeg.Guid)
            {
                return false;
            }

            if (kind == ImageKind.Png && image.RawFormat.Guid != ImageFormat.Png.Guid)
            {
                return false;
            }

            return true;
        }

        private static bool ValidateWebP(byte[] content)
        {
            if (content.Length < 20)
            {
                return false;
            }

            int riffSize = BitConverter.ToInt32(content, 4);
            if (riffSize <= 0 || riffSize + 8 > content.Length)
            {
                return false;
            }

            string chunkType = Encoding.ASCII.GetString(content, 12, 4);
            if (chunkType != "VP8 " && chunkType != "VP8L" && chunkType != "VP8X")
            {
                return false;
            }

            int chunkSize = BitConverter.ToInt32(content, 16);
            if (chunkSize <= 0 || 20L + chunkSize > content.Length)
            {
                return false;
            }

            if (chunkType == "VP8 ")
            {
                if (chunkSize < 10 ||
                    content[23] != 0x9D ||
                    content[24] != 0x01 ||
                    content[25] != 0x2A)
                {
                    return false;
                }

                int width = (content[26] | (content[27] << 8)) & 0x3FFF;
                int height = (content[28] | (content[29] << 8)) & 0x3FFF;
                return IsValidDimension(width) && IsValidDimension(height);
            }

            if (chunkType == "VP8L")
            {
                if (chunkSize < 5 || content[20] != 0x2F)
                {
                    return false;
                }

                uint bits = (uint)(content[21] | (content[22] << 8) | (content[23] << 16) | (content[24] << 24));
                int width = (int)(bits & 0x3FFF) + 1;
                int height = (int)((bits >> 14) & 0x3FFF) + 1;
                return IsValidDimension(width) && IsValidDimension(height);
            }

            if (chunkSize < 10)
            {
                return false;
            }

            int extendedWidth = 1 + (content[24] | (content[25] << 8) | (content[26] << 16));
            int extendedHeight = 1 + (content[27] | (content[28] << 8) | (content[29] << 16));
            return IsValidDimension(extendedWidth) && IsValidDimension(extendedHeight);
        }

        private static bool IsValidDimension(int value)
        {
            return value > 0 && value <= MaximumImageDimension;
        }
    }
}
