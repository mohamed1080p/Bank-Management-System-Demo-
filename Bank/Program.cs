using Bank.DBContexts;
using Bank.Models;
using static System.Console;

namespace Bank
{
    internal class Program
    {
        static void Main()
        {
            BankDbContext dbContext = new();
            Console.WriteLine("Welcome!");
            Console.WriteLine("Choose operation");
            Console.WriteLine("[1]: Create account");
            Console.WriteLine("[2]: Send money to another account");
            int op = int.Parse(Console.ReadLine()!);
            if(op==1)
            {
                Console.WriteLine("Enter your name");
                User user = new();
                user.Name = Console.ReadLine()!;
                Console.WriteLine("Enter your address");
                user.Address = ReadLine()!;

                Console.WriteLine("Enter your NationalId");
                user.NationalId = ReadLine()!;

                Console.WriteLine("Enter you email");
                user.Email = ReadLine()!;

                Console.WriteLine("Enter your phone number");
                user.PhoneNumber = ReadLine()!;

                Console.WriteLine("Enter your balance");
                user.Balance = int.Parse(ReadLine()!);

                Console.WriteLine("Enter your Password");
                user.Password = ReadLine()!;

                dbContext.Add(user);
                dbContext.SaveChanges();
                Console.WriteLine("Success!");


            }
            else
            {
                Console.WriteLine("Enter your Id");
                int id = int.Parse(ReadLine()!);
                Console.WriteLine("Enter your password");
                string password = ReadLine()!;

                var sender = dbContext.Users.FirstOrDefault(a => a.Id == id && a.Password == password);
                Console.WriteLine("Success!!");
                Console.WriteLine($"Hello {sender.Name}");

                Console.WriteLine("What is the receiver's Id");
                int receiverId = int.Parse(ReadLine()!);

                var receiver = dbContext.Users.FirstOrDefault(a => a.Id == receiverId);
                Console.WriteLine("Success!! we found the receiver's Id!!");

                Console.WriteLine("What is the amount of money you want to send?");
                decimal money = decimal.Parse(ReadLine()!);

                Console.WriteLine("Write send to confirm.");
                string confirmation = ReadLine()!;
                if(confirmation=="send")
                {
                    Transaction transaction = new()
                    {
                        TransactionValue = money,
                        SenderId = id,
                        ReceiverId = receiverId
                    };
                    sender.Balance -= money;
                    receiver.Balance += money;
                    dbContext.SaveChanges();
                    Console.WriteLine("Success!");
                    Console.WriteLine($"Your balance now is {sender.Balance}");
                    Console.WriteLine("Good Bye!");
                }
                else
                {
                    return;
                }
            }

        }
    }
}
