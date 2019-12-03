using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KlinikMathilde.Core.ApplicationServices;
using KlinikMathilde.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KlinikMathilde.UI.RestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TreatmentController: ControllerBase
    {
        private ITreatmentApplicationService _serv;
        public TreatmentController(ITreatmentApplicationService serv)
        {
            this._serv = serv;
        }

        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public ActionResult<List<Treatment>> GetAllTreatments([FromQuery] string categoryName)
        {
            try
            {
                return Ok(_serv.GetTreatmentsAsAdmin(categoryName));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrator")]
        public ActionResult<Treatment> Put(int id, [FromBody] Treatment treatment)
        {
            if (id != treatment.Id)
            {
                return BadRequest("Parameter ID and Treatment ID do not match");
            }
            try
            {
                return Ok(_serv.UpdateTreatment(treatment));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public ActionResult<Treatment> Post([FromBody] Treatment addedTreatment)
        {
            try
            {
                return Ok(_serv.CreateTreatment(addedTreatment));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
