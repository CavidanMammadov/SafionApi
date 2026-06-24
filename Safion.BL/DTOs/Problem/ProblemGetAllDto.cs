namespace Safion.BL.DTOs.Problem
{
    public class ProblemGetAllDto
    {
        public int ProblemId { get; set; }
        public string ProblemTitle { get; set; }
        public string ProblemDescription { get; set; }
        public string ProblemIcon { get; set; }
        public DateTime ProblemCreatedAt { get; set; }
    }
}
