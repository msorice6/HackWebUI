using TMPro;
using UnityEngine;

public class MailContentOut : MonoBehaviour
{
    [SerializeField] private MailContentInp mailContentInp;
    [SerializeField] TextMeshProUGUI mailContentText;
    [SerializeField] TextMeshProUGUI mailSenderText;
    public void onBUttonPress()
    {
        if(mailContentText != null)
            mailContentText.text = mailContentInp.getContext();
        
        if(mailSenderText != null)
            mailSenderText.text = mailContentInp.getSender();
    }
    
}
