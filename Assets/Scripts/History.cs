using Firebase.Database;
using Firebase.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class History : MonoBehaviour
{
    private DatabaseReference dbReference;

    public Transform contentParent;
    public GameObject historyItemPrefab;

    public TMP_InputField TotalSales;

    private void Start()
    {
        dbReference = FirebaseDatabase.DefaultInstance.RootReference;

        string currentUser = PlayerPrefs.GetString("CurrentUser");

        LoadHistory(currentUser);
    }

    public void LoadHistory(string currentUser)
    {
        dbReference
            .Child("Users")
            .Child(currentUser)
            .Child("Inventory")
            .GetValueAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCompleted && task.Result.Exists)
                {
                    double grandTotal = 0;

                    foreach (var item in task.Result.Children)
                    {
                        GameObject newItem = Instantiate(historyItemPrefab, contentParent);

                        TMP_Text[] texts = newItem.GetComponentsInChildren<TMP_Text>();

                        string product = item.Child("A_productName").Value?.ToString();
                        string price = item.Child("B_price").Value?.ToString();
                        string quantity = item.Child("C_quantity").Value?.ToString();
                        string total = item.Child("D_total").Value?.ToString();

                        double totalValue = 0;
                        double.TryParse(total, out totalValue);
                        grandTotal += totalValue;

                        texts[0].text = product;
                        texts[1].text = price;
                        texts[2].text = quantity;
                        texts[3].text = total;
                    }
                    TotalSales.text = grandTotal.ToString("N2");
                }
                else
                {
                    Debug.Log("No history found.");
                }
            });
    }

    //need to set in the inspector to work
    public void BackToInventory()
    {
        //if the button presssed, it will direct to the inventory scene
        SceneManager.LoadScene("Inventory");
    }
}
