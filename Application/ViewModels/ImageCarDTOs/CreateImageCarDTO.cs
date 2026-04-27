using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.ImageCarDTOs
{
    public class CreateImageCarDTO
    {
        public List<IFormFile> fileImages { get; set; }
        //public int? CarId { get; set; }
        public int StageId { get; set; }
    }
}
