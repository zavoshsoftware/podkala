using System;
using System.IO;
using System.Web;
using BeautyEshop.Models.Entities.Product;
using ImageMagick;

namespace BeautyEshop.Web.Helpers
{
    public static class ImageHelper
    {
        private const int MainWidth = 1200;
        private const int TabletWidth = 900;
        private const int MobileWidth = 480;
        private const uint WebpQuality = 80;

        public static void SaveProductImages(HttpPostedFileBase file, Product product)
        {
            var urls = SaveUploadedImage(file, "~/Uploads/Product");
            Apply(urls, value => product.ImageUrl = value,
                value => product.TabletImageUrl = value,
                value => product.MobileImageUrl = value);
        }

        public static void SaveSecondProductImages(HttpPostedFileBase file, Product product)
        {
            var urls = SaveUploadedImage(file, "~/Uploads/Product");
            Apply(urls, value => product.SecondImageUrl = value,
                value => product.TabletSecondImageUrl = value,
                value => product.MobileSecondImageUrl = value);
        }

        public static void SaveProductImage(HttpPostedFileBase file, ProductImage productImage)
        {
            var urls = SaveUploadedImage(file, "~/Uploads/ProductImages");
            Apply(urls, value => productImage.ImageUrl = value,
                value => productImage.TabletImageUrl = value,
                value => productImage.MobileImageUrl = value);
        }

        public static bool ConvertProductImages(Product product)
        {
            var changed = false;

            if (!string.IsNullOrWhiteSpace(product.ImageUrl))
            {
                ResponsiveImageUrls urls;
                if (TryConvertExistingImage(product.ImageUrl, "~/Uploads/Product", out urls))
                {
                    Apply(urls, value => product.ImageUrl = value,
                        value => product.TabletImageUrl = value,
                        value => product.MobileImageUrl = value);
                    changed = true;
                }
            }

            if (!string.IsNullOrWhiteSpace(product.SecondImageUrl))
            {
                ResponsiveImageUrls urls;
                if (TryConvertExistingImage(product.SecondImageUrl, "~/Uploads/Product", out urls))
                {
                    Apply(urls, value => product.SecondImageUrl = value,
                        value => product.TabletSecondImageUrl = value,
                        value => product.MobileSecondImageUrl = value);
                    changed = true;
                }
            }

            return changed;
        }

        public static bool ConvertProductImage(ProductImage productImage)
        {
            ResponsiveImageUrls urls;
            if (!TryConvertExistingImage(productImage.ImageUrl, "~/Uploads/ProductImages", out urls))
                return false;

            Apply(urls, value => productImage.ImageUrl = value,
                value => productImage.TabletImageUrl = value,
                value => productImage.MobileImageUrl = value);
            return true;
        }

        private static ResponsiveImageUrls SaveUploadedImage(HttpPostedFileBase file, string rootVirtualPath)
        {
            var fileName = Guid.NewGuid().ToString("N") + ".webp";
            using (var image = new MagickImage(file.InputStream))
            {
                return WriteVariants(image, rootVirtualPath, fileName);
            }
        }

        private static bool TryConvertExistingImage(string relativePath, string rootVirtualPath,
            out ResponsiveImageUrls urls)
        {
            urls = null;
            if (string.IsNullOrWhiteSpace(relativePath))
                return false;

            // Already converted - skip so re-running the migration doesn't re-encode
            // an already-lossy .webp file and degrade quality on every run.
            if (relativePath.EndsWith(".webp", StringComparison.OrdinalIgnoreCase))
                return false;

            var sourcePath = HttpContext.Current.Server.MapPath("~" + relativePath.Replace('\\', '/'));
            if (!File.Exists(sourcePath))
                return false;

            var fileName = Path.GetFileNameWithoutExtension(sourcePath) + ".webp";
            using (var image = new MagickImage(sourcePath))
            {
                urls = WriteVariants(image, rootVirtualPath, fileName);
            }
            return true;
        }

        private static ResponsiveImageUrls WriteVariants(MagickImage source, string rootVirtualPath,
            string fileName)
        {
            var rootPath = HttpContext.Current.Server.MapPath(rootVirtualPath);
            var tabletPath = Path.Combine(rootPath, "tablet");
            var mobilePath = Path.Combine(rootPath, "mobile");
            Directory.CreateDirectory(rootPath);
            Directory.CreateDirectory(tabletPath);
            Directory.CreateDirectory(mobilePath);

            WriteVariant(source, Path.Combine(rootPath, fileName), MainWidth);
            WriteVariant(source, Path.Combine(tabletPath, fileName), TabletWidth);
            WriteVariant(source, Path.Combine(mobilePath, fileName), MobileWidth);

            var rootUrl = VirtualPathUtility.ToAbsolute(rootVirtualPath).TrimEnd('/');
            return new ResponsiveImageUrls
            {
                Main = rootUrl + "/" + fileName,
                Tablet = rootUrl + "/tablet/" + fileName,
                Mobile = rootUrl + "/mobile/" + fileName
            };
        }

        private static void WriteVariant(MagickImage source, string path, int maxWidth)
        {
            using (var image = new MagickImage(source))
            {
                image.Format = MagickFormat.WebP;
                image.Quality = WebpQuality;
                if (image.Width > maxWidth)
                    image.Resize((uint)maxWidth, 0);
                image.Write(path);
            }
        }

        private static void Apply(ResponsiveImageUrls urls, Action<string> setMain,
            Action<string> setTablet, Action<string> setMobile)
        {
            setMain(urls.Main);
            setTablet(urls.Tablet);
            setMobile(urls.Mobile);
        }

        private sealed class ResponsiveImageUrls
        {
            public string Main { get; set; }
            public string Tablet { get; set; }
            public string Mobile { get; set; }
        }
    }
}
