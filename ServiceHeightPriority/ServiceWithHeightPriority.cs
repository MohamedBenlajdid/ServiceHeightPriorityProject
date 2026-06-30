using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHeightPriority
{
    public partial class ServiceWithHeightPriority : ServiceBase
    {
        private string logDirectory;
        private string logFilePath;
        public ServiceWithHeightPriority()
        {
            InitializeComponent();

            CanPauseAndContinue = true;
            CanShutdown = true;
            logDirectory = ConfigurationSettings.AppSettings["LogDirectory"];
            if (string.IsNullOrEmpty(logDirectory))
            {
                throw new ConfigurationException("LogDirectory not existed in app config.");
            }
            else if(!Directory.Exists(logDirectory)) 
            {
                Directory.CreateDirectory(logDirectory);
            }
            logFilePath = Path.Combine(logDirectory, "ServiceWithHeightPrioriy");
        }

        private void LogServiceEvent(string message)
        {
            string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] -> {message}\n";
            File.AppendAllText(logFilePath, logMessage);
            if(Environment.UserInteractive)
            {
                Console.WriteLine(logMessage);
            }
        }

        protected override void OnStart(string[] args)
        {
            LogServiceEvent("Service Started.");
            Process process = Process.GetCurrentProcess();
            process.PriorityClass = ProcessPriorityClass.High;
            LogServiceEvent($"Service Prioriy Set to : {process.PriorityClass}");
        }

        protected override void OnStop()
        {
            LogServiceEvent("Service Stopped.");

        }
        protected override void OnPause()
        {

            LogServiceEvent("Service Paused.");

        }

        protected override void OnContinue()
        {
            LogServiceEvent("Service Resumed.");
        }

        protected override void OnShutdown()
        {
            LogServiceEvent("Service Shutdown.");
        }

        public void StartInConsole()
        {
            OnStart(null);
            Console.WriteLine("Press Enter to stop the service...");
            Console.ReadLine();
            OnStop();
            Console.ReadKey();
        }


    }
}
