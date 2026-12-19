using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Services.Exceptions
{
    public class InvalidCredentialsException : AppException
    {
        public InvalidCredentialsException()
            : base("Invalid Phone Number or password.", 401)
        {
        }
    }
}
