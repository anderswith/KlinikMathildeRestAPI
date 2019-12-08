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
    public class UsersAdminController: ControllerBase
    {
        private readonly IUserApplicationService _service;

        public UsersAdminController(IUserApplicationService service)
        {
            _service = service;
        }

        // GET api/values
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public ActionResult<FilteredList<User>> Get([FromQuery] UserFilter filter)
        {
            try
            {
                if (filter.SearchWord == "undefined")
                {
                    filter.SearchWord = null;
                }
                return Ok(_service.GetAllUsers(filter));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Administrator")]
        [HttpPut("{id}")]
        public ActionResult<User> Put(int id, [FromBody] User updatedUser)
        {
            if (id < 1 || id != updatedUser.Id)

            {
                return BadRequest("Parameter ID skal være det samme som bruger ID");
            }
            try
            {
                //var accessToken = Request.Headers["Authorization"];
                //string token = accessToken[0].Substring(7);
                var user = _service.UpdateUserAdmin(updatedUser);

                return Ok(new
                {
                    id = user.Id,
                    email = user.Email,
                    bookings = user.Bookings,
                    phonenumber = user.Phonenumber,
                    name = user.Name
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [Authorize(Roles = "Administrator")]
        [HttpDelete("{id}")]
        public ActionResult<User> Delete(int id)
        {
            try
            {
                return Ok(_service.DeleteUser(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

    }
}
