using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs
{
    public record LoginDTO(
        [Required, EmailAddress]
        string Email
          ,
        [Required, MinLength(6)]
        [DataType(DataType.Password)]
        string Password);
   
}
