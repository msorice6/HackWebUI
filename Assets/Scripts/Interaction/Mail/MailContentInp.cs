using UnityEngine;

public class MailContentInp : MonoBehaviour
{
    [SerializeField] private string context;
    [SerializeField] private string sender;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void awake()
    {
        
    }
    public void setSender(string sender)
    {
        this.sender = sender;
    }

    public string getSender()
    {
        return this.sender;
    }
    
    public void setContext(string context)
    {
       this.context = context; 
    }

    public string getContext()
    {
        return this.context;
    }
}
