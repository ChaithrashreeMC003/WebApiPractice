using Microsoft.EntityFrameworkCore;
using NZWalks.Data;
using NZWalks.Models.Domain;

namespace NZWalks.Repositories
{
    public class LocalImageRepository : IImageRepository
    {
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly NZWalksDbContext dbContext;

        public LocalImageRepository(
            IWebHostEnvironment webHostEnvironment,
            IHttpContextAccessor httpContextAccessor,
            NZWalksDbContext dbContext)
        {
            this.webHostEnvironment = webHostEnvironment;
            this.httpContextAccessor = httpContextAccessor;
            this.dbContext = dbContext;
        }

        public async Task<Image> Upload(Image image)
        {
            try
            {
                // Validate input
                if (image == null)
                    throw new ArgumentNullException(nameof(image), "Image cannot be null.");

                if (image.File == null || image.File.Length == 0)
                    throw new ArgumentException("Uploaded file is empty or missing.");

                if (string.IsNullOrWhiteSpace(image.FileName))
                    throw new ArgumentException("File name cannot be null or empty.");

                // Get file extension from uploaded file
                var extension = Path.GetExtension(image.File.FileName);
                if (string.IsNullOrEmpty(extension))
                    throw new ArgumentException("File extension cannot be null or empty.");

                // Validate allowed extensions
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
                if (!allowedExtensions.Contains(extension.ToLower()))
                    throw new ArgumentException("Unsupported file type: " + extension);

                // Validate file size (max 10 MB)
                const long maxFileSize = 10 * 1024 * 1024;
                if (image.File.Length > maxFileSize)
                    throw new ArgumentException("File size exceeds the 10 MB limit.");

                // Ensure Images folder exists
                var imagesFolder = Path.Combine(webHostEnvironment.ContentRootPath, "Images");
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                // Create unique file name
                var safeFileName = Path.GetFileNameWithoutExtension(image.FileName);
                var uniqueFileName = safeFileName + "_" + Guid.NewGuid() + extension;

                var localFilePath = Path.Combine(imagesFolder, uniqueFileName);

                // Save file locally
                using (var stream = new FileStream(localFilePath, FileMode.Create))
                {
                    await image.File.CopyToAsync(stream);
                }

                // Build URL path (so client can access later)
                var urlFilePath =
                    httpContextAccessor.HttpContext.Request.Scheme + "://" +
                    httpContextAccessor.HttpContext.Request.Host +
                    httpContextAccessor.HttpContext.Request.PathBase +
                    "/Images/" + uniqueFileName;

                // Update image metadata
                image.FilePath = urlFilePath;
                image.FileName = safeFileName;
                image.FileExtension = extension;
                image.FileSizeInBytes = image.File.Length;


                // Save to database
                await dbContext.Images.AddAsync(image);
                await dbContext.SaveChangesAsync();

                return image;
            }
            catch (ArgumentException argEx)
            {
                throw new ApplicationException("Validation error: " + argEx.Message);
            }
            catch (IOException ioEx)
            {
                throw new ApplicationException("Error saving file: " + ioEx.Message);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Unexpected error: " + ex.Message);
            }
        }
    }
}
