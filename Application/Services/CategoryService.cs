using Application.Interfaces;
using Application.ViewModels.APIModelResponseDTOs;
using Application.ViewModels.CategoryDTOs;
using AutoMapper;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<APIModelReponseDTO> CreateNewCategory(CreateCategoryDTO model)
        {
            try
            {
                var newCategory = _mapper.Map<Category>(model);
                if (newCategory != null)
                {
                    _unitOfWork.categoryRepository.AddAsync(newCategory);
                    if(await _unitOfWork.SaveChangeAsync() > 0)
                    {
                        return InitAPIModelReponseDTO.Create(200, "Add New Category Successfully", null, true, null);
                    }
                    else
                    {
                        return InitAPIModelReponseDTO.Create(500, "Add New Category Faild", null, false, null);
                    }
                }
                else
                {
                    return InitAPIModelReponseDTO.Create(400, "Data Not Available", null, false, null);
                }
            }
            catch (Exception ex)
            {
                return InitAPIModelReponseDTO.Create(500, "Exception When Received", new List<string> { ex.InnerException.ToString() }, false, null);
            }
        }


        public async Task<APIModelReponseDTO> GetAllCategorys()
        {
            try
            {
                var categories = await _unitOfWork.categoryRepository.GetAllAsync();
                return InitAPIModelReponseDTO.Create(200, "Received Successfully", null, true, _mapper.Map<IEnumerable<ViewCategoryDTO>>(categories));
            }
            catch (Exception ex) 
            {
                return InitAPIModelReponseDTO.Create(500, "Exception When Received", new List<string> { ex.InnerException.ToString() }, false, null);
            }
        }

        public async Task<APIModelReponseDTO> GetCategoryById(int id)
        {
            try
            {
                var category = await _unitOfWork.categoryRepository.GetByIdAsync(id);
                return InitAPIModelReponseDTO.Create(200, "Received Successfully", null, true, _mapper.Map<ViewCategoryDTO>(category));
            }
            catch (Exception ex)
            {
                return InitAPIModelReponseDTO.Create(500, "Exception When Received", new List<string> { ex.InnerException.ToString() }, false, null);
            }
        }
    }
}
