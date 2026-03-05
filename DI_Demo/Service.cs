using System;
using System.Collections.Generic;
using System.Text;

namespace DI_Demo
{
    public class Service
    {
        private readonly ILogger _logger;
        public Service(ILogger logger)
        { 
            _logger = logger;
        }

        public void LogNewCar()
        {
            _logger.Log("A new car has been created.");
        }
    }
}
