using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KlinikMathilde.Core.ApplicationServices;
using KlinikMathilde.Core.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KlinikMathilde.UI.RestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TreatmentsVisitorController : ControllerBase
    {
        private readonly ITreatmentApplicationService _treatmentService;
        public TreatmentsVisitorController(ITreatmentApplicationService treatmentService)
        {
            _treatmentService = treatmentService;
        }

        [HttpGet]
        public ActionResult<List<Treatment>> GetAllTreatments([FromQuery] string categoryName)
        {
            try
            {
                return Ok(_treatmentService.GetTreatments(categoryName));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}