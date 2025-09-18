namespace NZWalks.Models.DTO
{
    public class ImageUploadResponseDto
    {
        public string FileName { get; set; }
        public string? FileDescription { get; set; }
        public string FileExtension { get; set; }
        public long FileSizeInBytes { get; set; }
        public string FilePath { get; set; }  
    }

}
