using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.DTOs.DTOConversions
{
    public class AppUserConversion
    {
        public static AppUserDTO ToDTO(AppUser user)
        {
            return new AppUserDTO(user.UserName!);
        }
        public static AppUser ToEntity(AppUserDTO userDTO)
        {
            return new AppUser
            {
                UserName = userDTO.UserName
            };
        }
    }
}