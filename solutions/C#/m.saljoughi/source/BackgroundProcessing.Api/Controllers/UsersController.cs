using BackgroundProcessing.Api.ApiModels;
using Microsoft.AspNetCore.Mvc;

namespace BackgroundProcessing.Api.Controllers;

[ApiController, Route("api/[controller]")]
public class UsersController: ControllerBase
{
    public UsersController()
    {
        
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterAsync([FromForm] RegisterRequest request)
    {
        return Created();
    }

    
}
