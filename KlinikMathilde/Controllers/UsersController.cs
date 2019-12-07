using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KlinikMathilde.Core.ApplicationServices;
using KlinikMathilde.Core.DomainServices.Filtering;
using KlinikMathilde.Core.DomainServices.Helpers;
using KlinikMathilde.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KlinikMathilde.UI.RestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserApplicationService _service;

        public UsersController(IUserApplicationService service)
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

        // GET api/values/5
        [Authorize]
        [HttpGet("{id}")]
        public ActionResult<User> Get(int id)
        {
            try
            {
                var accessToken = Request.Headers["Authorization"];
                string token = accessToken[0].Substring(7);
                return Ok(_service.GetUserById(id, token));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST api/values
        [HttpPost]
        public ActionResult<User> Post([FromBody] UserCreationModel addedUser)
        {
            try
            {
                var user = _service.AddUser(addedUser);
                return Ok(new { user.Name, user.Phonenumber, user.Email, });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        // PUT api/values/5
        [Authorize]
        [HttpPut("{id}")]
        public ActionResult<User> Put(int id, [FromBody] User updatedUser)
        {
            if (id < 1 || id != updatedUser.Id)

            {
                return BadRequest("Parameter ID must be the same as User ID");
            }
            try
            {
                var accessToken = Request.Headers["Authorization"];
                string token = accessToken[0].Substring(7);
                var user = _service.UpdateUser(updatedUser, token);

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

        // DELETE api/values/5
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