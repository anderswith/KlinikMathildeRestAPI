using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KlinikMathilde.Core.ApplicationServices;
using KlinikMathilde.Core.DomainServices.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KlinikMathilde.UI.RestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResetPasswordController : ControllerBase
    {
        private readonly IUserApplicationService _service;

        public ResetPasswordController(IUserApplicationService service)
        {
            _service = service;
        }
        [HttpPost]
        public ActionResult Post([FromBody] ResetPasswordModel userInput)
        {
            try
            {
                _service.ResetPassword(userInput);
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