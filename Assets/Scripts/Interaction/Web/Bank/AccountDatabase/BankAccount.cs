using System;
using UnityEngine;
[Serializable]

public class BankAccount 
{
    
    public String firstName;
    public String lastName;
    public String password;
    public String email;
    public String surname;
    
    public BankAccount(String firstName, String lastName, String password, String email, String surname)
    {
        this.firstName = firstName;
        this.lastName = lastName;
        this.password = password;
        this.email = email;
        this.surname = surname;
    }

    public String getFristName()
    {
        return this.firstName;
    }

    public String getLastName(){
        return this.lastName;
    }
    
    public String getPassword(){
        return this.password;
    }

    public String getEmail(){
        return this.email;
    }

    public String getSurname(){
        return this.surname;
    }

    public void setFirstName(String firstName)
    {
        this.firstName = firstName;
    }
    public void setLastName(String lastName)
    {
        this.lastName = lastName;
    }
    
    public void setPassword(String password)
    {
        this.password = password;
    }

    public void setEmail(String email)
    {
        this.email = email;
    }
    
    public void setSurname(String surname)
    {
        this.surname = surname;
    }

}
