using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.Models.Domain;
using NZWalks.Models.DTO;
using NZWalks.Repositories;

namespace NZWalks.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IImageRepository imageRepository;

        public ImagesController(IMapper mapper,IImageRepository imageRepository)
        {
            this.mapper = mapper;
            this.imageRepository = imageRepository;
        }
        [HttpPost]
        [Route("Upload")]
        public async Task<IActionResult> Upload([FromForm] ImageUploadRequestDto ImageDto)
        {
            ValidateFileUpload(ImageDto);
            if (ModelState.IsValid)
            {
                //Converting Dto to Domain
                var realdomain = mapper.Map<Image> (ImageDto);
                //Use Repository to add Image
                var value = await imageRepository.Upload(realdomain);
                var dto = mapper.Map<ImageUploadResponseDto>(value);
                return Ok(dto);
            }
            return BadRequest(ModelState);
        }
        private void ValidateFileUpload(ImageUploadRequestDto ImageDto)
        {
            var allowedExtensions = new string[] { ".jpg", ".pdf", ".png", ".jpeg" };
            if (!allowedExtensions.Contains(Path.GetExtension(ImageDto.File.FileName)))
            {
                ModelState.AddModelError("file", "Unsupported File Extension");
            }
            if (ImageDto.File.Length > 10485760)
            {
                ModelState.AddModelError("file", "File size is more than expected comprese the image");
            }
        }
    }
}
