namespace Safion.BL.DTOs.Essence
{
    public class EssenceGetAllDto
    {
        public int EssenceId { get; set; }
        public int EssenceSector { get; set; }
        public string EssenceTitle { get; set; }
        public string EssenceDescription { get; set; }
        public string EssenceIcon { get; set; }
        public DateTime EssenceCreatedAt { get; set; }
    }
}
