using Application.Interfaces;
using Application.ViewModels.APIModelResponseDTOs;
using Application.ViewModels.CarDTOs;
using AutoMapper;
using Domain.Entities;
using System.Linq.Expressions;

namespace Application.Services
{
    public class CarService : ICarService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IImageCarService _imageCarService;

        public CarService(IUnitOfWork unitOfWork, IMapper mapper, IImageCarService imageCarService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _imageCarService = imageCarService;
        }

        public async Task<APIModelReponseDTO> CreateCar(CreateCarDTO model)
        {
            try
            {
                var newCar = _mapper.Map<Car>(model);
                await _unitOfWork.carRepository.AddAsync(newCar);

                if (await _unitOfWork.SaveChangeAsync() > 0)
                {
                    
                    var uploadStatus = await _imageCarService.addNewImageForCar(model.imageDTO, newCar.Id);
                    if (uploadStatus == true)
                    {

                        return InitAPIModelReponseDTO.Create(200, "Add New Car Successfull", null, false, null);
                    }
                    else
                    {
                        return InitAPIModelReponseDTO.Create(400, "upload image for New Car Faild", null, false, null);
                    }
                }
                else
                {
                    return InitAPIModelReponseDTO.Create(500, "Add New Car Faild", null, true, null);
                }

                
                
            }
            catch (Exception ex)
            {
                return InitAPIModelReponseDTO.Create(500, "Exception", new List<string> {ex.Message ?? string.Empty}, false, null);
            }
        }

        public async Task<APIModelReponseDTO> DeleteCar(int id)
        {
            try
            {
                var checkCar = await _unitOfWork.carRepository.GetByIdAsync(id);
                if (checkCar == null)
                {
                    return InitAPIModelReponseDTO.Create(404, "Not Found", null, false, null);
                }
                checkCar.IsDeleted = true;
                if(await _unitOfWork.SaveChangeAsync() > 0)
                {
                    return InitAPIModelReponseDTO.Create(200, "Soft Delete Successfull", null, true, null);
                }
                else
                {
                    return InitAPIModelReponseDTO.Create(400, "Soft Delete Faild", null, false, null);
                }
            }
            catch (Exception ex) 
            {
                return InitAPIModelReponseDTO.Create(500,"Exception", new List<string> { ex.Message ?? string.Empty }, false,null);
            }
        }

        public async Task<APIModelReponseDTO> GetCarByIdAsync(int Id)
        {
            var response = new APIModelReponseDTO();
            try
            {
                var car = await _unitOfWork.carRepository.GetByIdAsync(Id);
                if(car != null)
                {
                    response.IsSuccess = true;
                    response.Data = _mapper.Map<ViewCarDTO>(car);
                    response.Message = "Received Successfully";
                    response.Code = 200;
                    return response;
                }
                response.IsSuccess = false;
                response.Message = "Not Found Car";
                response.Code = 404;
            }
            catch (Exception ex) {
                response.IsSuccess = false;
                response.Message = "Exception";
                response.ErrorMessages  = new List<string> { ex.Message};
                response.Code = 400;
            }
            return response;
        }

        public async Task<APIModelReponseDTO> GetCarsAsync()
        {
            var response = new APIModelReponseDTO();
            try
            {
            
                var cars = await _unitOfWork.carRepository.GetAllAsync(includes: new Expression<Func<Car, object>>[]
                                                                            {
                                                                                x => x.Supplier,
                                                                                x => x.Brand,
                                                                                x => x.Origin,
                                                                                x => x.ImageCars,
                                                                                x => x.Category
                                                                            });
                if (cars.Any())
                {
                    var car = 
                    response.IsSuccess = true;
                    response.Data = _mapper.Map<IEnumerable<ViewCarDTO>>(cars);
                    response.Message = "Received Cars Successfully";
                    response.Code = 200;
                    return response;
                }
                response.IsSuccess = false;
                response.Message = "Not Found Cars";
                response.Code = 404;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Exception";
                response.ErrorMessages = new List<string> { ex.Message };
                response.Code = 400;
            }
            return response;
        }

        public async Task<APIModelReponseDTO> SearchCar(string input)
        {
            try
            {
                var cars = _unitOfWork.carRepository.GetAllAsync(x => x.Name.ToLower().Contains(input.ToLower()));
                return InitAPIModelReponseDTO.Create(code: 200, "Received Successfull", null, true, _mapper.Map<IEnumerable<ViewCarDTO>>(cars));
            }
            catch (Exception ex)
            {
                return  InitAPIModelReponseDTO.Create(code: 500, message: "Exception", errorMessages: new List<string> { ex.Message ?? string.Empty }, isSuccess: false);
            }
        }

        public async Task<APIModelReponseDTO> UpdateCar(UpdateCarDTO model)
        {
            try
            {
                var checkCar = await _unitOfWork.carRepository.GetByIdAsync(model.Id);
                if (checkCar == null)
                {
                    return InitAPIModelReponseDTO.Create(404, "Car not found. Unable to update information.", null, false, null);
                }
                _mapper.Map(model, checkCar);
                if (await _unitOfWork.SaveChangeAsync() > 0)
                {
                    return InitAPIModelReponseDTO.Create(200, "Update New Car Successfull", null, true, null);
                }
                return InitAPIModelReponseDTO.Create(400, "Failed to update car information. No changes were made.", null, false, null);
            }
            catch (Exception ex)
            {
                return InitAPIModelReponseDTO.Create(500, "An exception occurred while updating the car.", new List<string> { ex.Message ?? string.Empty }, false, null);
            }
        }
    }
}
