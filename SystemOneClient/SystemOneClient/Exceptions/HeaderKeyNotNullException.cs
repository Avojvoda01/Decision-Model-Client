using System;
using System.Collections.Generic;
using System.Text;

namespace SystemOneClient.Exceptions
{
    internal class HeaderKeyNotNullException : Exception
    {

        public HeaderKeyNotNullException(string message) : base(message)
        {
        }
    }


    internal class HeaderValueNotNullException : Exception
    {
        public HeaderValueNotNullException(string message) : base(message)
        {
        }
    }
}
