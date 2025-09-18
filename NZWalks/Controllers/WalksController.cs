using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using NZWalks.Models.Domain;
using NZWalks.Models.DTO;
using NZWalks.Repositories;
using System.Net;

namespace NZWalks.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IWalkRepository repo;

        public WalksController(IMapper mapper, IWalkRepository Repo)
        {
            this.mapper = mapper;
            repo = Repo;
        }

        //// No attributes here
        //public async Task<IActionResult> GetById(Guid id)
        //{
        //    var demowalk = await repo.GetByIdAsync(id);
        //    if (demowalk == null)
        //    {
        //        return NotFound();
        //    }

        //    return Ok(mapper.Map<WalkDto>(demowalk));
        //}


        //Post Request
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddWalkRequestDto addwalk)
        {
            //Mapping DTO to Domain
            var domainwalk = mapper.Map<Walk>(addwalk);

            domainwalk = await repo.CreateAsync(domainwalk);
            //Mapping Domain to Dto
            var dtowalk = mapper.Map<WalkDto>(domainwalk);
            return Ok(dtowalk);
        }
      
        //GetAll
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? filterOn, [FromQuery] string? filterQuery, [FromQuery] string? sortBy, [FromQuery] bool? isAscending, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 3)
        {
            //try
            //{
                //throw new Exception("This is sample message");
                var Listwalks = await repo.GetAllAsync(filterOn, filterQuery, sortBy, isAscending ?? true, pageNumber, pageSize);
            //Maping Domain to Dto
               throw new Exception("This is sample message");
                var Listdtowalks = mapper.Map<List<WalkDto>>(Listwalks);
                return Ok(Listdtowalks);
            //}
            //catch (Exception ex)
            //{
            //    //Lof this exception
            //    return Problem("Something went wrong", null, (int)HttpStatusCode.InternalServerError);
            //    throw;
            //}
        }
        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var demowalk = await repo.GetByIdAsync(id);
            if (demowalk == null)
            {
                return NotFound();
            }
            //Mapping domain to dto
            return Ok(mapper.Map<WalkDto>(demowalk));
        }
        //Updatewalk
        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateWalkRequestDto updatewalk)
        {
            //Mapping Dto to domain
            var domainwalk = mapper.Map<Walk>(updatewalk);

            domainwalk=await repo.UpdateAsync(id, domainwalk);
            if (domainwalk == null)
            {
                return NotFound();
            }

            //Mapping domain to dto
            var dtowalk = mapper.Map<WalkDto>(domainwalk);
            return Ok(dtowalk);
        }
        //Delete
        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var domaindelte = await repo.DeleteAsync(id);
            if (domaindelte == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<WalkDto> (domaindelte));
        }
    }
}
