namespace NovaCare.Shared.DTOs.StaffDTOs
{
    public class StaffScheduleDto
    {
        public int Id { get; set; }

        public string StaffId { get; set; } = string.Empty;

        public DayOfWeek DayOfWeek { get; set; }

        public TimeSpan? StartTime { get; set; }

        public TimeSpan? EndTime { get; set; }

        public bool IsWorkingDay { get; set; }

        public string? UpdatedByName { get; set; }
        public DateTime? LastUpdatedAt { get; set; }

        public string DayName => DayOfWeek.ToString();
        public List<StaffScheduleDto> Schedules { get; set; } = new();
        public string FormattedHours =>
            IsWorkingDay && StartTime.HasValue && EndTime.HasValue
                ? $"{DateTime.Today.Add(StartTime.Value):h:mm tt} – {DateTime.Today.Add(EndTime.Value):h:mm tt}"
                : "Off Duty";
    }

}
