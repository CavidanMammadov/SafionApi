namespace Safion.BL.DTOs.CompanyValue
{
    public class CompanyValueGetAllDto
    {
        public int CompanyValueId { get; set; }
        public string CompanyValueTitle { get; set; }
        public string CompanyValueDescription { get; set; }
        public string CompanyValueIcon { get; set; }
        public DateTime CompanyValueCreatedAt { get; set; }
    }
}
