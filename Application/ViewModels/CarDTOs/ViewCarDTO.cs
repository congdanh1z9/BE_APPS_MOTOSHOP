
namespace Application.ViewModels.CarDTOs
{
    public class ViewCarDTO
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
        public List<string>? ImagesLink { get; set; }
        public string? SupplierName { get; set; }
        public string? BrandName { get; set; }
        public string? CategoryName{ get; set; }
        public string? OriginName { get; set; }
    }
}
