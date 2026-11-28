using System;
using System.Collections.Generic;
using System.Linq;
using System.Messaging;
using System.Text;

namespace SendToMessageQueue__wo_Request_
{
    class Program
    {
        
        static void Main(string[] args)
        {
            System.Messaging.MessageQueue mqToNav = new MessageQueue("private\tonavision");
            mqToNav.Send("wakeup", "Navision MSMQ-BA");
        }
    }
}
