using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.context;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        //    public UsersController() { }

        //    //Request Types: GET, POST, PUT, PATCH, DELETE
        //    //https://localhost:7189/api/users/GetUsers?id=7&test Url data
        //    //https://localhost:7189/api/users?id=7 Query string data
        //    [HttpPost("GetUser/{id}/{name}")]
        //    // reference


        //    [HttpPost("GetUsers")]
        //    public IActionResult GetUsers()
        //    {
        //        var users = context.Users.firstOrDefault();
        //        return Ok(users);
        //    }
        //    public IActionResult CreatUser([FromBody] UserDto inbut)
        //    {
        //        User user = new User();

        //        user.Id = inbut.Id;
        //        user.Name = inbut.Name;
        //        user.Email = inbut.Email;
        //        user.IsActive = inbut.IsActive;

        //        _context.Users.Add(user);
        //        _context.SaveChanges();
        //        return Ok(inbut);

        //    }
    }
}
