using UnityEngine;

public class ZoneSpawnChk : MonoBehaviour
{

    public Transform[] spawnZones;
    [SerializeField] private MainMail mainMail;
    
    [SerializeField] private Transform queue;
    [SerializeField] private Transform addZone;
    public void onButtonPress()
    {
        
//        printSpawnZones();
        if (AllZonesHaveChild() == true)
        {
            Debug.Log( "All zones have children" );
            int randomSeed = 1; //UnityEngine.Random.Range(1, 4); // Returns 1, 2, or 3
            GameObject imageCopy = null;

//            MailContentInp mainContentInp;
            GameObject contentObject;

            MailTimer timerScript;
            GameObject timerObject;

            MailTimer timerScriptPar;

            // sending spam emails
            timerScript = queue != null ? queue.GetComponentInChildren<MailTimer>(true) : null;
            if (timerScript != null)
            {
                Transform templateTransform = timerScript.transform;
                while (templateTransform != queue
                       && templateTransform.GetComponentInChildren<MailContentInp>(true) == null
                       && templateTransform.parent != null
                       && templateTransform.parent != queue)
                {
                    templateTransform = templateTransform.parent;
                }

                timerObject = templateTransform.gameObject;

                for (int i = 0; i < 10; i++)
                {
                    imageCopy = Instantiate(timerObject, timerObject.transform.parent, false);
//                    mainContentInp = imageCopy.GetComponentInChildren<MailContentInp>(true);

//                    MailContentInp mainContentInp = new MailContentInp(); //cannot do this //sadly
//
//                    if (mainContentInp == null)
//                    {
//                        MailAccount mail = mainMail.GetMailSent(i);
//                        mainContentInp.setContext(mail.getContent());
//                        mainContentInp.setSender(mail.getSender());
//                    }

                    MailAccount mail = mainMail.GetMailSent(i);
                    imageCopy.SetActive(true);
                    timerScriptPar = imageCopy.gameObject.GetComponentInChildren<MailTimer>(true);
                    timerScriptPar.what = "bank_sent";
                    timerScriptPar.context = mail.getContent();
                    timerScriptPar.sender = mail.getSender();
                    
                    timerScript.minTime = 10.0f;
                    timerScript.maxTime = 20.0f;

                }
                
            }
            
            /*
            // receving spammed emails
            switch (randomSeed)
            {

                case 1:
                    imageCopy = Instantiate(mail_cellsContainer_maybe_receive.gameObject,
                        mail_cellsContainer_maybe_receive.transform.parent, false);
                    contentObject = imageCopy.transform.GetChild(1).gameObject;
                    mainContentInp = contentObject.gameObject.GetComponentInChildren<MailContentInp>(true);
                    mainContentInp.setContext("questa mail non ha ricevuto alcuna risposta");

                    timerObject = imageCopy.transform.GetChild(2).gameObject;
                    timerScript = timerObject.gameObject.GetComponentInChildren<MailTimer>(true);

                    AddZone zone = addZone.GetComponent<AddZone>();

                    if (zone.nZone == 1)
                    {
                        timerScript.what = "bank";
                        mainContentInp.setContext(mainMail.GetMailReceived(2).getContent());
                        mainContentInp.setSender(mainMail.GetMailReceived(2).getSender());
                        if (timerScript.mailAnswer != null)
                        {
//                            timerScript.mailAnswer.GetChild(1).gameObject.SetActive(false);
                            timerScript.mailAnswer.GetComponentInChildren<MailContentInp>().setContext(mainContentInp.getContext());
                            timerScript.mailAnswer.GetComponentInChildren<MailContentInp>().setSender(mainContentInp.getSender());

                        }
                    }
                    //timerScript.

                    break;

                   */ 
            
            
//                case 2:
//                    imageCopy = Instantiate(mail_cellsContainer_yes_receive.gameObject,
//                        mail_cellsContainer_yes_receive.transform.parent, false);
//                    contentObject = imageCopy.transform.GetChild(1).gameObject;
//                    mainContentInp = contentObject.gameObject.GetComponentInChildren<MailContentInp>(true);
//                    mainContentInp.setContext("Positivo");
//                    break;
//
//                case 3:
//                    int randomSeedCase3 = UnityEngine.Random.Range(232, 720);
//                    string randString = randomSeedCase3.ToString("D4");
//
//                    imageCopy = Instantiate(mail_cellsContainer_no_receive.gameObject,
//                        mail_cellsContainer_no_receive.transform.parent, false);
//                    contentObject = imageCopy.transform.GetChild(1).gameObject;
//                    mainContentInp = contentObject.gameObject.GetComponentInChildren<MailContentInp>(true);
//                    mainContentInp.setContext(randString);
//                    break;
            //}

            if (imageCopy != null)
            {
                imageCopy.SetActive(true);
            }
            if (spawnZones != null)
            {
                //Debug.Log("destroy!");
                foreach (Transform zone in spawnZones)
                {
                    if (zone == null) continue;
                    
                    for (int i = zone.childCount - 1; i >= 0; i--)
                    {
                        Destroy(zone.GetChild(i).gameObject);
                    }
                }
            }
        
        }
    }

    public void printSpawnZones() //  slop vibecoded AI for testing
    {
        if (spawnZones == null || spawnZones.Length == 0)
        {
           Debug.Log("spawnZones is null or empty");
        }
        else
        {
            string allZones = "";
            for (int i = 0; i < spawnZones.Length; i++)
            {
                Transform z = spawnZones[i];
                allZones += z != null ? $"[{i}] {z.name} (children: {z.childCount}), " : $"[{i}] null, ";
            }
            Debug.Log(allZones);
        }
    }

    private int getNewSpawnZoneLenght()
    {
        int c=0;
        for (int i = 0; i < spawnZones.Length; i++)
        {
            if (spawnZones[i] == null)
                continue;

            c++;
        }
        return c;

    }

    public bool AllZonesHaveChild()
    {
        if (spawnZones == null || spawnZones.Length == 0)
            return false;

        int lenght = getNewSpawnZoneLenght(); // i need to check if there are elements in spawnZone[] wich are null. 


        for (int i = 0; i < lenght; i++)
        {
            if (spawnZones[i] == null || spawnZones[i].childCount == 0)
                return false;
        }
        
        return true;
    }

}
