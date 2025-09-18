using AutoMapper;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using NZWalks.Models.Domain;
using NZWalks.Models.DTO;

namespace NZWalks.Mapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Region, OldRegionDto>().ReverseMap();
            CreateMap<Region, RegionDomainDto>();
            CreateMap<Walk, AddWalkRequestDto>().ReverseMap();
            CreateMap<WalkDto, Walk>().ReverseMap();
            CreateMap<Region, RegionDto>().ReverseMap();
            CreateMap<Difficulty, DifficultyDto>().ReverseMap();
            CreateMap<UpdateWalkRequestDto, Walk>().ReverseMap();
            CreateMap<Region, AddRegionDto>().ReverseMap();
            CreateMap<ImageUploadRequestDto,Image>().ReverseMap();
            CreateMap<ImageUploadResponseDto, Image>().ReverseMap();
        }
    }
}
