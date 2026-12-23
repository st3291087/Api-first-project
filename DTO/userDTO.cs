using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTO
{
    
    public record UserDTOResponse(int id,string FirstName,string LastName, string Email);
    public record UserDTORequest([Required] string FirstName, [Required] string LastName, [Required ][EmailAddress] string Email, [Required] string Password);
    //This DTO carries a Password: is it used only as a request (login)? A DTO with a Password must never be returned to the client
    public record UserloginDTO(
   

    [Required]

    string Password,
         [Required]
    [EmailAddress]
    string Email
    );


}
