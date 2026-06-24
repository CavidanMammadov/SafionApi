namespace Safion.BL.DTOs.SocialMedia
{
    public class SocialMediaGetAllDto
    {
        public int SocialMediaId { get; set; }
        public int SocialMediaContactInfoId { get; set; }
        public int SocialMediaPlatform { get; set; }
        public string SocialMediaUrl { get; set; }
        public DateTime SocialMediaCreatedAt { get; set; }
    }
}
