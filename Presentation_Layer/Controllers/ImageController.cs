using Microsoft.AspNetCore.Mvc;

namespace Presentation_Layer.Controllers
{
    public class ImagesController(IWebHostEnvironment environment) : Controller
    {
        public IActionResult Get(string path)
        {
            var uploadsFolder = Path.GetFullPath(
                Path.Combine(environment.ContentRootPath, "Uploads")
            ) + Path.DirectorySeparatorChar;

            var imagePath = Path.GetFullPath(
                Path.Combine(uploadsFolder, path)
            );

            // Prevent accessing files outside Uploads
            if (!imagePath.StartsWith(
                uploadsFolder,
                StringComparison.OrdinalIgnoreCase))
                return BadRequest();

            if (!System.IO.File.Exists(imagePath))
                return NotFound();

            var contentType = Path.GetExtension(imagePath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };

            return PhysicalFile(imagePath, contentType);
        }
    }
}
