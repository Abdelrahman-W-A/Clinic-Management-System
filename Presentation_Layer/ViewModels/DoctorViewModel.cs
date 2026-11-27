namespace Presentation_Layer.ViewModels
{
    public class DoctorViewModel
    {
        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;
        public IFormFile Image { get; set; } = default!;
        public string FieldOfStudy { get; set; } = default!;
        public string Experience { get; set; } = default!;
        public string JoinedClinic { get; set; } = default!;
        public decimal Cost { get; set; } = default!;
    }
}
