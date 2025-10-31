using AutoMapper;
using CRM_OrionTek_API.DTO;
using CRM_OrionTek_API.Models;
using NetTopologySuite.Geometries;

namespace CRM_OrionTek_API.Utilities
{
    public class AutoMapperProfiles: Profile
    {
        public AutoMapperProfiles(GeometryFactory geometryFactory) { 
            ConfigureMappingClients();
        }

        private void ConfigureMappingClients() {
            CreateMap<ClientDTO, Client>();
        }
        private void ConfigureMappingLocations() { 
            CreateMap<LocationDTO, Models.Location>();
        }
    }
}
