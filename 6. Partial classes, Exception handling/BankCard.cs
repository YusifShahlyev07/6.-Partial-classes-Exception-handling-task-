using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace _6._Partial_classes__Exception_handling
{
    internal class BankCard
    {
        public string? Bankname { get; set; }
        public string? Username { get; set; }
        private string? _pan;

        public string? Pan
        {
            get { return _pan; }
            set { 
                if (!value.All(char.IsDigit))
                {
                    throw new Exception("Invalid character input");
                }
                if (value.Length == 16)
                {
                    _pan = value;
                }
                else
                {
                    throw new Exception("Invalid length");
                }
            }
        }

        private string? _pin;

        public string? Pin
        {
            get { return _pin; }
            set {
                if (!value.All(char.IsDigit))
                {
                    throw new Exception("Invalid character input");
                }
                if (value.Length == 4)
                {
                    _pin = value;
                }
                else
                {
                    throw new Exception("Invalid length");
                }
            }
        }

        Random random = new Random();

        public BankCard(string? bankname, string? username, string? pan, string? pin)
        {
            Bankname = bankname;
            Username = username;
            Pan = pan;
            Pin = pin;
        }

        public string? Cvc { get;} = Random.Shared.Next(100, 1000).ToString();

        public DateTime expire_date { get; } = DateTime.Now.AddYears(10);

        public double Balance { get; set; } = Random.Shared.Next(0,1000);
    }
}
