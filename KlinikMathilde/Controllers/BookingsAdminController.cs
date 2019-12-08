using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KlinikMathilde.Core.ApplicationServices.Impl;
using KlinikMathilde.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KlinikMathilde.UI.RestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingAdminController : ControllerBase
    {
        private readonly IBookingApplicationService _service;

        public BookingAdminController(IBookingApplicationService service)
        {
            _service = service;
        }
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public ActionResult<List<Booking>> GetAllTBookings()
        {
            try
            {
                return Ok(_service.GetBookings());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Administrator")]
        [HttpDelete("{id}")]
        public ActionResult<Booking> Delete(int id)
        {
            try
            {
                return Ok(_service.DeleteBookingAsAdmin(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}