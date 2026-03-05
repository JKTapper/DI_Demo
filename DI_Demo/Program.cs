using System;

namespace DI_Demo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Manually create the logger and service instances
            ILogger logger = new ConsoleLogger();
            Service service = new Service(logger);
            // Use the service to log a message
            service.LogNewCar();
        }
    }
}