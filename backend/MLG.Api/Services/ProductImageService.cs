namespace MLG.Api.Services
{
    public class ProductImageService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private readonly ILogger<ProductImageService> _logger;

        public string DirectoryPath { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MLG", "uploads", "products");

        public ProductImageService(ILogger<ProductImageService> logger) {
            _logger = logger;
            Directory.CreateDirectory(DirectoryPath);
        }

        public async Task<string?> SaveAsync(IFormFile file)
        {
            if (file.Length < 12 || file.Length > MaxFileSize) return null;

            await using var input = file.OpenReadStream();

            var header = new byte[12];
            await input.ReadExactlyAsync(header);

            var extension = GetExtension(header);

            if (extension == null) return null;

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(DirectoryPath, fileName);
            var imageUrl = $"/uploads/products/{fileName}";

            var output = new FileStream(filePath, FileMode.CreateNew);

            try
            {
                await using (output)
                {
                    await output.WriteAsync(header);
                    await input.CopyToAsync(output);
                }
            }
            catch
            {
                Delete(imageUrl);
                throw;
            }

            return imageUrl;
        }

        public void Delete(string? imageUrl)
        {
            const string prefix = "/uploads/products/";

            if (imageUrl == null || !imageUrl.StartsWith(prefix, StringComparison.Ordinal)) return;

            var fileName = imageUrl[prefix.Length..];

            if (fileName != Path.GetFileName(fileName) ||
                !Guid.TryParseExact(Path.GetFileNameWithoutExtension(fileName), "N", out _) ||
                Path.GetExtension(fileName) is not (".jpg" or ".png" or ".webp")) return;

            try
            {
                File.Delete(Path.Combine(DirectoryPath, fileName));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.LogWarning(ex, "No se pudo eliminar la imagen {FileName}.", fileName);
            }
        }

        private static string? GetExtension(byte[] header)
        {
            if (header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
                return ".jpg";

            if (header.AsSpan(0, 8).SequenceEqual(new byte[] {
                137, 80, 78, 71, 13, 10, 26, 10
            })) return ".png";

            if (header.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
                header.AsSpan(8, 4).SequenceEqual("WEBP"u8)) return ".webp";

            return null;
        }
    }
}