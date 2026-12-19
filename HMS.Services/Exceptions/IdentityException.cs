using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Services.Exceptions
{
    public class IdentityException : AppException
    {
        public IdentityException(string errors)
            : base(errors, 400)
        {
        }
    }
}
