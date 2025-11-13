using System.Data;
using TaskStatus;
using PersonType;

namespace Latypova
{
    class Task
    {
        private string _description;
        private DateTime _purpose_data;
        private DateTime _deadline;
        private Person _executor;
        private Person _teamleader;
        public TaskStatusType status;
        public List<Report> reports;
        public Task(string description, DateTime purpose_data, DateTime deadline,Person executor, Person teamleader)
        {
            _description = description;
            _purpose_data = purpose_data;
            _deadline = deadline;
            _executor = executor;
            _teamleader = teamleader;
            this.status = TaskStatusType.Назначена;
            reports = new List<Report>();
        }
        public void TakeTask(Person executor)
        {
            if (status == TaskStatusType.Назначена && _executor == executor)
            {
                this.status = TaskStatusType.Работа;
            }
        }
        public void DelegateTask(Person newExecutor)
        {
            if (status == TaskStatusType.Работа || status == TaskStatusType.Назначена)
            {
                _executor = newExecutor;
                this.status = TaskStatusType.Назначена;
            }
        }
        public void RejectTask()
        {
            if (    status == TaskStatusType.Назначена)
            {
                _executor = null;
            }
            }
        public void AddReport(Report report)
        {
            if (    status == TaskStatusType.Работа)
            {
                reports.Add(report);
                this.status = TaskStatusType.Проверка;
            }
        }
        public void ApproveReport()
        {
            if (status == TaskStatusType.Проверка)
            {
                this.status = TaskStatusType.Выполнена;
            }
        }
        public void RejectReport()
        {
            if (status == TaskStatusType.Проверка)
            {
                this.status = TaskStatusType.Работа;
            }
        }
    }
}