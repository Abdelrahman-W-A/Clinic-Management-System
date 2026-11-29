using Microsoft.AspNetCore.Mvc;

namespace Presentation_Layer.Controllers
{
    public class ImagesController(IWebHostEnvironment environment) : Controller
    {
        [HttpGet]
        public IActionResult Get(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return BadRequest();

            var uploadsFolder = Path.GetFullPath(
                Path.Combine(environment.ContentRootPath, "Uploads")
            );

            var imagePath = Path.GetFullPath(
                Path.Combine(uploadsFolder, path)
            );

            // Prevent accessing files outside Uploads
            var prefix = uploadsFolder + Path.DirectorySeparatorChar;

            if (!imagePath.StartsWith(
                prefix,
                StringComparison.OrdinalIgnoreCase))
                return BadRequest();

            if (!System.IO.File.Exists(imagePath))
                return NotFound();

            var contentType = Path.GetExtension(imagePath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                ".gif" => "image/gif",
                _ => "application/octet-stream"
            };

            return PhysicalFile(imagePath, contentType);
        }
    }
}
