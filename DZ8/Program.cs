using BankClass;
using SongClass;
using Transfers;

namespace Tymakov
{
    class Program
    {
        static void Main(string[] args)
        {
            //Упражнение 9.1
            Console.WriteLine("\tУпражнение 9.1");
            BankAccount first_bank = new BankAccount();
            first_bank.PrintInfo();
            BankAccount second_bank = new BankAccount(123);
            second_bank.PrintInfo();
            BankAccount third_bank = new BankAccount(BankAccountType.Бюджетный);
            third_bank.PrintInfo();
            BankAccount fourh_bank = new BankAccount(1874530, BankAccountType.Валютный);
            fourh_bank.PrintInfo();
            //Упражнение 9.2
            Console.WriteLine("\tУпражнение 9.2");
            first_bank = new BankAccount(345678, BankAccountType.Кредитный);
            first_bank.Translation(fourh_bank,2500);
            third_bank.Translation(first_bank,140);
            first_bank.PrintInfo();
            first_bank.PrintTransitions();
            //Домашняя работа 9.1
            Console.WriteLine("\tДомашняя работа 9.1");
            List<Song> songs = new List<Song>();
            Song song1 = new Song();
            song1.SetName("Back in Black");
            song1.SetAuthor("AC/DC");
            songs.Add(song1);
            Song song2 = new Song();
            song2.SetName("Paranoid");
            song2.SetAuthor("Black Sabbath");
            song2.SetPrev(song1);
            songs.Add(song2);
            Song song3 = new Song();
            song3.SetName("Master of Puppets");
            song3.SetAuthor("Metallica");
            song3.SetPrev(song2);
            songs.Add(song3);
            Song song4 = new Song();
            song4.SetName("Still loving you");
            song4.SetAuthor("Scorpions");
            song4.SetPrev(song3);
            songs.Add(song4);
            Console.WriteLine("Список песен:");
            foreach (Song song in songs)
            {
                Console.WriteLine(song.PrintInfo());
            }
            Console.Write("Сравнение первой и второй песни: ");
            if (song1.Equals(song2))
                Console.WriteLine("Песни одинаковы");
            else
                Console.WriteLine("Песни различаются");
        }
    }
}