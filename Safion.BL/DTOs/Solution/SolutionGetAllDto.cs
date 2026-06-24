namespace Safion.BL.DTOs.Solution
{
    public class SolutionGetAllDto
    {
        public int SolutionId { get; set; }
        public int SolutionSector { get; set; }
        public string SolutionTitle { get; set; }
        public string SolutionDescription { get; set; }
        public string SolutionIcon { get; set; }
        public DateTime SolutionCreatedAt { get; set; }
    }
}
