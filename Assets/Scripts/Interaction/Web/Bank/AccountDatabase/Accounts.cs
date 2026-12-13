using System;
using UnityEngine;

[Serializable]
public class Accounts
{
    [SerializeField]
    private BankAccount[] accounts = new BankAccount[0];
    private int c = 0;

    public void Add(BankAccount account)
    {
        Array.Resize(ref accounts, accounts.Length + 1);
        accounts[accounts.Length - 1] = account;
    }

    public int GetLength()
    {
        return accounts.Length;
    }

    public BankAccount GetBankAccount(int index)
    {
        return accounts[index];
    }

    public int SortBankArrayIndex()
    {
        if (accounts.Length == 0)
        {
            return -1;
        }

        int indexToReturn = c;
        c++;

        if (c >= accounts.Length)
        {
            c = 0;
        }

        return indexToReturn;
    }
}