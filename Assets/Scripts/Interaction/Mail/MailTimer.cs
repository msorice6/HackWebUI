using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MailTimer : MonoBehaviour
{
    public float minTime = 1.0f;
    public float maxTime = 4.0f;
    private Transform parentImage;
    public int color;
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
        if (color == 1)
        {
            GetComponentInParent<Image>().color = Color.green;
            Debug.Log("timeee!");
        }
        
        if (color == 2 || color > 2)
        {
            GetComponentInParent<Image>().color = Color.red;
            Debug.Log("timeee!");
        }

    }

}
