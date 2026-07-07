using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
namespace DVLD_DataAccessLayer
{
    internal class clsDataAccessHelper
    {
        public static string connectionstring = "Server=.\\SQLEXPRESS;Database=DVLD;User Id=sa; Password=123456;";
        public static void EnterToEventLog(Exception ex)
        {
            string SourceName = "DVLD";
            if (!EventLog.SourceExists(SourceName))
            {
                EventLog.CreateEventSource(SourceName, "Application");
            }
            EventLog.WriteEntry(SourceName, ex.Message,EventLogEntryType.Error);
        }
    }
}
