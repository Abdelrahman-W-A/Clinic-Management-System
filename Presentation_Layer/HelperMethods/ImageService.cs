namespace Presentation_Layer.HelperMethods
{
    public class ImageService
    {
        private readonly IWebHostEnvironment _environment;

        public ImageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> UploadAsync(
            IFormFile? image,
            string folderName)
        {
            var uploadsFolder = Path.Combine(
                _environment.ContentRootPath,
                "Uploads",
                folderName
            );

            Directory.CreateDirectory(uploadsFolder);

            string fileName;

            // Default image
            if (image == null || image.Length == 0)
            {
                string defaultImagePath = "";
                if (folderName == "Doctors")
                {
                    defaultImagePath = Path.Combine(
                    _environment.WebRootPath,
                    "images",
                    "default-doctor.png"
                );
                }
                else if (folderName == "Clinics")
                {
                    defaultImagePath = Path.Combine(
                   _environment.WebRootPath,
                   "images",
                   "default-Medical-Clinic-Logo.jpg"
                   );
                }

                fileName = $"default-{Guid.NewGuid()}.png";

                var destinationPath = Path.Combine(
                    uploadsFolder,
                    fileName
                );

                File.Copy(defaultImagePath, destinationPath);
            }
            else
            {
                // Actual uploaded image
                fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";

                var filePath = Path.Combine(uploadsFolder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);

                await image.CopyToAsync(stream);
            }

            // Return the relative path, including the folder name.
            return $"{folderName}/{fileName}";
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