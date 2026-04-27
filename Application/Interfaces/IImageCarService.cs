using Application.ViewModels.APIModelResponseDTOs;
using Application.ViewModels.ImageCarDTOs;

namespace Application.Interfaces
{
    public interface IImageCarService
    {
        Task<bool> addNewImageForCar(CreateImageCarDTO model, int carId);
    }
}
