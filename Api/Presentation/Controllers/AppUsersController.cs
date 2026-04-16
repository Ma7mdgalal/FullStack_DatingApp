using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Contracts;
using Application.DTOs;
using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppUsersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public AppUsersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var usersDTOs = await _unitOfWork._appUserRepo.GetAllUsersAsync();
            return Ok(usersDTOs);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
                var userDTO = await _unitOfWork._appUserRepo.GetUserByIdAsync(id);     
                return Ok(userDTO);
        }
        [HttpPost]
        public async Task<IActionResult> AddUser(AppUserDTO userDTO)
        {
            if(!ModelState.IsValid || userDTO == null || string.IsNullOrEmpty(userDTO.UserName))
            {
                throw new BadRequestException("Invalid user data.");
            }
            
                await _unitOfWork._appUserRepo.AddUserAsync(userDTO);
                await _unitOfWork.SaveChangesAsync();
                return Ok("User added successfully.");
           
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
           await _unitOfWork._appUserRepo.DeleteUserAsync(id);
           await _unitOfWork.SaveChangesAsync();
              return Ok("User deleted successfully.");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] AppUserDTO userDTO)
        {
            if(!ModelState.IsValid || userDTO == null || string.IsNullOrEmpty(userDTO.UserName))
            {
                throw new BadRequestException("Invalid user data.");
            }
          
                await _unitOfWork._appUserRepo.UpdateUserAsync(id, userDTO);
                await _unitOfWork.SaveChangesAsync();
                return Ok("User updated successfully.");

        }
    }
}