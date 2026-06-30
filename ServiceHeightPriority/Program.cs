using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHeightPriority
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {

            if(Environment.UserInteractive)
            {
                Console.WriteLine("Interactive Mode : ");
                ServiceWithHeightPriority service = new ServiceWithHeightPriority();
                service.StartInConsole();
                return;
            }

            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                new ServiceWithHeightPriority()
            };
            ServiceBase.Run(ServicesToRun);
        }
    }
}
