using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NovaCare.Modals.StaffModals
{
    public class StaffSchedule
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string StaffId { get; set; } = string.Empty;

        [ForeignKey(nameof(StaffId))]
        public Staff Staff { get; set; } = null!;

        [Required]
        public DayOfWeek DayOfWeek { get; set; }

        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }

        public bool IsWorkingDay { get; set; } = true;

        public string? UpdatedByStaffId { get; set; }
        public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
