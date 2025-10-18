using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RFIDAttendanceMonitoringSystem.Dashboard.database_connector
{
    public class DatabaseConnector
    {
        public string ConnectionString = ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;


        public string GetConnection()
        {
            return ConnectionString ?? string.Empty;
        }
    }
    
}
