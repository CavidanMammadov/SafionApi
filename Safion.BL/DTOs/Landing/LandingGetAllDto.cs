namespace Safion.BL.DTOs.Landing
{
    public class LandingGetAllDto
    {
        public int LandingId { get; set; }
        public string LandingTitle { get; set; }
        public string LandingHighlight { get; set; }
        public string LandingDescription { get; set; }
        public string LandingImage { get; set; }
        public DateTime LandingCreatedAt { get; set; }
    }
}
