using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class MailTimer : MonoBehaviour
{
    public float minTime = 1.0f;
    public float maxTime = 4.0f;
    private Transform parentImage;
    public String what;
    public MailContentInp mailAnswer;
    [SerializeField] private Transform mail_cellsContainer_maybe_receive;
    [SerializeField] private Transform mail_cellsContainer_maybe_sent;

    [SerializeField] private MainMail mainMail;
    
    
    
    
    void Start()
    {
        StartCoroutine(TimerRoutine());
    }

    IEnumerator TimerRoutine()
    {
//        while (true) // Loop forever; remove 'while' to run only once
//        {
        float waitTime = Random.Range(minTime, maxTime);
        yield return new WaitForSeconds(waitTime);

        TriggerEvent();
//        }
    }

    void TriggerEvent()
    {
        
        MailContentInp mainContentInp;
        GameObject imageCopy = null;
        GameObject contentObject;
        
        
        
        
        
        

        if (what == "bank_sent")
        {
            Debug.Log("mailSent! "); 
            
            /* makes a clone of mail_cellsContainer_maybe_sent, and imports MailContentInp as content input on it */
            
            
            
            Destroy(gameObject);
            
        }
        
        
        if (what == "bank_sent")
        {
            Debug.Log("mailAnwseeer: "); 
            
            // sending spam emails
//            for (int i = 0; i < 10; i++)
//            {
                imageCopy = Instantiate(mail_cellsContainer_maybe_sent.gameObject,
                    mail_cellsContainer_maybe_sent.transform.parent, false);
                contentObject = imageCopy.transform.GetChild(1).gameObject;
                mainContentInp = contentObject.gameObject.GetComponentInChildren<MailContentInp>(true);

 //               MailAccount mail = mainMail.GetMailSent(i);
            if(mailAnswer != null){ 
                mainContentInp.setContext(mailAnswer.getContext());
                mainContentInp.setSender(mailAnswer.getSender());
                imageCopy.SetActive(true);
            }            
            
//            this.setActive(true);
            
            
            
        }
//        if (color == 1)
//        {
//            GetComponentInParent<Image>().color = Color.green;
//            GameObject mailObj = mailAnswerScript.transform.GetChild(0).gameObject; 
//            MainMail mainMail = mailObj.GetComponent<MainMail>();
//            
//            
//             
////             mainMail.
//             
//            
//            Debug.Log("timeee!");
//        }
//        
//        if (color == 2 || color > 2)
//        {
//            GetComponentInParent<Image>().color = Color.red;
//            Debug.Log("timeee!");
//        }

    }

    
}
