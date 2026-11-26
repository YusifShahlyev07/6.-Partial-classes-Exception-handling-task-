using System.Xml.Linq;

namespace _6._Partial_classes__Exception_handling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank();

            bank.clients.Add(new Client("Amin", "Aliyev", 25, 1500,
                new BankCard("Kapital Bank", "Amin Aliyev", "1234567890123456", "1234")));

            bank.clients.Add(new Client("Murad", "Mammadov", 30, 2000,
                new BankCard("ABB", "Murad Mammadov", "2345678901234567", "2345")));

            bank.clients.Add(new Client("Ali", "Hasanov", 22, 1200,
                new BankCard("Unibank", "Ali Hasanov", "3456789012345678", "3456")));

            bank.clients.Add(new Client("Nihad", "Huseynov", 28, 1800,
                new BankCard("Kapital Bank", "Nihad Huseynov", "4567890123456789", "4567")));

            bank.clients.Add(new Client("Rashad", "Karimov", 35, 3000,
                new BankCard("ABB", "Rashad Karimov", "5678901234567890", "5678")));

            bank.clients.Add(new Client("Elvin", "Ismayilov", 24, 1400,
                new BankCard("Unibank", "Elvin Ismayilov", "6789012345678901", "6789")));

            bank.clients.Add(new Client("Orxan", "Aliyev", 27, 2200,
                new BankCard("Kapital Bank", "Orxan Aliyev", "7890123456789012", "7890")));

            bank.clients.Add(new Client("Kamran", "Mammadov", 32, 2500,
                new BankCard("ABB", "Kamran Mammadov", "8901234567890123", "8901")));

            bank.clients.Add(new Client("Tural", "Hasanov", 26, 1600,
                new BankCard("Unibank", "Tural Hasanov", "9012345678901234", "9012")));

            bank.clients.Add(new Client("Samir", "Huseynov", 29, 1900,
                new BankCard("Kapital Bank", "Samir Huseynov", "6123456789012345", "0123")));


            string? Pan;
            string? Pin;
            int ID, index;
            do
            {
                Console.WriteLine("1. Admin\n2. User\n3. Exit");
                int.TryParse(Console.ReadLine(), out int _choice);
                if (_choice == 1)
                {
                    // Bank
                    while (true)
                    {
                        Console.Write("1. Add Client\n2. Show Clients\n3. Delete Client\n4. Show Operations\n5. Exit\nChoice:");
                        int.TryParse(Console.ReadLine(), out int choice);
                        if (choice == 1)
                        {

                            Console.Write("Bank name: ");
                            string? bankName = Console.ReadLine();
                            Console.Write("Username: ");
                            string? userName = Console.ReadLine();
                            Console.Write("Pan: ");
                            string? pan = Console.ReadLine();
                            Console.Write("Pin: ");
                            string? pin = Console.ReadLine();
                            BankCard? bankcard = null;
                            try
                            {
                                bankcard = new BankCard(bankName, userName, pan, pin);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                            if (bankcard is null)
                            {
                                Console.WriteLine("Bankcard couldn't be created!");
                                continue;
                            }
                            Console.Write("Name: ");
                            string? name = Console.ReadLine();
                            Console.Write("Surname: ");
                            string? surname = Console.ReadLine();
                            Console.Write("Age: ");
                            int.TryParse(Console.ReadLine(), out int age);
                            Console.Write("Salary: ");
                            double.TryParse(Console.ReadLine(), out double salary);
                            try
                            {
                                Client client = new Client(name, surname, age, salary, bankcard);
                                bank.AddClient(client);
                                bank.AddOperation(0, $"New Client: {name} {surname} - {pan}");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                        else if (choice == 2)
                        {
                            foreach (var item in bank.clients)
                            {
                                item.Show();
                            }
                        }
                        else if (choice == 3)
                        {
                            Console.Write("Enter ID: ");
                            int.TryParse(Console.ReadLine(), out int id);

                            for (int i = 0; i < bank.clients.Count; i++)
                            {
                                if (bank.clients[i].ID == id)
                                {
                                    bank.AddOperation(0, $"Client deleted: {bank.clients[i].Name} {bank.clients[i].Surname} - {bank.clients[i].BankCard.Pan}");
                                    bank.clients.RemoveAt(i);
                                    Console.WriteLine("Deleted succesfully");
                                    break;
                                }
                            }
                        }
                        else if (choice == 4)
                        {
                            if (bank.opeartions.Count == 0)
                            {
                                Console.WriteLine("No operation yet!");
                                continue;
                            }
                            foreach (var item in bank.opeartions)
                            {
                                item.Show();
                            }
                        }
                        else if (choice == 5)
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Wrong choice input");
                        }
                    }
                }
                else if (_choice == 2)
                {
                    while (true)
                    {
                        try
                        {
                            Console.Write("Pan: ");
                            Pan = Console.ReadLine();
                            Console.Write("Pin: ");
                            Pin = Console.ReadLine();
                            ID = bank.showtce(Pan, Pin);
                            index = bank.SearchByID(ID);
                            bank.AddOperation(ID, $"{bank.clients[index].Name} {bank.clients[index].Surname} logged in");
                            break;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                            continue;
                        }
                    }
                    do
                    {
                        Console.Write("1. Show Balance\n2. CashOut\n3. SendMoney\n4. Operations\n5. Exit\nChoice:");
                        int.TryParse(Console.ReadLine(), out int choice);

                        if (choice == 1)
                        {
                            bank.showBalance(ID);
                            bank.AddOperation(ID, $"{bank.clients[index].Name} {bank.clients[index].Surname} checked the balance {bank.clients[index].BankCard.Balance}");
                        }
                        else if (choice == 2)
                        {
                            Console.Write("Enter amount: ");
                            int.TryParse(Console.ReadLine(), out int money);
                            try
                            {
                                bank.CashOut(ID, money);
                                bank.AddOperation(ID, $"{bank.clients[index].Name} {bank.clients[index].Surname} withdrew {money}");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                                bank.AddOperation(ID, $"{bank.clients[index].Name} {bank.clients[index].Surname} tried to withdraw {money} ");
                            }
                        }
                        else if (choice == 3)
                        {
                            Console.Write("Enter pan: ");
                            string? pan = Console.ReadLine();
                            Console.Write("Enter amount: ");
                            int.TryParse(Console.ReadLine(), out int money);
                            try
                            {
                                bank.SendMoney(ID, pan, money);
                                bank.AddOperation(ID, $"{bank.clients[index].Name} {bank.clients[index].Surname} sent {money} to {pan} ");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                            
                        }
                        else if (choice == 4)
                        {
                            foreach (var item in bank.opeartions)
                            {
                                if (item.ID == ID)
                                {
                                    item.Show();
                                }
                            }
                        }
                        else if (choice == 5)
                        {
                            bank.AddOperation(ID, $"{bank.clients[index].Name} {bank.clients[index].Surname} logged out ");
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Wrong input!");
                        }
                    } while (true);
                }
                else if (_choice == 3)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Wrong choice input!");
                }
            }
            while (true);

            
            

            
        }
    }
}
