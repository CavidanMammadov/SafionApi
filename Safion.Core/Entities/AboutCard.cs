namespace Safion.Core.Entities
{
    public class AboutCard
    {
        public int AboutCardId { get; set; }
        public string AboutCardDescription { get; set; }
        public DateTime AboutCardCreatedAt { get; set; } = DateTime.Now;
    }
}
