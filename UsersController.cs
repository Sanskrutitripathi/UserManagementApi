using Microsoft.AspNetCore.Mvc;
namespace UserManagementApi {
    [ApiController] [Route("api/[controller]")]
    public class UsersController : ControllerBase {
        private static List<User> _users = new List<User>();
        [HttpGet] public ActionResult<IEnumerable<User>> Get() => Ok(_users);
        [HttpPost] public ActionResult Post(User u) { _users.Add(u); return Ok(u); }
        [HttpPut("{id}")] public IActionResult Put(int id, User u) => Ok();
        [HttpDelete("{id}")] public IActionResult Delete(int id) => Ok();
    }
}