using System;
using System.Collections.Generic;
using System.Text;

namespace _6._Partial_classes__Exception_handling
{
    internal class Client
    {
        private static int static_id = 0;

        public Client()
        {
            static_id++;
            ID = static_id;
            Name = "None";
            Surname = "None";
            Age = 18;
            Salary = 1;
            BankCard = new BankCard("None", Name + " " + Surname, "0000000000000000", "0000");
        }

        public Client(string? name, string? surname, int age, double salary, BankCard? bankCard):this()
        {
            Name = name;
            Surname = surname;
            Age = age;
            Salary = salary;
            BankCard = bankCard;
        }

        public int ID { get; }
        private string? _name;

        public string? Name
        {
            get { return _name; }
            set { 
                if(value.Length>2)
                    _name = value; 
                else
                    throw new Exception("Invalid name");
            }
        }

        private string? _surname;

        public string? Surname
        {
            get { return _surname; }
            set {
                if (value.Length > 3)
                    _surname = value;
                else
                    throw new Exception("Invalid surname");
                        }
        }

        private int _age;

        public int Age
        {
            get { return _age; }
            set { 
                if(value>=18)
                    _age = value;
                else
                    throw new Exception("Age under 18");
            }
        }

        private double _salary;

        public double Salary
        {
            get { return _salary; }
            set { 
                if (value > 0)
                {
                    _salary = value; 
                }
                else
                {
                    throw new Exception("Minus salary");
                }
            }
        }

        public BankCard? BankCard { get; set; }

        public void Show()
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Username: {Name + " " + Surname}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Salary: {Salary}");
            Console.WriteLine($"Pan: {BankCard.Pan}");
            Console.WriteLine($"Balance: {BankCard.Balance}");
            Console.WriteLine("----------------------------");
        }
    }
}
