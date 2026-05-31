using AutoMapper;
using Microsoft.Extensions.Configuration.UserSecrets;
using Safion.BL.DTOs.Auth;
using Safion.BL.Helpers;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class UserProfile :Profile
    {
        public UserProfile()
        {
            CreateMap<RegisterDto, User>()
              .ForMember(x => x.UserPasswordHash, x => x.MapFrom(y => HashHelper.HashPassword(y.UserPassword)));
        }
    }
}
