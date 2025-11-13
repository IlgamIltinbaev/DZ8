using PersonType;
using ProjectStatus;

namespace Latypova
{
    class Programm
    {
        static void Main(string[] args)
        {
            List<Person> team = new List<Person>
            {
                new Person("Иван Иванов", "Тим-лидер"),
                new Person("Петр Петров", "Разработчик"),
                new Person("Сидор Сидоров", "Разработчик"),
                new Person("Алексей Алексеев", "Разработчик"),
                new Person("Елена Еленова", "Разработчик"),
                new Person("Анна Антонова", "Разработчик"),
                new Person("Мария Иванова", "Инженер по контролю качества"),
                new Person("Дмитрий Дмитриев", "Инженер по контролю качества"),
                new Person("Ольга Петрова", "Дизайнер"),
                new Person("Сергей Сергеев", "Дизайнер")
            };
            Person executor = new Person("Бенжами Морте","Заказчик");
            Project project = new Project(
                "Разработка нового веб-приложения",
                new DateTime(2025, 11, 10),
                new DateTime(2025, 11, 30),
                executor,
                team[0]
            );

            project.AddTask(new Task(
                "Разработка архитектуры базы данных",
                new DateTime(2025, 11, 10),
                new DateTime(2025, 11, 18),
                team[0],
                team[1]
            ));
            project.AddTask(new Task(
                "Задать фундамент баз данных",
                new DateTime(2025, 11, 11),
                new DateTime(2025, 11, 18),
                team[0],
                team[2]
            ));
            project.AddTask(new Task(
                "Разработать анализатор входных данных",
                new DateTime(2025, 11, 11),
                new DateTime(2025, 11, 19),
                team[0],
                team[3]
            ));
            project.AddTask(new Task(
                "Сделать программу многоязычной",
                new DateTime(2025, 11, 12),
                new DateTime(2025, 11, 17),
                team[0],
                team[4]
            ));
            project.AddTask(new Task(
                "Довести мелкие функции до самостоятельной обработки",
                new DateTime(2025, 11, 12),
                new DateTime(2025, 11, 16),
                team[0],
                team[5]
            ));
            project.AddTask(new Task(
                "Сделать отчет по проверкам",
                new DateTime(2025, 11, 17),
                new DateTime(2025, 11, 20),
                team[0],
                team[6]
            ));
            project.AddTask(new Task(
                "Проверить мобильность программ",
                new DateTime(2025, 11, 16),
                new DateTime(2025, 11, 21),
                team[0],
                team[7]
            ));
            project.AddTask(new Task(
                "Создать дизайн приложения",
                new DateTime(2025, 11, 12),
                new DateTime(2025, 11, 25),
                team[0],
                team[8]
            ));
            project.AddTask(new Task(
                "Создать пользовательский интерфейс",
                new DateTime(2025, 11, 11),
                new DateTime(2025, 11, 28),
                team[0],
                team[9]
            ));

            project.StartProject();

            Task task = project.tasks[0];
            task.TakeTask(team[1]);
            task.AddReport(new Report(
                "Разработана схема с 10 таблицами",
                DateTime.Now,
                team[1]
            ));
            task.ApproveReport();

            task = project.tasks[1];
            task.TakeTask(team[2]);
            task.AddReport(new Report(
                "Фундамент создан",
                DateTime.Now,
                team[2]
            ));
            task.ApproveReport();

            task = project.tasks[2];
            task.TakeTask(team[3]);
            task.AddReport(new Report(
                "Создан анализатор",
                DateTime.Now,
                team[3]
            ));
            task.ApproveReport();

            task = project.tasks[3];
            task.TakeTask(team[4]);
            task.AddReport(new Report(
                "Включен режим смены языка",
                DateTime.Now,
                team[4]
            ));
            task.ApproveReport();

            task = project.tasks[4];
            task.TakeTask(team[5]);
            task.AddReport(new Report(
                "Автономность включена",
                DateTime.Now,
                team[5]
            ));
            task.ApproveReport();

            task = project.tasks[5];
            task.TakeTask(team[6]);
            task.AddReport(new Report(
                "Отчет отправлен",
                DateTime.Now,
                team[6]
            ));
            task.ApproveReport();

            task = project.tasks[6];
            task.TakeTask(team[7]);
            task.AddReport(new Report(
                "Мобильность стабильна",
                DateTime.Now,
                team[7]
            ));
            task.ApproveReport();

            task = project.tasks[7];
            task.TakeTask(team[8]);
            task.AddReport(new Report(
                "Разработан дизайн программы",
                DateTime.Now,
                team[8]
            ));
            task.ApproveReport();

            task = project.tasks[8];
            task.TakeTask(team[9]);
            task.AddReport(new Report(
                "Интерфейс разработан",
                DateTime.Now,
                team[9]
            ));
            task.ApproveReport();

            project.CloseProject();
        }
    }
}