using System.Data;
using PersonType;

namespace Latypova
{
    class Report
    {
        private string _description;
        private DateTime _deadline;
        private Person _executor;
        public Report(string description, DateTime deadline, Person executor)
        {
            _description = description;
            _deadline = deadline;
            _executor = executor;
        }
    }
}