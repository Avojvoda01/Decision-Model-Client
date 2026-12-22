using System;
using System.Collections.Generic;
using System.Text;

namespace SystemOneClient.Models.Requests
{
    public class Request
    {

        public RequestHeader Header { get; } = new RequestHeader();
        public RequestBody Body { get; } = new RequestBody();


        public Request()
        {

        }

    }
}
