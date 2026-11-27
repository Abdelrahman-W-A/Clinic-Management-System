namespace Presentation_Layer.HelperMethods
{

    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;

    public class ImageService
    {
        private readonly IWebHostEnvironment _environment;

        public ImageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> UploadAsync(IFormFile? image, string folderName)
        {
            var uploadsFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Uploads",
                folderName
            );

            Directory.CreateDirectory(uploadsFolder);

            // If no image was uploaded, copy the default image.
            if (image == null || image.Length == 0)
            {
                var defaultImagePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "images",
                    "default-doctor.png"
                );

                var defaultFileName = $"default-{Guid.NewGuid()}.png";
                var destinationPath = Path.Combine(uploadsFolder, defaultFileName);

                File.Copy(defaultImagePath, destinationPath);

                return defaultFileName;
            }

            // Upload the actual image.
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await image.CopyToAsync(stream);

            return fileName;
        }

        public void Delete(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return;

            var uploadsFolder = Path.GetFullPath(
                Path.Combine(_environment.ContentRootPath, "Uploads")
            );

            var imagePath = Path.GetFullPath(
                Path.Combine(uploadsFolder, imageUrl)
            );

            // Prevent deleting files outside Uploads
            var prefix = uploadsFolder + Path.DirectorySeparatorChar;

            if (!imagePath.StartsWith(
                prefix,
                StringComparison.OrdinalIgnoreCase))
                return;

            if (File.Exists(imagePath))
                File.Delete(imagePath);
        }
    }

}
