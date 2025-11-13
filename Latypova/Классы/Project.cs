using PersonType;
using ProjectStatus;
using System.Data;
using System.Threading.Tasks;
using TaskStatus;

namespace Latypova
{
    class Project
    {
        private string _description;
        private DateTime _purpose_data;
        private DateTime _deadline;
        private Person _initiator;
        private Person _teamleader;
        public StatusType status;
        public List<Task> tasks;

        public Project(string Description, DateTime Purpose_data, DateTime Deadline, Person initiator, Person TeamLeader)
        {
            _description = Description;
            _purpose_data = Purpose_data;
            _deadline = Deadline;
            _initiator = initiator;
            _teamleader = TeamLeader;
            this.status = StatusType.Проект;
            tasks = new List<Task>();
        }
        public void AddTask(Task task)
        {
            if (status == StatusType.Проект)
            {
                tasks.Add(task);
            }
            else
            {
                Console.WriteLine("Задачи можно добавлять только в проект со статусом Draft");
            }
        }
        public void StartProject()
        {
            if (status == StatusType.Проект && tasks.Count > 0)
            {
                this.status = StatusType.Исполнение;
            }
        }
        public void CloseProject()
        {
            if (status == StatusType.Исполнение && tasks.All(t => t.status == TaskStatusType.Выполнена))
            {
                this.status = StatusType.Закрыт;
            }
        }

    }
}