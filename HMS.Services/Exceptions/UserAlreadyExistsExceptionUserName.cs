using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Services.Exceptions
{
    public class UserAlreadyExistsExceptionUserName : AppException
    {
        public UserAlreadyExistsExceptionUserName(string userName)
            : base($"User with User Name '{userName}' already exists.", 409)
        {
        }
    }
}
