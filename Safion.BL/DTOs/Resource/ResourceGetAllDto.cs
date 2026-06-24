namespace Safion.BL.DTOs.Resource
{
    public class ResourceGetAllDto
    {
        public int ResourceId { get; set; }
        public string ResourceCategory { get; set; }
        public string ResourceLegalActName { get; set; }
        public string ResourceUrl { get; set; }
        public DateTime ResourceCreatedAt { get; set; }
    }
}
