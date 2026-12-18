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
//    public MailContentInp mailAnswer;
    public String context;
    public String sender;
    public Action onTriggered;
    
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
        if (what == "bank_sent")
        {
            Debug.Log("mailSent! ");
            if (SpawnMail(mail_cellsContainer_maybe_sent))
                onTriggered?.Invoke();
            Destroy(gameObject);
        }
        else if (what == "bank_received")
        {
            Debug.Log("mailAnwseeer: ");
            if (SpawnMail(mail_cellsContainer_maybe_receive))
                onTriggered?.Invoke();
            Destroy(gameObject);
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

    private bool SpawnMail(Transform containerTemplate)
    {
        if (containerTemplate == null)
        {
            Debug.LogWarning($"MailTimer: container template is not assigned for '{what}'.");
            return false;
        }

        if (context == null || sender == null)
            return false;

        GameObject imageCopy = Instantiate(containerTemplate.gameObject, containerTemplate.parent, false);
        Transform contentTransform = imageCopy.transform.childCount > 1
            ? imageCopy.transform.GetChild(1)
            : imageCopy.transform;
        MailContentInp mainContentInp = contentTransform.GetComponentInChildren<MailContentInp>(true);

        if (mainContentInp == null)
        {
            Destroy(imageCopy);
            return false;
        }

        mainContentInp.setContext(context);
        mainContentInp.setSender(sender);
        imageCopy.SetActive(true);
        return true;
    }

}
