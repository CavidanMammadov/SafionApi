namespace Safion.Core.Entities
{
    public class Sector
    {
        public int SectorId { get; set; }
        public int SectorType { get; set; }
        public string SectorDescription { get; set; }
        public DateTime SectorCreatedAt { get; set; } = DateTime.Now;
    }
}
