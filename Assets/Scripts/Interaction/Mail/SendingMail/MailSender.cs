using System;
using System.Collections.Generic;
using UnityEngine;

public class MailSender : MonoBehaviour
{
    private const int BankSpamCount = 10;
    private const float SentMinTime = 10.0f;
    private const float SentMaxTime = 20.0f;

    [SerializeField] private MainMail mainMail;
    [SerializeField] private Transform queue;
    [SerializeField] private AddZone addZone;
    [SerializeField] private Transform achievementContainer; // optional hack achievement template (same as ChkLogin)

    private bool[] zoneSent = new bool[10];

    public String sendOrReceive;
//    [SerializeField] private int bankZoneIndex = 1; // questa parte non credo abbia senso


    
//    i dont like the two hashtables and bankZoneIndex 
// function FindTemplateTimer is ok 
// QueueMail and AddArchievment are ok
    
    /*
- must check which zone addZone is in (e.g., bank), and check
- whether spam emails and the received email have already been sent from that zone
- and maybe add to achievements that the emails were sent and that a reply was received
 */

/*
- so ZoneSpawnChk simply checks whether addZone has children and whether all children have children of their own
- if so, it calls MailSender, which checks which addZone it is in and handles sending and receiving emails based on the zone
 */
public void Awake()
{
    for(int i=0; i<10; i++)
    {
        zoneSent[i] = false;
    }
}

public void onMailSpawned()
    {
        if (addZone == null || mainMail == null || queue == null)
        {
            Debug.LogWarning("MailSender: addZone, mainMail, or queue is not assigned.");
            return;
        }

        GameObject timerObject = FindTimerTemplateObject();
        if (timerObject == null)
        {
            Debug.LogWarning("MailSender: no inactive MailTimer template found inside queue.");
            return;
        }

        int zoneIndex = addZone.nZone;
        
        if (zoneIndex == 1) //checks if zoneIndex is bankZoneIndex
        {
            zoneSent[zoneIndex] = true;
            SendBankMails(zoneIndex, timerObject);
        }
    }

    private void SendBankMails(int zoneIndex, GameObject timerObject)
    {

            int count = Mathf.Min(BankSpamCount, mainMail.mailsSent.GetLength()); // not getting why this... gara check it out after
            int queued = 0;

            for (int i = 0; i < count; i++)
            {
                MailAccount mail = mainMail.GetMailSent(i);
                if (QueueMail(timerObject, "bank_sent", mail, SentMinTime*i, SentMaxTime*i)) // send mail in queue
                    queued++;
            }
            
            AddAchievement("youve sent bank spam emails");


    }

    private void ReceiveBankMails(int zoneIndex, GameObject timerObject)
    {
        
        
    }


    private GameObject FindTimerTemplateObject()
    {
        MailTimer[] timers = queue.GetComponentsInChildren<MailTimer>(true);
        MailTimer timerScript = null;

        for (int i = 0; i < timers.Length; i++)
        {
            if (timers[i] != null && !timers[i].gameObject.activeSelf)
            {
                timerScript = timers[i];
                break;
            }
        }

        if (timerScript == null)
            return null;

        Transform templateTransform = timerScript.transform;
        while (templateTransform != queue
               && templateTransform.GetComponentInChildren<MailContentInp>(true) == null
               && templateTransform.parent != null
               && templateTransform.parent != queue)
        {
            templateTransform = templateTransform.parent;
        }

        return templateTransform.gameObject;
    }

    private bool QueueMail(GameObject timerObject, string what, MailAccount mail, float minTime, float maxTime,
        Action onTriggered = null)
    {
        if (mail == null)
            return false;

        GameObject imageCopy = Instantiate(timerObject, timerObject.transform.parent, false);
        MailTimer timerScriptPar = imageCopy.GetComponentInChildren<MailTimer>(true);
        if (timerScriptPar == null)
        {
            Destroy(imageCopy);
            return false;
        }

        timerScriptPar.what = what;
        timerScriptPar.context = mail.getContent();
        timerScriptPar.sender = mail.getSender();
        timerScriptPar.minTime = minTime;
        timerScriptPar.maxTime = maxTime;
        timerScriptPar.onTriggered = onTriggered;

        imageCopy.SetActive(true);
        return true;
    }

    private void AddAchievement(string text)
    {
        if (this == null || achievementContainer == null)
            return;

        GameObject imageCopy = Instantiate(achievementContainer.gameObject, achievementContainer.parent, false);
        Transform contentTransform = imageCopy.transform.childCount > 1
            ? imageCopy.transform.GetChild(1)
            : imageCopy.transform;
        MailContentInp mainContentInp = contentTransform.GetComponentInChildren<MailContentInp>(true);
        if (mainContentInp != null)
        {
            mainContentInp.setContext(text);
        }

        imageCopy.SetActive(true);
    }
}
