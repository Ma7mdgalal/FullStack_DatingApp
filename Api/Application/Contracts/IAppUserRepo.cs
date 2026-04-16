using Application.DTOs;
using Domain.Entities;

namespace Application.Contracts
{
    public interface IAppUserRepo
    {
        Task<AppUserDTO> GetUserByIdAsync(int id);
        Task AddUserAsync(AppUserDTO user);

        Task DeleteUserAsync(int id);

        Task<IEnumerable<AppUserDTO>> GetAllUsersAsync();

        Task UpdateUserAsync(int id , AppUserDTO user);
    }
}