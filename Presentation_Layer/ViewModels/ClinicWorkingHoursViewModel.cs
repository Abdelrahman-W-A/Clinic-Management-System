namespace Presentation_Layer.ViewModels
{
    public class ClinicWorkingHoursViewModel
    {
        public Domain_Layer.Common.DayOfWeek DayOfWeek { get; set; }

        public TimeOnly? OpenTime { get; set; }

        public TimeOnly? CloseTime { get; set; }

    }
}