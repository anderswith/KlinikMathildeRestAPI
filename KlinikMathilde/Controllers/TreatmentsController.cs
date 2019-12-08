using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KlinikMathilde.Core.ApplicationServices;
using KlinikMathilde.Core.DomainServices.Filtering;
using KlinikMathilde.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KlinikMathilde.UI.RestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TreatmentsController: ControllerBase
    {
        private readonly ITreatmentApplicationService _treatmentService;
        public TreatmentsController(ITreatmentApplicationService treatmentService)
        {
            _treatmentService = treatmentService;
        }
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public ActionResult<List<Treatment>> GetAllTreatments([FromQuery] TreatmentFilter filter)
        {
            try
            {
                return Ok(_treatmentService.GetTreatmentsAsAdmin(filter));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Roles = "Administrator")]
        [HttpPut("{id}")]
        public ActionResult<Treatment> Put(int id, [FromBody] Treatment treatment)
        {
            if (id != treatment.Id)
            {
                return BadRequest("Parameter ID og behandlings ID stemmer ikke overens");
            }
            try
            {
                return Ok(_treatmentService.UpdateTreatment(treatment));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Administrator")]
        [HttpPost]
        public ActionResult<Treatment> Post([FromBody] Treatment addedTreatment)
        {
            try
            {
                return Ok(_treatmentService.CreateTreatment(addedTreatment));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
