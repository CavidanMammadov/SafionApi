namespace Safion.BL.DTOs.Application
{
    public class ApplicationGetAllDto
    {
        public int ApplicationId { get; set; }
        public string ApplicationFullName { get; set; }
        public string ApplicationPosition { get; set; }
        public string ApplicationCompanyName { get; set; }
        public string ApplicationEmail { get; set; }
        public string ApplicationPhone { get; set; }
        public string ApplicationSector { get; set; }
        public string ApplicationEmployeeCount { get; set; }
        public int? ApplicationFacilityCount { get; set; }
        public int? ApplicationRequestedFacilityCount { get; set; }
        public string ApplicationDescription { get; set; }
        public string ApplicationFilePath { get; set; }
        public DateTime ApplicationStartDate { get; set; }
        public DateTime ApplicationCreatedAt { get; set; }
    }
}
