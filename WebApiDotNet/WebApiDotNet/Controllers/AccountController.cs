using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApiDotNet.DTO;
using WebApiDotNet.Models;

namespace WebApiDotNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IConfiguration configuration;

        public AccountController(UserManager<ApplicationUser> UserManager, IConfiguration config)
        {
            userManager = UserManager;
            configuration = config;
        }
        [HttpPost("register")]// Api/Account/Register
        public async Task<ActionResult> Register(RegisterDTO userFromRequest)
        {
            if (ModelState.IsValid)
            {
                //save user to database
                ApplicationUser user = new ApplicationUser();

                user.UserName = userFromRequest.userName;
                user.Email = userFromRequest.Email;
                IdentityResult result = await userManager.CreateAsync(user, userFromRequest.Password);
                if (result.Succeeded)
                {
                    return Ok("Created");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(error.Code, error.Description);
                }
            }
            return BadRequest(ModelState);
        }
        [HttpPost("login")]// Api/Account/Login
        public async Task<ActionResult> Login(LoginDto userFromRequest)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser userFromDB = await userManager.FindByNameAsync(userFromRequest.UserName);
                if (userFromDB != null)
                {
                    bool found = await userManager.CheckPasswordAsync(userFromDB, userFromRequest.Password);
                    if (found == true)
                    {



                        List<Claim> userClaims = new List<Claim>();
                        userClaims.Add(new Claim(ClaimTypes.NameIdentifier, userFromDB.Id));
                        userClaims.Add(new Claim(ClaimTypes.Name, userFromDB.UserName));
                        userClaims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
                        var UserRoles = await userManager.GetRolesAsync(userFromDB);
                        foreach (var roleName in UserRoles)
                        {
                            userClaims.Add(new Claim(ClaimTypes.Role, roleName));

                        }

                        var signInKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:SecretKey"]));

                        SigningCredentials signingCred =
                            new SigningCredentials(signInKey, SecurityAlgorithms.HmacSha256);

                        //Design Token
                        JwtSecurityToken myToken = new JwtSecurityToken(
                            audience: configuration["JWT:AudienceIP"],
                            issuer: configuration["JWT:IssuerIP"],
                            expires: DateTime.Now.AddHours(1),
                            claims: userClaims,
                            signingCredentials: signingCred
                            );
                        //generate Token 
                        return Ok(new
                        {
                            token = new JwtSecurityTokenHandler().WriteToken(myToken),
                            expiration = DateTime.Now.AddHours(1),
                        });
                    }
                    return Unauthorized("Invalid Email or Password");
                }
                ModelState.AddModelError("UserName ", "UserName or Password Invalid");
            }
            return BadRequest(ModelState);
        }
    }
}
