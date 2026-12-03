using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entity
{
    //In C#, types are written in PascalCase: LogUser (and name the file LogUser.cs)
    public class loguser
    {
      

        public string Email { get; set; }
      
        public string Password { get; set; }
    }
}
