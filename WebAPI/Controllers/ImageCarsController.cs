using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    public class ImageCarsController : BaseController
    {
        private readonly IImageCarService _imageCarService;

        public ImageCarsController(IImageCarService imageCarService)
        {
            _imageCarService = imageCarService;
        }
    }
}
