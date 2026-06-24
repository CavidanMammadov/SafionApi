using AutoMapper;
using Safion.BL.DTOs.ContactInfo;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class ContactInfoProfile : Profile
    {
        public ContactInfoProfile()
        {
            CreateMap<ContactInfoCreateDto, ContactInfo>();
            CreateMap<ContactInfoUpdateDto, ContactInfo>();
            CreateMap<ContactInfo, ContactInfoGetAllDto>();
        }
    }
}
