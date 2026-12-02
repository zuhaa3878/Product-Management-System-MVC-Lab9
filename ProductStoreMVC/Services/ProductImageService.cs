namespace ProductStoreMVC.Services
{
    // Handles the product photos: it checks the uploaded file and saves it in
    // wwwroot/uploads with a unique name, so two photos never overwrite each
    // other. The returned path is stored in the database.
    public class ProductImageService
    {
        private readonly IWebHostEnvironment _environment;

        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
        private const long MaxFileSize = 3 * 1024 * 1024; // 3 MB

        public ProductImageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        // Returns null when the file is valid, otherwise an error message.
        public string? Validate(IFormFile? photo)
        {
            if (photo == null || photo.Length == 0)
            {
                return "Please select a product photo.";
            }
            if (photo.Length > MaxFileSize)
            {
                return "Photo size must be 3 MB or less.";
            }
            string extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                return "Only .jpg, .jpeg and .png photos are allowed.";
            }
            return null;
        }

        public async Task<string> SaveAsync(IFormFile photo)
        {
            string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            string extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
            string uniqueName = Guid.NewGuid().ToString("N") + extension;
            string fullPath = Path.Combine(uploadsFolder, uniqueName);

            using FileStream stream = new FileStream(fullPath, FileMode.Create);
            await photo.CopyToAsync(stream);

            return "/uploads/" + uniqueName;
        }

        public void Delete(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return;
            }
            string fullPath = Path.Combine(_environment.WebRootPath, imagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}
