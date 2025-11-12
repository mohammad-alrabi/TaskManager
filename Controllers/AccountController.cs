using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Win32;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Controllers
{
    [Route("api/[controller]")]
    public class AccountController : BaseController
    {
      public AccountController (AppDbContext context , IConfiguration config) : base(context , config) { }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub , user.Name),
                new Claim(JwtRegisteredClaimNames.Jti , Guid.NewGuid().ToString()),
                new Claim("id",user.Id.ToString()),
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key , SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken
                (
                    issuer : _config["Jwt:Issuer"],
                    audience : _config["Jwt:Audience"],
                    claims: claims ,
                    expires : DateTime.Now.AddMinutes(double.Parse(_config["Jwt:ExpireMinutes"])),
                    signingCredentials: creds
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody]LoginModel login)
        {
            //check if the user i exsit 
            var user = _context.Users.FirstOrDefault(u => u.Name == login.Username);
            if (user == null) { return Unauthorized("User Not Found"); }

            //check the Password
            if (!BCrypt.Net.BCrypt.Verify(login.Password, user.PasswordHash))
            {
                return Unauthorized("Incorrect Password");
            }

            //JWT
            var token = GenerateJwtToken(user);
             return Ok( new { token });
        }
        [HttpPost ("Signup")]
        public IActionResult Signup([FromBody] SignupModel SignUp)
        {
            //check if the Name is Exist
            if (_context.Users.Any(u => u.Name == SignUp.Name)){ return BadRequest("Username already exists"); }

            // check if the email is Exist
            if(_context.Users.Any (u => u.Email == SignUp.Email)) { return BadRequest("Email already exists"); }

            // Generate PasswordHash
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(SignUp.Password);

            //generate new user
            var  user = new User {
                Name = SignUp.Name,
                Email = SignUp.Email,
                PasswordHash = passwordHash 
            };
            _context.Add(user);
            _context.SaveChanges();

            // After SignUp Generate JWT
            var token = GenerateJwtToken(user);
            return Ok( new { token });
        }
    }
}
