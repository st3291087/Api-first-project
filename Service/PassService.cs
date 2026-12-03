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
            //Where does the minimum score come from? The assignment asks to read the threshold from the configuration with IConfiguration, not to write it as a number in the code
            int res= Zxcvbn.Core.EvaluatePassword(pass).Score;
            return res;

        }
    }
}
