using System;
using System.Collections.Generic;

namespace Bank
{
    //  BASKLASS 
    public class Person
    {
        public string Name;

        public Person(string name)
        {
            Name = name;
        }
    }

    //  ADMIN 
    public class Admin : Person
    {
        public Admin(string name) : base(name)
        {
        }
    }

    //  ANVÄNDARE (med konto) 
    public class User : Person
    {
        public Account Account;

        public User(string name, Account account) : base(name)
        {
            Account = account;
        }
    }

    //  BAS-KONTOKLASS
    public class Account
    {
        public int Balance;

        public Account(int balance)
        {
            Balance = balance;
        }

        public void Deposit(int amount)
        {
            Balance += amount;
        }

        public bool Withdraw(int amount)
        {
            if (amount > Balance)
                return false;

            Balance -= amount;
            return true;
        }
    }

    //  SPARKONTO (ärver från Account) 
    public class SavingsAccount : Account
    {
        public SavingsAccount(int balance) : base(balance)
        {
        }
    }

    //  LÖNEKONTO (ärver från Account) 
    public class SalaryAccount : Account
    {
        public SalaryAccount(int balance) : base(balance)
        {
        }
    }
}
