using Application.ViewModels.APIModelResponseDTOs;
using Application.ViewModels.CarDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ICarService
    {
        Task<APIModelReponseDTO> GetCarsAsync();
        Task<APIModelReponseDTO> GetCarByIdAsync(int Id);
        Task<APIModelReponseDTO> SearchCar(string input);
        Task<APIModelReponseDTO> CreateCar(CreateCarDTO model);
        Task<APIModelReponseDTO> UpdateCar(UpdateCarDTO model);
        Task<APIModelReponseDTO> DeleteCar(int id);
    }
}
