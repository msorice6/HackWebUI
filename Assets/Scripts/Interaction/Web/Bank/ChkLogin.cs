using TMPro;
using UnityEngine;

public class ChkLogin : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputBoxEmail;
    [SerializeField] private TMP_InputField inputBoxPassword;
    [SerializeField] private makeAndRemove mar;
//    [SerializeField] private GameObject window_1;
//    [SerializeField] private GameObject old_window_1;
    public void OnLoginButtonPress()
    {
        
//        Debug.Log("email: " + inputBoxEmail.text);
//        Debug.Log("password: " + inputBoxPassword.text);
        if(inputBoxPassword.text == "Positivo")
        {
            mar.onClickBrowse();
        }
        
    }
    
}
