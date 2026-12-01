namespace NovaCare.Shared.DTOs.StaffDTOs
{
    public class SaveWeeklyScheduleDto
    {
        public string StaffId { get; set; } = string.Empty;

        public string UpdatedByStaffId { get; set; } = string.Empty;

        public List<StaffScheduleDto> Schedules { get; set; } = new();
    }
}
