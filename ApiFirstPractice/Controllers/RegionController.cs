using ApiFirstPractice.Data;
using ApiFirstPractice.Model.Domain;
using ApiFirstPractice.Model.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ApiFirstPractice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionController : ControllerBase
    {
        private readonly ApiFirstDbContext dbContext;

        public RegionController(ApiFirstDbContext dbContext)
        {
            this.dbContext = dbContext;

        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var regionsDomain = dbContext.Regions.ToList();

            var RegionDto= new List<RegionDTO>();
            foreach (var regionDomain in regionsDomain)
            {
                RegionDto.Add(new RegionDTO
                {
                    ID = regionDomain.ID,
                    Code = regionDomain.Code,
                    Name = regionDomain.Name,
                    RegionImageUrl = regionDomain.RegionImageUrl
                });
            }

            return Ok(RegionDto);



        }

        [HttpGet]
        [Route("{id:Guid}")]

        public IActionResult GetByID([FromRoute] Guid id)
        {
            var regionsDomain= dbContext.Regions.FirstOrDefault(x => x.ID == id);
            if (regionsDomain == null)
            {
                return NotFound();
            }
            var regionDto = new RegionDTO
            {
                ID = regionsDomain.ID,
                Code = regionsDomain.Code,
                Name = regionsDomain.Name,
                RegionImageUrl = regionsDomain.RegionImageUrl
            };




            return Ok(regionDto);
        }
        [HttpGet("GetByName/{Name}")]
        public IActionResult GetByName([FromRoute] string Name)
        {
            var regionsDomain = dbContext.Regions.FirstOrDefault(x => x.Name == Name);
            if  (regionsDomain == null)
            { 
                return NotFound();
            }
            var regionDto = new RegionDTO
            {
                ID = regionsDomain.ID,
                Code = regionsDomain.Code,
                Name = regionsDomain.Name,
                RegionImageUrl = regionsDomain.RegionImageUrl
            };




            return Ok(regionDto);
        }

        [HttpGet("GetByCode/{Code}")]
        public IActionResult GetByCode([FromRoute] string Code)
        {
            var regionsDomain = dbContext.Regions.FirstOrDefault(x => x.Code == Code);
            if (regionsDomain == null)
            {
                return NotFound();
            }
            var regionDto = new RegionDTO
            {
                ID = regionsDomain.ID,
                Code = regionsDomain.Code,
                Name = regionsDomain.Name,
                RegionImageUrl = regionsDomain.RegionImageUrl
            };
            return Ok(regionDto);
        }


        [HttpPost]
        public IActionResult Create([FromBody] AddRegionRequestDTO addRegionRequestDTO)
        {
            var regionDomain = new Region
            {
                
                Code = addRegionRequestDTO.Code,
                Name = addRegionRequestDTO.Name,
                RegionImageUrl = addRegionRequestDTO.RegionImageUrl
            };
            dbContext.Regions.Add(regionDomain);
            dbContext.SaveChanges();

            var regionDto = new RegionDTO
            {

                ID = regionDomain.ID,
                Code = regionDomain.Code,
                Name = regionDomain.Name,
                RegionImageUrl = regionDomain.RegionImageUrl
            };



            return CreatedAtAction(nameof(GetByID), new { id = regionDto.ID }, regionDto);
        }


       



    }
}
