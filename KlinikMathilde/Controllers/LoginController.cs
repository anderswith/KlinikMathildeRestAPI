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
        private readonly IAuthenticationHelper authenticationHelper;

        public LoginController(IUserApplicationService service, IAuthenticationHelper authService)
        {
            _userService = service;
        }


        [HttpPost]
        public IActionResult Login([FromBody]LoginInputModel model)
        {
            try
            {
                var user = _userService.Login(model, out string generatedToken);
                // Authentication successful
                return Ok(new
                {
                    id = user.Id,
                    email = user.Email,
                    bookings = user.Bookings,
                    phonenumber = user.Phonenumber,
                    name = user.Name,
                    token = generatedToken
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }


        }

    }
}