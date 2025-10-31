namespace CRM_OrionTek_API.DTOs
{
    public class LocationDto
    {
        public int LocationId { get; set; }
        public int CountryId { get; set; }
        public string? CountryName { get; set; }
        public int ProvinceId { get; set; }
        public string? ProvinceName { get; set; }
        public int MunicipalityId { get; set; }
        public string? MunicipalityName { get; set; }
        public int DistrictId { get; set; }
        public string? DistrictName { get; set; }
        public int SectorId { get; set; }
        public string? SectorName { get; set; }
    }
}
