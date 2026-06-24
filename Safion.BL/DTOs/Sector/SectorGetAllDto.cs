namespace Safion.BL.DTOs.Sector
{
    public class SectorGetAllDto
    {
        public int SectorId { get; set; }
        public int SectorType { get; set; }
        public string SectorDescription { get; set; }
        public DateTime SectorCreatedAt { get; set; }
    }
}
