using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using NZWalks.CustomActionFilters;
using NZWalks.Data;
using NZWalks.Models.Domain;
using NZWalks.Models.DTO;
using NZWalks.Repositories;
using System.Text.Json;

namespace NZWalks.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class RegionController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext;
        private readonly IMapper mapper;
        private readonly ILogger<RegionController> logger;

        public IRegionRepository Repo { get; }

        public RegionController(NZWalksDbContext dbContext, IRegionRepository repo,IMapper mapper,ILogger<RegionController> logger)
        {
            this.dbContext = dbContext;
            Repo = repo;
            this.mapper = mapper;
            this.logger = logger;
        }


        //GET ALL Region
        [HttpGet]
        //[Authorize(Roles="Reader")]
        public async Task<IActionResult> GetAllRegions()
        {
            logger.LogInformation("Getting All Region Informations");
            var regions = await Repo.GetAllAsync();

            //Maping to dto
            logger.LogInformation($"Fetched Regions are {JsonSerializer.Serialize(regions)}");
            var regiondto = mapper.Map<List<OldRegionDto>>(regions);
            return Ok(regiondto);
        }



        //Get SINGLE Region get region by id
        [HttpGet]
        [Route("{id:Guid}")]
        //[Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetByid([FromRoute] Guid id)
        {
            //var region = dbContext.Regions.Find(id);
            var region = await Repo.GetByidAsync(id);
            if (region == null)
            {
                return NotFound();
            }
            //Mapping to dto
            #region mapping
            //var regiondto = new OldRegionDto()
            //{
            //    Id = region.Id,
            //    Name = region.Name
            //};
            #endregion
            var regiondto = mapper.Map<OldRegionDto>(region);
            return Ok(regiondto);
           
        }




        //Add Region
        [HttpPost]
        [ValidateModel]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> AddRegion([FromBody] AddRegionDto addRegion)
        {
           
                //Map DTO TO Domain
                #region Malual mapping
                //var region = new Models.Domain.Region()
                //{
                //    Code = addRegion.Code,
                //    Name = addRegion.Name,
                //    RegionImageUrl = addRegion.RegionImageUrl
                //};
                #endregion
                var region = mapper.Map<Region>(addRegion);
                //Save to DB
                var realdemo = await Repo.AddRegionAsync(region);
               //Map Domain to DTO
                var regiondto = mapper.Map<AddRegionDto>(realdemo);

   

                return CreatedAtAction(nameof(GetByid), new { id = region.Id }, regiondto);
          
          
        }

        //Update Region
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
       // [Authorize(Roles = "Writer")]
        public async Task<IActionResult> UpdateRegion([FromRoute] Guid id, [FromBody] UpdateRegionDto updateDto)
        {
                //Map dto to demo
                var regiondemo = new Region()
                {
                    Code = updateDto.Code,
                    Name = updateDto.Name,
                    RegionImageUrl = updateDto.RegionImageUrl
                };
                //Map domain to dto
                var realdemo = await Repo.UpdateRegionAsync(id, regiondemo);
                if (realdemo == null)
                {
                    return NotFound();
                }

                var regiondto = new RegionDomainDto()
                {
                  
                    Name = realdemo.Name,
                    Code = realdemo.Code,
                    RegionImageUrl = realdemo.RegionImageUrl
                };
                return Ok(regiondto);
            
        }

        //Delete Region
        [HttpDelete]
        [Route("{id:Guid}")]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> DeleteRegion([FromRoute] Guid id)
        {
            var regiondelete = await Repo.DeleteRegionAsync(id);
            if(regiondelete == null)
            {
                return NotFound();
            }
            //Map domain to dto
            var regiondto = new OldRegionDto()
            {
                Id = regiondelete.Id,
                Name = regiondelete.Name
            };
            
            return Ok(regiondto);
        }

    }
}
