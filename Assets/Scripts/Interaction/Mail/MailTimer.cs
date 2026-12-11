using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MailTimer : MonoBehaviour
{
    public float minTime = 1.0f;
    public float maxTime = 4.0f;
    private Transform parentImage;
    void Start()
    {
        StartCoroutine(TimerRoutine());
    }

    IEnumerator TimerRoutine()
    {
        while (true) // Loop forever; remove 'while' to run only once
        {
            float waitTime = Random.Range(minTime, maxTime);
            yield return new WaitForSeconds(waitTime);

            TriggerEvent();
        }
    }

    void TriggerEvent()
    {
//        if (this.transform.parent != null)
//        {
//            parentImage = this.transform.parent.GetComponent<Image>();
//        }
//        
//        Debug.Log("Random timer finished!");
//        if (parentImage != null)
//        {
//            parentImage.color = Color.green;
//        }
    }

}
