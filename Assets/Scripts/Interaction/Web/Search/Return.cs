using TMPro;
using UnityEngine;

public class Return : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputBoxSearchHidden;
    [SerializeField] private TMP_InputField inputBoxSearch;
    [SerializeField] private ChkSearch chkSearch;

    public void onReturnButtonPress()
    {
        int flag = 0;
        if (inputBoxSearchHidden == null || string.IsNullOrEmpty(inputBoxSearchHidden.text))
        {
            return;
        }

        string text = inputBoxSearchHidden.text;
        for (int i = text.Length - 1; i >= 0; i--)
        {
            if (text[i] == '\\')
            {
                inputBoxSearchHidden.text = text.Substring(0, i);
                inputBoxSearch.text = inputBoxSearchHidden.text;
                Debug.Log("Backslash found and removed.");
                
                if (chkSearch != null)
                {
                    
                    chkSearch.onSearchButtonPress();
                    flag = 1;
                }

                break;
            }
        }
        
        // in case there is no backslash it return to home webpage, for example if im in bank, ill return in home
        if (flag == 0)
        {
            inputBoxSearchHidden.text = "home";
            inputBoxSearch.text = inputBoxSearchHidden.text;
            chkSearch.onSearchButtonPress();
        }
        return;




    }

}
