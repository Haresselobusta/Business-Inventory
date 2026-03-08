using Firebase.Database;
using Firebase.Extensions;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Inventory : MonoBehaviour
{
    public TMP_InputField productInput;
    public TMP_InputField priceInput;
    public TMP_InputField quantityInput;
    public TMP_InputField totalOutput;

    //reference to the database
    private DatabaseReference dbReference;

    //the currentRecordKey is set to empty
    private string currentRecordKey = null;

    private void Start()
    {
        //this will connect to the firebase as root. "FirebaseDatabase == Sdk file, DefaultInstance == Google servise json, Rootreference == Top of the realtime database tree.
        dbReference = FirebaseDatabase.DefaultInstance.RootReference;
    }

    //need to set on inspector to work.
    public void BackToLogin()
    {
        //if the button was pressed, it deletes all save user in the CurrentUser
        PlayerPrefs.DeleteKey("CurrentUser");

        //if the button was press, it will go to login.
        SceneManager.LoadScene("Login");
    }

    //need to put it to the button to fuction
    public void SaveInfo()
    {
        //string currentUser is equal to what was put on the CurrentUser means if the current user is null, zero or no saved.
        string currentUser = PlayerPrefs.GetString("CurrentUser");

        //this will set into the firebase as "PROD" and date time.
        string productID = "PROD" + System.DateTime.Now.ToString("yyyyMMddHHmmss");

        //array of inputs
        Dictionary<string, object> items = new Dictionary<string, object>()
        {
            { "A_productName", productInput.text },
            { "B_price", priceInput.text },
            { "C_quantity", quantityInput.text },
            { "D_total", totalOutput.text }
        };

        //this will save the data into the firebase with the parent of Inventory, followed by the date and the list of items.
        dbReference
            //Root(Child)
            .Child("Users")
            //Child to Users
            .Child(currentUser)//username
            //Child to currentUser
            .Child("Inventory")
            .Child(productID)
            .SetValueAsync(items)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCompleted)
                {
                    currentRecordKey = productID;
                    Debug.Log("Product Saved!");
                }
                else
                {
                    Debug.LogError(task.Exception);
                }
            });
    }

    //need to set in the inspector to work.
    public void CalculateTotal()
    {
        //if the price or quantity not inputted, the total will only input nothing and exit.
        if (priceInput.text == "" || quantityInput.text == "")
        {
            totalOutput.text = "";
            //this can be remove and replaced with else but with return, it's more cleaner.
            return;
        }

        //text converted into number through "tryparse" and will be outputted throught "out".
        if (float.TryParse(priceInput.text, out float price) && float.TryParse(quantityInput.text, out float quantity))
        {
            //Calculate the total and price and the output is converted into text to show the outcome.
            float total = price * quantity;
            totalOutput.text = total.ToString();
        }
        else
        {
            totalOutput.text = string.Empty;
        }
    }

    public void UpdateInfo()
    {
        //this will become the CurrentUser
        string currentUser = PlayerPrefs.GetString("CurrentUser");

        //if there's no changes, it will debug no selected update
        if (currentUser == "" || currentRecordKey == "")
        {
            Debug.LogWarning("No record selected to update.");
            return;
        }

        //array of items
        Dictionary<string, object> updatedItems = new Dictionary<string, object>()
        {
            { "A_productName", productInput.text },
            { "B_price", priceInput.text },
            { "C_quantity", quantityInput.text },
            { "D_total", totalOutput.text }
        };

        dbReference
            .Child("Users")
            .Child(currentUser)
            .Child("Inventory")
            .Child(currentRecordKey)
            .SetValueAsync(updatedItems)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCompleted)
                {
                    Debug.Log("Product Updated Successfully");
                }
                else
                {
                    Debug.LogError("Update failed: " + task.Exception);
                }
            });
    }

    //need to set on inspector to work.
    public void GoToView()
    {
        //if the button was press, it will go to History.
        SceneManager.LoadScene("History");
    }
}
