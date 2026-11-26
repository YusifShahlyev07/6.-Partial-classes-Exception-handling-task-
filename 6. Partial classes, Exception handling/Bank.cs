using System;
using System.Collections.Generic;
using System.Text;

namespace _6._Partial_classes__Exception_handling
{
    struct Operation
    {
        public Operation()
        {
            
        }
        public DateTime Date { get; set; }
        public string? Operation_name { get; set; }
        public int ID { get; set; }

        public void Show()
        {
            Console.WriteLine($"{ID} . {Operation_name}  --  {Date.ToLongDateString()}");
        }
    }

    internal class Bank
    {
        public List<Client> clients { get; set; } = new List<Client>();

        public List<Operation> opeartions { get; set; } = new List<Operation>(); // crudda finally icinde

        public void AddClient(Client client)
        {
            clients.Add(client);
        }
        public int showtce(string? _pan,string? _pin)
        {
            foreach (var item in clients)
            {
                if (item.BankCard.Pan == _pan && item.BankCard.Pin == _pin)
                {
                    Console.WriteLine($"Welcome! {item.Name} {item.Surname}");
                    return item.ID;
                }
            }
            throw new Exception("Card didn't found");
        }

        public void showBalance(int ID)
        {
            int index = SearchByID(ID);
            if(index == -1)
            {
                throw new Exception("User didn't found");
            }
            else
            {
                Console.WriteLine($"Balance : {clients[index].BankCard.Balance}");
            }
        }

        public void CashOut(int ID,double balance)
        {
            int index = SearchByID(ID);
            if (balance < 0)
            {
                throw new Exception("Invalid money input");
            }
            if (index == -1)
            {
                throw new Exception("User didn't found");
            }
            else
            {
                if (clients[index].BankCard.Balance >= balance)
                {
                    clients[index].BankCard.Balance -= balance;
                    Console.WriteLine("Money withdrawn successfully!");
                }
                else
                {
                    throw new Exception("Insufficient balance!");
                }
            }
        }

        public void SendMoney(int ID,string? pan,double money) // kartdan karta
        {
            int index = SearchByID(ID);
            if(index == -1) throw new Exception("User didn't found");
            int user_id=-1;
            bool user_found = false;
            foreach (var item in clients)
            {
                if (item.BankCard.Pan == pan)
                {
                    user_id = item.ID;
                    user_found = true;
                    break;
                }
            }
            if (user_found)
            {
                if (clients[index].BankCard.Balance >= money && money>0)
                {
                    CashOut(ID, money);
                    AddMoney(user_id, money);
                }
                else
                {
                    throw new Exception("Invalid money input");
                }
            }
            else
            {
                throw new Exception("Pan is wrong");
            }
        }

        public void AddMoney(int ID, double money)
        {
            int index = SearchByID(ID);
            if (index == -1) throw new Exception("User didn't found");
            if (money > 0)
            {
                clients[index].BankCard.Balance += money;
            }
        }

        public void AddOperation(int ID,string? operation)
        {
            opeartions.Add(new Operation()
            {
                Date = DateTime.Now,
                Operation_name = operation,
                ID = ID
            });
        }
        public int SearchByID(int ID)
        {
            for (int i = 0; i < clients.Count; i++)
            {
                if (clients[i].ID == ID)
                {
                    return i;
                }
            }
            return - 1;
        }
    }
}
