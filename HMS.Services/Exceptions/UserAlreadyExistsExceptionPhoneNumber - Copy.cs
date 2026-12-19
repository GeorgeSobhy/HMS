using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Services.Exceptions
{
    public class UserAlreadyExistsExceptionPhoneNumber : AppException
    {
        public UserAlreadyExistsExceptionPhoneNumber(string phoneNumber)
            : base($"User with Phone Number '{phoneNumber}' already exists.", 409)
        {
        }
    }
}
