using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Http;
using System.Runtime.Remoting.Channels.Tcp;
using InfiniteRemotingServer;

namespace InfiniteServicesHost
{
    class Server
    {
        static void Main(string[] args)
        {
            // create a new channel

            //HttpChannel c = new HttpChannel(83);

            TcpChannel c = new TcpChannel(83);
            // register the channel

            ChannelServices.RegisterChannel(c);

            RemotingConfiguration.RegisterWellKnownServiceType(typeof(InfiniteServices),"OurRemoteService",
                WellKnownObjectMode.Singleton);
            RemotingConfiguration.RegisterWellKnownServiceType(typeof(InfiniteServer), "OurInfiniteServer",
            WellKnownObjectMode.Singleton);


            Console.WriteLine("Server Services started at...Port no 83");

            Console.WriteLine("Press any key to stop the server...");

            Console.ReadLine();
        }
    }
}
