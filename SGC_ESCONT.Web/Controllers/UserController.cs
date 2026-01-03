using Microsoft.AspNetCore.Mvc;
using SGC_ESCONT.Web.Models;

namespace SGC_ESCONT.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        var users = new List<User>
        {
            new() { Id = 1, Name = "Juan Perez", Email = "juan.perez@example.com" },
            new() { Id = 2, Name = "Maria Gomez", Email = "maria.gomez@example.com" },
        };

        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        var user = new User { Id = id, Name = $"User {id}", Email = $"user{id}@example.com" };
        return Ok(user);
    }
}
