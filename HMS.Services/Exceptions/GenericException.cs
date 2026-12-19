using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Services.Exceptions
{
    public class GenericException : AppException
    {
        public GenericException(string errors, int statusCode)
            : base(errors, statusCode)
        {
        }
    }
}
