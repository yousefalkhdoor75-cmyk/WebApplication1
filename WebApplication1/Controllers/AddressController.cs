using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.context;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly adddbcontext _context;
        public AddressController(adddbcontext context)
        {
            _context = context;

        }

        
        [HttpPost("CreateAddress")]
        public IActionResult CreatAddress([FromBody] Address inbut)
        {
           Address address = new Address();
            address.Id = inbut.Id;
            address.Type = inbut.Type;
            address.Description = inbut.Description;


            _context.addresses.Add(address);
            _context.SaveChanges();
            return Ok(address);
        }
    }
}
