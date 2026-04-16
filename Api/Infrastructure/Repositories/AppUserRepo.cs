using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Contracts;
using Application.DTOs;
using Application.DTOs.DTOConversions;
using Domain.Entities;
using Domain.Exceptions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class AppUserRepo : IAppUserRepo
    {
         private readonly AppDbContext _context;
// constructor
    public AppUserRepo(AppDbContext context)
    {
        _context = context;
    }

    // Implementing the methods defined in IAppUserRepo

        public async Task<AppUserDTO> GetUserByIdAsync(int id)
        {
            
                var user = await _context.AppUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
                if (user == null)
                {
                    throw new NotFoundException(nameof(AppUser), id);
                }
                return AppUserConversion.ToDTO(user);
             
        }

        public async Task<IEnumerable<AppUserDTO>> GetAllUsersAsync()
        {
            var users = await _context.AppUsers.AsNoTracking().ToListAsync();
            if (users == null || !users.Any())
            {
                throw new NotFoundException(nameof(AppUser), 0);
            }
            return users.Select(AppUserConversion.ToDTO);
        }
        public async Task  AddUserAsync(AppUserDTO user)
        {
            var userEntity = AppUserConversion.ToEntity(user);
            await _context.AppUsers.AddAsync(userEntity);
        }

        public async Task  DeleteUserAsync(int id)
        {
            var userEntity = await _context.AppUsers.FindAsync(id);
            if (userEntity == null)
            {
                throw new NotFoundException(nameof(AppUser), id);
            }
            _context.AppUsers.Remove(userEntity);
        }


        public async Task  UpdateUserAsync(int id, AppUserDTO userDTO)
        {
            var existingUser = await _context.AppUsers.FindAsync(id);
            if (existingUser is  null)
            {
                throw new NotFoundException(nameof(AppUser), id);
            }
            existingUser.UserName = userDTO.UserName;
        }
    }
}