using Firebase.Database;
using Firebase.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Login : MonoBehaviour
{
    //apply to UI
    public TMP_InputField usernameInput;
    //apply to UI
    public TMP_InputField passwordInput;

    //Reference to database
    private DatabaseReference dbReference;

    private void Start()
    {
        //Root of the database
        dbReference = FirebaseDatabase.DefaultInstance.RootReference;
    }

    //need to apply the button
    public void GoToRegister()
    {
        //if the button press, it will go to register scene
        SceneManager.LoadScene("Register");
    }

    //need to apply to the button
    public void LoginUser()
    {
        //read as words, not numbers
        string username = usernameInput.text;
        string password = passwordInput.text;

        //will check the user if it exist
        dbReference
            //root (child)
            .Child("Users")
            //child to the Users
            .Child(username)
            //read the user child if exist
            .GetValueAsync()
            .ContinueWithOnMainThread(task =>
        {
            //if it exist, it will go to next if statement
            if (task.IsCompleted)
            {
                //check if the user existed and if it exist, it will go to next if statement
                if (task.Result.Exists)
                {
                    //inputted password is equal to the password
                    string storedPassword = task.Result.Child("password").Value.ToString();

                    //if the password exist, will load to next scene
                    if (storedPassword == password)
                    {
                        Debug.Log("Login Successful!");

                        //This saves the user if you switch scene
                        PlayerPrefs.SetString("CurrentUser", username);
                        
                        //load to next scene
                        SceneManager.LoadScene("Inventory");
                    }
                    else
                    {
                        Debug.Log("Wrong Password!");
                    }
                }
                else
                {
                    Debug.Log("Go To Register");
                }
            }
            else
            {
                Debug.Log("Error checking login: " + task.Exception);
            }
        });
    }
}
