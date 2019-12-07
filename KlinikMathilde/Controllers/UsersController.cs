using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KlinikMathilde.Core.ApplicationServices;
using KlinikMathilde.Core.DomainServices.Filtering;
using KlinikMathilde.Core.DomainServices.Helpers;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;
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
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IPasswordValidator _validator;

        public UsersController(IUserApplicationService service, IAuthenticationHelper authHelper, IPasswordValidator validator)
        {
            _service = service;
            _authenticationHelper = authHelper;
            _validator = validator;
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
                // Uses the validateToken method to get the ID 
                _authenticationHelper.ValidateToken(token, out var result);
                if (result.Id != id)
                {
                    return BadRequest("Mismatch between ID's");
                }

                return Ok(_service.GetUserById(id));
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
                //Throws an exception if the password is invalid
                _validator.ValidatePassword(addedUser.Password);

                _authenticationHelper.CreatePasswordHash(addedUser.Password, out byte[] hash, out byte[] salt);
                var user = _service.AddUser(addedUser, hash, salt);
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
                var token = accessToken[0].Substring(7);

                _authenticationHelper.ValidateToken(token, out var result);
                if (result.Id != updatedUser.Id)
                {
                    return BadRequest("The token and user doesn't share the same id");
                }

                var user = _service.UpdateUser(updatedUser);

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

    }

}