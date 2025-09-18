using System.ComponentModel.DataAnnotations;

namespace NZWalks.Models.DTO
{
    public class UpdateRegionDto 
    {
        [Required]
        [MaxLength(3, ErrorMessage = "Code must have length of 3")]
        [MinLength(3, ErrorMessage = "Code must have length of 3")]
        public string Code { get; set; }
        [Required]
        [MinLength(3, ErrorMessage = "Name must have length of 3 atleast to match code")]
        public string Name { get; set; }
        public string? RegionImageUrl { get; set; }
    }
}
