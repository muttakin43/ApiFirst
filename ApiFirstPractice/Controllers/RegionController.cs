using ApiFirstPractice.Data;
using ApiFirstPractice.Model.Domain;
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
            var regions = dbContext.Regions.ToList();

            return Ok(regions);



        }

        [HttpGet]
        [Route("{id:Guid}")]

        public IActionResult GetByID([FromRoute] Guid id)
        {
            var regions= dbContext.Regions.FirstOrDefault(x => x.ID == id);
            if (regions == null)
            {
                return NotFound();
            }
            return Ok(regions);
        }
        [HttpGet("GetByName/{Name}")]
        public IActionResult GetByName([FromRoute] string Name)
        {
            var regions = dbContext.Regions.FirstOrDefault(x => x.Name == Name);
            if (regions == null)
                return NotFound();
            return Ok(regions);
        }

        [HttpGet("GetByCode/{Code}")]
        public IActionResult GetByCode([FromRoute] string Code)
        {
            var regions = dbContext.Regions.FirstOrDefault(x => x.Code == Code);
            if (regions == null)
                return NotFound();
            return Ok(regions);
        }



    }
}
