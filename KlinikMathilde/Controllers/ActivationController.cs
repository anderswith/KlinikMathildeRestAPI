using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KlinikMathilde.Core.ApplicationServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KlinikMathilde.UI.RestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActivationController : ControllerBase
    {
        private readonly IUserApplicationService _service;

        public ActivationController(IUserApplicationService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<string> Get([FromQuery] string token)
        {
            try
            {
                _service.ActivateUser(token);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
