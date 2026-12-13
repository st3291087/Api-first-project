using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTO
{
    
    public record UserDTOResponse(int id,string FirstName,string LastName, string Email);
    public record UserDTORequest([Required] string FirstName, [Required] string LastName, [Required ][EmailAddress] string Email, [Required] string Password);
    public record UserloginDTO(
   

    [Required]

    string Password,
         [Required]
    [EmailAddress]
    string Email
    );


}
