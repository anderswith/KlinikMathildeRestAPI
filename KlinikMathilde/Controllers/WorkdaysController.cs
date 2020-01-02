using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KlinikMathilde.Core.ApplicationServices;
using KlinikMathilde.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KlinikMathilde.UI.RestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkdaysController : ControllerBase
    {
        private readonly IWorkdayApplicationService _service;

        public WorkdaysController(IWorkdayApplicationService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Administrator")]
        [HttpPost]
        public ActionResult<Workday> Post([FromBody] List<Workday> toAdd)
        {
            try
            {
                if (toAdd.Count == 1)
                {
                    return Ok(_service.AddWorkday(toAdd[0]));
                }
                else
                {
                    return Ok(_service.AddWorkdayRange(toAdd));
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Administrator")]
        [HttpDelete("{id}")]
        public ActionResult<Workday> Delete(int id)
        {
            try
            {
                return Ok(_service.DeleteWorkday(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}