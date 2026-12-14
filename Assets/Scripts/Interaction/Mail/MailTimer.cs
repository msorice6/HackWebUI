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
    public Transform mailAnswer;
    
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
        if (what == "bank")
        {
            Debug.Log("mailAnwseeer: "); 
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
