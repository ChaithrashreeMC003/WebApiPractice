using System.ComponentModel.DataAnnotations;

namespace NZWalks.UI.Models.Dtos
{
    public class UpdateRegionDto
    {
        
        public string Code { get; set; }
        
        public string Name { get; set; }
        public string? RegionImageUrl { get; set; }
    }
}
