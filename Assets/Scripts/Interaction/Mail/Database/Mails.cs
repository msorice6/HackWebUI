using System;
using UnityEngine;
[Serializable]

public class Mails 
{
    
    [SerializeField]
    public MailAccount[] mails;
    
    public void Add(MailAccount mail)
    {
        
        Array.Resize(ref mails, mails.Length + 1);
        mails[mails.Length - 1] = mail;
        
    }
    public int GetLength()
    {
        return mails.Length;
    }
    public MailAccount GetMailAccount(int index)
    {
        return mails[index];
    }
}
