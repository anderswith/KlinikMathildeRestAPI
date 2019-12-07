using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KlinikMathilde.Core.ApplicationServices;
using KlinikMathilde.Core.DomainServices.Helpers;
using KlinikMathilde.Core.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KlinikMathilde.UI.RestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResetPasswordController : ControllerBase
    {
        private readonly IUserApplicationService _service;
        private IPasswordValidator _validator;
        private IAuthenticationHelper _authenticationHelper;

        public ResetPasswordController(IUserApplicationService service, IPasswordValidator validator, IAuthenticationHelper authenticationHelper)
        {
            _service = service;
            _validator = validator;
            _authenticationHelper = authenticationHelper;
        }
        [HttpPost]
        public ActionResult Post([FromBody] ResetPasswordModel userInput)
        {
            try
            {
                //Throws an exception if the password is invalid
                _validator.ValidatePassword(userInput.Password);

                _authenticationHelper.CreatePasswordHash(userInput.Password, out byte[] hash, out byte[] salt);

                _service.ResetPassword(userInput, hash, salt);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        public ActionResult Get([FromQuery] string email)
        {
            try
            {
                _service.RequestPasswordReset(email);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}