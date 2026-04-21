using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public record RegisterDTO(
        [Required, MinLength(3)]
        string UserName,
        [Required, MinLength(6)]
        [DataType(DataType.Password)]
        string Password,
        [Required, EmailAddress]
        string Email,
        [Required, Phone]
        string PhoneNumber
        );
   
}
