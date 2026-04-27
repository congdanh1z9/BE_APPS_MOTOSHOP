using Application.Interfaces;
using Application.ViewModels.ImageCarDTOs;
using AutoMapper;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Domain.Entities;

namespace Application.Services
{
    public class ImageCarService : IImageCarService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private const string Tag = "Image_Car";
        private readonly Cloudinary _cloudinary;

        public ImageCarService(IUnitOfWork unitOfWork, IMapper mapper, Cloudinary cloudinary)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cloudinary = cloudinary;
        }

        public async Task<bool> addNewImageForCar(CreateImageCarDTO model, int carId)
        {

            try
            {
                var uploadTasks = model.fileImages.Select(async image =>
                {
                    var uploadResult = await _cloudinary.UploadAsync(
                                            new ImageUploadParams
                                            {
                                                File = new FileDescription(image.FileName,
                                                                    image.OpenReadStream()),
                                                Tags = Tag
                                            }
                                        ).ConfigureAwait(false);
                    if (uploadResult == null || uploadResult.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        Console.WriteLine($"Image upload failed." + uploadResult.Error.Message);
                        return false;
                    }
                    else
                    {
                        var imageOfCar = new ImageCar {ImageLink = uploadResult.SecureUri.AbsoluteUri, CarId = carId , StageId = model.StageId};
                        await _unitOfWork.imageCarRepository.AddAsync(imageOfCar);
                        return true;
                    }
                }
                ).ToList();
            var results = await Task.WhenAll(uploadTasks);
            await _unitOfWork.SaveChangeAsync();
            return results.All(result => result);
            }
            catch (Exception ex) {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }
    }
}
