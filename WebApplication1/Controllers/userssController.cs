using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.context;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class userssController : ControllerBase
    {
        private readonly adddbcontext _context;
        public userssController(adddbcontext context) { 
        _context = context;

        }

        //Request Types: GET, POST, PUT, PATCH, DELETE
        //https://localhost:7189/api/users/GetUsers/78 Url data
        //https://localhost:7189/api/Users/GetUsers?id=7 Query string data

        // reference


        [HttpGet("GetUsers")]
        public IActionResult GetUsers(int id,string name)
        {
            //var users = new List<UserDto>
            //{
            //    new UserDto { Id = 1 , Name = "John Doe", Email = " John @.com", IsActive = true },
            //      new UserDto { Id = 2 , Name ="jane smith" , Email = " jane @.com", IsActive = false }
            //};
            //return Ok(users);
            User user = _context.Users.FirstOrDefault();
            return Ok(user);

        }

        [HttpPost("CreateUsers")]
        public IActionResult CreatUsers( [FromBody] UserDto inbut)
        {
            User user = new User();

            user.Id = inbut.Id;
            user.Name = inbut.Name;
            user.Email = inbut.Email;
            user.IsActive = inbut.IsActive;

            _context.Users.Add(user);
            _context.SaveChanges();
            return Ok(inbut);
        }
    }
}
