using UnityEngine;
using TMPro;

public class ChkSearch : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputBoxSearch;
    [SerializeField] private TMP_InputField inputBoxSearchHidden;
    public makeAndRemove mar;
    [SerializeField] private GameObject[] webPages;
    [SerializeField] private NewWindows new_windows;
    
    //[SerializeField] private TMP_InputField inputBoxSearchHidden;

    public void onSearchButtonPress()
    {
        if (inputBoxSearch == null || mar == null || new_windows == null || new_windows.new_windows == null)
        {
            return;
        }

        GameObject targetWindow = null;
        string url = inputBoxSearch.text;

        if (url == "home" && new_windows.new_windows.Length > 0)
        {
            inputBoxSearchHidden.text = url;
            targetWindow = new_windows.new_windows[0];
        }
        else if (url == "bank" && new_windows.new_windows.Length > 1)
        {
            inputBoxSearchHidden.text = url;
            targetWindow = new_windows.new_windows[1];
        }
        else if (url == "bank\\login" && new_windows.new_windows.Length > 2)
        {
           inputBoxSearchHidden.text = url;
            targetWindow = new_windows.new_windows[2];
        }
        else if (url == "bank\\secret" && new_windows.new_windows.Length > 3)
        {
          inputBoxSearchHidden.text = url;
            targetWindow = new_windows.new_windows[3];
        }

        if (targetWindow == null)
        {
            return;
        }

        GameObject marOldWindow = GetActiveWebPage();
        if (marOldWindow == null)
        {
            Debug.LogWarning("ChkSearch: No active webPage found for marOldWindow.");
            return;
        }

        mar.setOld_Window_1(marOldWindow);
        inputBoxSearch.text = url;
        mar.setWindow_1(targetWindow);
        mar.onClickBrowse();
    }

    private GameObject GetActiveWebPage()
    {
        if (webPages != null)
        {
            for (int i = 0; i < webPages.Length; i++)
            {
                if (webPages[i] != null && webPages[i].activeSelf)
                {
                    return webPages[i];
                }
            }
        }

        if (new_windows != null && new_windows.new_windows != null)
        {
            for (int i = 0; i < new_windows.new_windows.Length; i++)
            {
                if (new_windows.new_windows[i] != null && new_windows.new_windows[i].activeSelf)
                {
                    return new_windows.new_windows[i];
                }
            }
        }
        return null;
    }
}
