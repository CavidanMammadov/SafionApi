namespace Safion.BL.DTOs.Condition
{
    public class ConditionGetAllDto
    {
        public int ConditionId { get; set; }
        public string ConditionDuration { get; set; }
        public string ConditionWorkingHours { get; set; }
        public string ConditionWorkingDays { get; set; }
        public string ConditionEmail { get; set; }
        public DateTime ConditionCreatedAt { get; set; }
    }
}
