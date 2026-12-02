using UnityEngine;
using TMPro;

public class makeAndRemove : MonoBehaviour
{

    [SerializeField] private GameObject window_1;
    [SerializeField] private GameObject old_window_1;
    [SerializeField] private TMP_InputField inputBoxSearch;

//    [SerializeField] private Transform desiredFather;
    public void onClickBrowse()
    {
        if (old_window_1 == null) // if i dont give any parameter to old_window_1 it authomatically takes the father of the object with this script attached
            old_window_1 = this.transform.parent.gameObject; 

        if (old_window_1 != null)
            old_window_1.SetActive(false);
        
        window_1.SetActive(true);
        
        if (old_window_1 != null)
            window_1.transform.localPosition = new Vector3(0, 0, 0);
        
        if(inputBoxSearch!=null)
            inputBoxSearch.text =inputBoxSearch.text+ "\\" + window_1.name;

    }
    
    public void setWindow_1(GameObject newWindow)
    {
        window_1 = newWindow;
    }
    
    public void setOld_Window_1(GameObject newWindow)
    {
        old_window_1 = newWindow;
    }

    public GameObject getOld_window_1()
    {
        return old_window_1;
    }
    
}