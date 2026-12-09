using System;
using Unity.VisualScripting;
using UnityEngine;

public class MainAccount : MonoBehaviour
{
    //public static BankAccount[] accounts = new BankAccount[0];
    public Accounts accounts = new Accounts();
    private int c;
    
    void Awake()
    {
        c = 0; 
        BankAccount bankAccount = new BankAccount(
            "John",
            "Doe",
            "password",
            "john.doe@example.com",
            "Smith"
        );
        accounts.Add(bankAccount);
        bankAccount = new BankAccount(
            "dino",
            "rupert",
            "i12345",
            "dino.rupert@example.com",
            "dino23"
        );
        
        accounts.Add(bankAccount);
    }

    public BankAccount getBankAccount(int index)
    {
        return accounts.GetBankAccount(index);
    }

    public int sortBankArrayIndex()
    {
        
        if (accounts.GetLength() == 0)
        {
            return -1;
        }

        int indexToReturn = c;
        c++;

        if (c >= accounts.GetLength())
        {
            c = 0;
        }

        return indexToReturn;
        
    }

}
