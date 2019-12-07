using System;
using System.Collections.Generic;
using KlinikMathilde.Core.ApplicationServices.Impl;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KlinikMathilde.UI.RestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingApplicationService _service;
        private readonly IAuthenticationHelper _authenticationHelper;

        public BookingController(IBookingApplicationService service, IAuthenticationHelper authenticationHelper)
        {
            _service = service;
            _authenticationHelper = authenticationHelper;
        }

        [HttpGet]
        public ActionResult<List<Object>> Get([FromQuery] int duration, string type, DateTime date)
        {
            try
            {
                if (string.IsNullOrEmpty(type))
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
                var token = accessToken[0].Substring(7);
                // Makes sure the user Id in the booking and the Id in the token is the same - for security
                _authenticationHelper.ValidateToken(TokenOption.Login, token, out ValidateTokenResult result);
                if (result.Id != booking.User.Id)
                {
                    return BadRequest("ID mismatch");
                }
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
                var token = accessToken[0].Substring(7);
                // Uses the validateToken method to get the ID 
                _authenticationHelper.ValidateToken(TokenOption.Login, token, out ValidateTokenResult result);

                return Ok(_service.DeleteBooking(id, result.Id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
