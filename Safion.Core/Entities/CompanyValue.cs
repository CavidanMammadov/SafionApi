namespace Safion.Core.Entities
{
    public class CompanyValue
    {
        public int CompanyValueId { get; set; }
        public string CompanyValueTitle { get; set; }
        public string CompanyValueDescription { get; set; }
        public string CompanyValueIcon { get; set; }
        public DateTime CompanyValueCreatedAt { get; set; } = DateTime.Now;
    }
}
