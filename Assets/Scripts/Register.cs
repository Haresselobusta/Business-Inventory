using Firebase.Database;
using Firebase.Extensions;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Register : MonoBehaviour
{
    //apply to UI
    public TMP_InputField usernameInput;
    //apply to UI
    public TMP_InputField passwordInput;
    
    //Reference to database
    private DatabaseReference dbReference;

    private void Start()
    {
        //Root of the Firebase
        dbReference = FirebaseDatabase.DefaultInstance.RootReference;
    }

    //Need to set in the inspector to work
    public void GoToLogin()
    {
        //if the button pressed, it will direct to the login scene
        SceneManager.LoadScene("Login");
    }

    //This is need to be put in the register button
    public void RegisterUser()
    {
        string username = usernameInput.text;
        string password = passwordInput.text;

        //if the user didnt input anything, it will debug "Cannot be empty
        if(username == "" || password == "")
        {
            Debug.Log("Cannot Be Empty");

            //it will stop the process if it's true
            return;
        }

        //type and value stored in newUser which is password
        Dictionary<string, object> newUser = new Dictionary<string, object>() //
        {
            { "password", password }
        };

        //Save it to database
        dbReference
            //root users
            .Child("Users")
            //child of users
            .Child(username)
            //child of username
            .SetValueAsync(newUser)
            .ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                Debug.Log("User Registered Successfully!");
            }
            else
            {
                Debug.Log("Error saving data: " + task.Exception);
            }
        });
    }
}
