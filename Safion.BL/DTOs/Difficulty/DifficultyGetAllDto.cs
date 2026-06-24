namespace Safion.BL.DTOs.Difficulty
{
    public class DifficultyGetAllDto
    {
        public int DifficultyId { get; set; }
        public int DifficultySector { get; set; }
        public string DifficultyTitle { get; set; }
        public string DifficultyDescription { get; set; }
        public string DifficultyIcon { get; set; }
        public DateTime DifficultyCreatedAt { get; set; }
    }
}
