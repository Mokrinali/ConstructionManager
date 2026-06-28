using BCrypt.Net;
using ConstructionManager.API.Data;
using ConstructionManager.API.Services;
using ConstructionManager.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConstructionManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext db, JwtService jwt) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest req)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == req.Username);
        if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Unauthorized(new ErrorResponse("მომხმარებელი ან პაროლი არასწორია"));

        var token = jwt.GenerateToken(user.Id, user.Username, user.Role);
        return Ok(new LoginResponse(token, user.Username, user.Role));
    }
}
