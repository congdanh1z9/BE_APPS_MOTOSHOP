using Application.ViewModels.AccountDTOs;
using Application.ViewModels.CarDTOs;
using Application.ViewModels.CategoryDTOs;
using Application.ViewModels.ImageCarDTOs;
using AutoMapper;
using Domain.Entities;

namespace Infrastructure
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            CreateMap<ViewCarDTO, Car>().ReverseMap()
                .ForPath(x => x.BrandName, src => src.MapFrom(x => x.Brand.Name))
                .ForPath(x => x.OriginName, src => src.MapFrom(x => x.Origin.Name))
                .ForPath(x => x.SupplierName, src => src.MapFrom(x => x.Supplier.Name))
                .ForPath(x => x.CategoryName, src => src.MapFrom(x => x.Category.Name));
            CreateMap<CreateCarDTO, Car>().ReverseMap();
            CreateMap<UpdateCarDTO, Car>().ReverseMap();

            CreateMap<LoginDTO, Account>().ReverseMap();
            CreateMap<RegisterDTO, Account>().ReverseMap();

            CreateMap<ViewCategoryDTO, Category>().ReverseMap();
            CreateMap<CreateCategoryDTO, Category>().ReverseMap();

            CreateMap<CreateImageCarDTO, ImageCar>().ReverseMap();


        }
    }
}
