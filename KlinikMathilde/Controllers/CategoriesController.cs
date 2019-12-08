using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KlinikMathilde.Core.ApplicationServices.Impl;
using KlinikMathilde.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KlinikMathilde.UI.RestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryApplicationService _categoryService;
        public CategoriesController(ICategoryApplicationService categoryService)
        {
            _categoryService = categoryService;
        }
        [HttpGet]
        public ActionResult<List<Category>> GetAllCategories()
        {
            try
            {
                return Ok(_categoryService.GetCategories());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        public ActionResult<Category> Post([FromBody] Category addedCategory)
        {
            try
            {
                return Ok(_categoryService.CreateCategory(addedCategory));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Roles = "Administrator")]
        [HttpPut("{id}")]
        public ActionResult<Category> Put(int id, [FromBody] Category category)
        {
            if (id != category.Id)
            {
                return BadRequest("Parameter ID og kategori ID stemmer ikke overens");
            }
            try
            {
                return Ok(_categoryService.UpdateCategory(category));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Roles = "Administrator")]
        [HttpDelete("{id}")]
        public ActionResult<Category> Delete(int id)
        {
            try
            {
                return Ok(_categoryService.DeleteCategory(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
