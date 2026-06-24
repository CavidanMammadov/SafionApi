namespace Safion.BL.DTOs.EssenceCard
{
    public class EssenceCardGetAllDto
    {
        public int EssenceCardId { get; set; }
        public int EssenceCardSector { get; set; }
        public string EssenceCardTitle { get; set; }
        public string EssenceCardDescription { get; set; }
        public string EssenceCardIcon { get; set; }
        public DateTime EssenceCardCreatedAt { get; set; }
    }
}
