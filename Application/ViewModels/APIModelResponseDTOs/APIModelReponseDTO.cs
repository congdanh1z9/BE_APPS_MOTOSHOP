namespace Application.ViewModels.APIModelResponseDTOs
{
    public class APIModelReponseDTO
    {
        public int? Code { get; set; } 
        public string? Message { get; set; } = string.Empty;
        public List<string>? ErrorMessages { get; set; } = new List<string>();
        public bool? IsSuccess { get; set; } = false;
        public object? Data { get; set; }
    }

    public static class InitAPIModelReponseDTO
    {
        public static APIModelReponseDTO Create(
            int? code = null,
            string? message = null,
            List<string>? errorMessages = null,
            bool? isSuccess = null,
            object? data = null)
        {
            return new APIModelReponseDTO
            {
                Code = code,
                Message = message ?? string.Empty,
                ErrorMessages = errorMessages ?? new List<string>(),
                IsSuccess = isSuccess ?? false,
                Data = data
            };
        }
    }



}
