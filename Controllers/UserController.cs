using GenericModelBinding_ValidationMessage.Models;
using Microsoft.AspNetCore.Mvc;

namespace GenericModelBinding_ValidationMessage.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        [HttpPost("create")]
        public IActionResult Create([FromBody] UserRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                                       .SelectMany(v => v.Errors)
                                       .Select(e => e.ErrorMessage)
                                       .ToList();
                return BadRequest(ApiResponse<UserRequest>.Fail(errors, "Validation failed"));
            }

            // Normally, save user or process data here
            return Ok(ApiResponse<UserRequest>.Ok(request, "User created successfully"));
        }
    }
}
