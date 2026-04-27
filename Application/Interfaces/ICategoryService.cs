using Application.ViewModels.APIModelResponseDTOs;
using Application.ViewModels.CategoryDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ICategoryService
    {
        public Task<APIModelReponseDTO> GetAllCategorys();
        public Task<APIModelReponseDTO> GetCategoryById(int id);
        public Task<APIModelReponseDTO> CreateNewCategory(CreateCategoryDTO model);
    }
}
