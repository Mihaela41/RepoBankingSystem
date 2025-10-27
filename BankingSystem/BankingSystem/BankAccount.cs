using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingSystem
{
    internal class BankAccount
    {
        private decimal balance;

        public BankAccount(decimal balance)
        {
            this.Balance = balance;
        }
        public decimal Balance
        {
            get { return this.balance; }
            set { this.balance = value; }
        }
        public void Deposit(decimal amount = 0)
        {
            this.Balance += amount;
        }
    }
}
