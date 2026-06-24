namespace Safion.BL.DTOs.MissionVision
{
    public class MissionVisionGetAllDto
    {
        public int MissionVisionId { get; set; }
        public string MissionVisionTitle { get; set; }
        public string MissionVisionDescription { get; set; }
        public string MissionVisionIcon { get; set; }
        public DateTime MissionVisionCreatedAt { get; set; }
    }
}
