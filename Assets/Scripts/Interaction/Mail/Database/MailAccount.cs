using System;
using UnityEngine;
[Serializable]

public class MailAccount 
{
    
    public String sender;
    public String content;
    
    public MailAccount(String sender, String content)
    {
        this.sender = sender;
        this.content = content;
    }

    public String getSender()
    {
        return this.sender;
    }

    public String getContent(){
        return this.content;
    }
    
    public void setSender(String mail)
    {
        this.sender = mail;
    }
    
    public void setContent(String content)
    {
        this.content = content;
    }

}