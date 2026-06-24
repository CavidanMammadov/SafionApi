namespace Safion.BL.DTOs.PackageOption
{
    public class PackageOptionGetAllDto
    {
        public int PackageOptionId { get; set; }
        public int PackageOptionPackageId { get; set; }
        public int PackageOptionSectionId { get; set; }
        public string PackageOptionDataString { get; set; }
        public DateTime PackageOptionCreatedAt { get; set; }
    }
}
