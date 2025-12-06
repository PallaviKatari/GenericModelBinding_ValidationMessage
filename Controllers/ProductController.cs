using GenericModelBinding_ValidationMessage.Models;
using Microsoft.AspNetCore.Mvc;

namespace GenericModelBinding_ValidationMessage.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : Controller
    {
        [HttpPost("create")]
        public IActionResult Create([FromBody] ProductRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                                       .SelectMany(v => v.Errors)
                                       .Select(e => e.ErrorMessage)
                                       .ToList();
                return BadRequest(ApiResponse<ProductRequest>.Fail(errors, "Validation failed"));
            }

            // Normally, save user or process data here
            return Ok(ApiResponse<ProductRequest>.Ok(request, "Product created successfully"));
        }
    }
}
