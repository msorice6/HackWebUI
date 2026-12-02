using UnityEngine;
using TMPro;
/*
 * cosi' e' come le cose penso che dovrebbero essere fatte,devo ancora laovrare nell'unityEditor
 * questo serve a far si che se sto in webBank e cambio l'url mi porta nella posizione diq uell'url, il problema e' che l'oldWindow non viene salvato e cambia sempre quando cambio pagina, quindi lo inserirsco artificialmente ogni volta per comodita'
 * 
 */
public class ChkSearch : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputBoxSearch;
     public makeAndRemove mar;
    [SerializeField] private GameObject marOldWindow;
    [SerializeField] private NewWindows new_windows;
    
     private NewWindows newWindows; 
    
    public void onSearchButtonPress()
    {
        if(inputBoxSearch.text == "home")
        {
            mar.setOld_Window_1(marOldWindow);
            
            inputBoxSearch.text = "home";
            
            mar.setWindow_1(new_windows.new_windows[0]);
            mar.onClickBrowse();
        }

        if(inputBoxSearch.text == "bank")
        {
            mar.setOld_Window_1(marOldWindow);
            
            inputBoxSearch.text = "bank";
            
            mar.setWindow_1(new_windows.new_windows[1]);
            mar.onClickBrowse();
            
        }
        
        if(inputBoxSearch.text == "bank\\login")
        {
            mar.setOld_Window_1(marOldWindow);
            
            inputBoxSearch.text = "bank\\login";
            
            mar.setWindow_1(new_windows.new_windows[2]);
            mar.onClickBrowse();
            
        }
        
        if(inputBoxSearch.text == "bank\\secret")
        {
            mar.setOld_Window_1(marOldWindow);
            
            inputBoxSearch.text = "bank\\secret";
            
            mar.setWindow_1(new_windows.new_windows[4]);
            mar.onClickBrowse();
            
        }
        
        
        

    } 
}