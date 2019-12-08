using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KlinikMathilde.Core.ApplicationServices;
using KlinikMathilde.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KlinikMathilde.UI_RestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WebpageController : ControllerBase
    {
        private readonly IWebpageSectionApplicationService _service;

        public WebpageController(IWebpageSectionApplicationService service)
        {
            _service = service;
        }
        [HttpGet("{id}")]
        public ActionResult<WebpageSection> Get(string id)
        {
            
            try
            {
                return Ok(_service.GetWebpageSection(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Roles = "Administrator")]
        [HttpPut("{id}")]
        public ActionResult<WebpageSection> Put(string id, [FromBody] WebpageSection updatedSection)
        {
            if (id != updatedSection.Section)

            {
                return BadRequest("Parameter ID skal være det samme som sektions ID");
            }
            try
            {
                return Ok(_service.UpdateWebSection(updatedSection));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}