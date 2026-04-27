using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.CarDTOs
{
    public class UpdateCarDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public string? CarType { get; set; }
        public string? Color { get; set; }
        public decimal? Weight { get; set; }
        public string? Leight_Width_height { get; set; }
        public int? SupplierId { get; set; }
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
        public int? OriginId { get; set; }
    }
}
