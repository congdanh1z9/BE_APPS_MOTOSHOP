using Application.Interfaces;
using Application.ViewModels.CarDTOs;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace WebAPI.Controllers
{
    public class carsController : BaseController
    {
        private readonly ICarService _carService;

        public carsController(ICarService carService)
        {
            _carService = carService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCars()
        {
            var result = await _carService.GetCarsAsync();
            return (result.IsSuccess == true) ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCarById(int id)
        {
            var result = await _carService.GetCarByIdAsync(id);
            return (result.IsSuccess == true) ? Ok(result) : BadRequest(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchCarsByName(string? name)
        {
            var result = await _carService.SearchCar(name);
            return (result.IsSuccess == true) ? Ok(result) : BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm]CreateCarDTO createCarDTO)
        {
            var result = await _carService.CreateCar(createCarDTO);
            return (result.IsSuccess == true) ? Ok(result) : BadRequest(result);
        }

        [HttpPatch]
        public async Task<IActionResult> Update(UpdateCarDTO updateCarDTO)
        {
            var result = await _carService.UpdateCar(updateCarDTO);
            return (result.IsSuccess == true) ? Ok(result) : BadRequest(result);
        }

        [HttpPatch("quantity")]
        public async Task<IActionResult> UpdateQuantity(UpdateCarDTO updateCarDTO)
        {
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _carService.DeleteCar(id);
            return (result.IsSuccess == true) ? Ok(result) : BadRequest(result);
        }

    }
}
