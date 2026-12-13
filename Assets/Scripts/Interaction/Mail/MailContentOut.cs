using TMPro;
using UnityEngine;

public class MailContentOut : MonoBehaviour
{
    [SerializeField] private MailContentInp mailContentInp;
    [SerializeField] TextMeshProUGUI mailContentText;
    [SerializeField] TextMeshProUGUI mailSenderText;
    public void onBUttonPress()
    {
        mailContentText.text = mailContentInp.getContext();
        mailSenderText.text = mailContentInp.getSender();
    }
    
}
