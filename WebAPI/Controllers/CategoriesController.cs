using Application.Interfaces;
using Application.Services;
using Application.ViewModels.CategoryDTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    public class CategoriesController : BaseController
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var result = await _categoryService.GetAllCategorys();
            return (result.IsSuccess == true) ? Ok(result) : BadRequest(result);
        }

        [HttpGet("id")]
        public async Task<IActionResult> GetAllCategoryById(int id)
        {
            var result = await _categoryService.GetCategoryById(id);
            return (result.IsSuccess == true) ? Ok(result) : BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDTO model)
        {
            var result = await _categoryService.CreateNewCategory(model);
            return (result.IsSuccess == true) ? Ok(result) : BadRequest(result);
        }
    }
}
