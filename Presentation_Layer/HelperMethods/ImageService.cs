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
            IFormFile image,
            string folderName)
        {
            // 1. Create folder path
            var folderPath = Path.Combine(
                _environment.ContentRootPath,
                "Uploads",
                folderName
            );

            // 2. Create folder if it doesn't exist
            Directory.CreateDirectory(folderPath);

            // 3. Generate unique file name
            var extension = Path.GetExtension(image.FileName);

            var fileName = $"{Guid.NewGuid()}{extension}";

            // 4. Get complete file path
            var filePath = Path.Combine(folderPath, fileName);

            // 5. Save image
            using var stream = new FileStream(filePath, FileMode.Create);

            await image.CopyToAsync(stream);

            // 6. Return relative path
            return $"{folderName}/{fileName}";
        }
    }
}
