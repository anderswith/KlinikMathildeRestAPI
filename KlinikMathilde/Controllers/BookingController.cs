using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KlinikMathilde.Core.ApplicationServices.Impl;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KlinikMathilde.UI.RestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private IBookingApplicationService _service;

        public BookingController(IBookingApplicationService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<Object>> Get([FromQuery] int duration, string type, DateTime date)
        {
            try
            {
                if (String.IsNullOrEmpty(type))
                {
                    return BadRequest("You must type in a GET type");
                }
                if (type.Equals("AvailableDays"))
                {
                    return Ok(_service.GetAvailableDays(date));
                }
                else if (type.Equals("AvailableBookingTimes"))
                {
                    return Ok(_service.GetAvailableBookingTimes(duration, date));
                }
                else
                {
                    return BadRequest("You must type in a GET type");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        public ActionResult<Booking> Post([FromBody] Booking booking)
        {
            try
            {
                var accessToken = Request.Headers["Authorization"];
                string token = accessToken[0].Substring(7);                   
                return Ok(_service.AddBooking(booking, token));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("{id}")]
        public ActionResult<Booking> Delete(int id)
        {
            try
            {
                var accessToken = Request.Headers["Authorization"];
                string token = accessToken[0].Substring(7);    
                return Ok(_service.DeleteBooking(id, token));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
