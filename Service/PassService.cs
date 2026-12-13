using Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class PassService : IPassService
    {
        public int Post(string pass)
        {
            // zxcvbn throws on an empty string; an empty password is simply the weakest score
            if (string.IsNullOrEmpty(pass))
                return 0;

            return Zxcvbn.Core.EvaluatePassword(pass).Score;
        }
    }
}
