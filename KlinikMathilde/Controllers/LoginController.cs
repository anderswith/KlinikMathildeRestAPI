using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KlinikMathilde.Core.ApplicationServices;
using KlinikMathilde.Core.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KlinikMathilde.UI.RestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class LoginController : Controller

    {
        private readonly IUserApplicationService _userService;
        private readonly IAuthenticationHelper _authenticationHelper;

        public LoginController(IUserApplicationService service, IAuthenticationHelper authHelper)
        {
            _userService = service;
            _authenticationHelper = authHelper;
        }


        [HttpPost]
        public IActionResult Login([FromBody]LoginInputModel model)
        {
            try
            {
                var user = _userService.GetUserWithSaltAndHash(model.Email);
                if (user == null || !user.IsActivated)
                {
                    return BadRequest("No user with the given email");
                }
                if (!_authenticationHelper.VerifyPasswordHash(model.Password, user.PasswordHash, user.PasswordSalt))
                {
                    return BadRequest("Incorrect password");
                }

                // Authentication successful
                return Ok(new
                {
                    id = user.Id,
                    email = user.Email,
                    bookings = user.Bookings,
                    phonenumber = user.Phonenumber,
                    name = user.Name,
                    token = _authenticationHelper.GenerateToken(user)
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}