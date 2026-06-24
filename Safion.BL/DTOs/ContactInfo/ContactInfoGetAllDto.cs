namespace Safion.BL.DTOs.ContactInfo
{
    public class ContactInfoGetAllDto
    {
        public int ContactInfoId { get; set; }
        public string ContactInfoEmail { get; set; }
        public string ContactInfoPhone { get; set; }
        public string ContactInfoAddress { get; set; }
        public DateTime ContactInfoCreatedAt { get; set; }
    }
}
