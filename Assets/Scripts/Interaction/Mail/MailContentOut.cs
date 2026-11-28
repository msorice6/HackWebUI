using TMPro;
using UnityEngine;

public class MailContentOut : MonoBehaviour
{
    [SerializeField] private MailContentInp mailContentInp;
    [SerializeField] TextMeshProUGUI mailText;
    
    public void onBUttonPress()
    {
        mailText.text = mailContentInp.getContext();
    }
    
}
