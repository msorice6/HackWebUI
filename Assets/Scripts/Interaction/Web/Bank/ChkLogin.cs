using System;
using TMPro;
using UnityEngine;

public class ChkLogin : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputBoxEmail;
    [SerializeField] private TMP_InputField inputBoxPassword;
    [SerializeField] private makeAndRemove mar;
    
    [SerializeField] private MainAccount mainAccount;
    
    [SerializeField] private Transform mail_cellsContainer_maybe; // hack achievement
    private bool[] b = new bool[1];
    
    void Awake()
    {
        b[0] = false;
    }

    public void OnLoginButtonPress()
    {
        GameObject imageCopy = null; 
        MailContentInp mainContentInp;
        GameObject contentObject;

        if(inputBoxPassword.text == "Positivo")
        {
            mar.onClickBrowse();
            
            if (b[0] == false)
            {
                
                imageCopy = Instantiate(mail_cellsContainer_maybe.gameObject,
                mail_cellsContainer_maybe.transform.parent, false);
                contentObject = imageCopy.transform.GetChild(1).gameObject;
                mainContentInp = contentObject.gameObject.GetComponentInChildren<MailContentInp>(true);
                mainContentInp.setContext("stolen Positivo data");
                b[0] = true;
                
            }
        }
        
        for(int i = 0; i < mainAccount.accounts.GetLength(); i++)
        {
            if(mainAccount.getBankAccount(i).getPassword() == inputBoxPassword.text)
            {
                Debug.Log("Login successful index: " + i);
                mar.onClickBrowse();
                return;
            }
        }
    }
}
