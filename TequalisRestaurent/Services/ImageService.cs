namespace TequalisRestaurent.Services
{
    public  class ImageService:IImageService
    {
        private readonly string _uploadFolder;
        public ImageService(IWebHostEnvironment webHostEnvironment)
        {
            _uploadFolder= Path.Combine(webHostEnvironment.WebRootPath, "images");
        }

        public void DeleteImage(string? imageName)
        {
            if (string.IsNullOrWhiteSpace(imageName))
                return;

            var completePath = CreateImagePath(imageName);

            if (System.IO.File.Exists(completePath))
            {
                System.IO.File.Delete(completePath);
            }
        }

        public async Task<string?> UploadImageAsync(IFormFile? file)
        {
            if (file == null)
                return null;

            var uniqueFileName = CreateUniqueFileName(file.FileName);
            var completePath = CreateImagePath(uniqueFileName);
            using (var fileStream = new FileStream(completePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return uniqueFileName;
        }


        private string CreateUniqueFileName(string fileName)=>
            $"{Guid.NewGuid()}_{fileName}";

        private string CreateImagePath(string uniqueFileName)=>
            Path.Combine(_uploadFolder, uniqueFileName);
    }
}
