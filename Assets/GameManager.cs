using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;

public class UIDManager : MonoBehaviour
{
    // Static counter that increments with each session/user
    private static int currentUID = 1;

    // The base URL with uid query parameter
    public string baseURL = "https://mindspiritd11.sg-host.com/?uid=";

    // The URL for saving user data
    public string saveURL = "https://mindspiritd11.sg-host.com/save.php";

    // The URL for loading the latest user data
    public string latestURL = "https://mindspiritd11.sg-host.com/latest.php";

    // Variables to hold user data (these will be dynamically updated)
    private string userName;
    private string userEmail;
    private string userPhone;

    void Start()
    {
        // Automatically trigger saving of the user data when the script starts
        userName = "John Doe";  // Example name (replace with dynamic value)
        userEmail = "john.doe@example.com";  // Example email (replace with dynamic value)
        userPhone = "123-456-7890";  // Example phone (replace with dynamic value)

        SaveUserData();
        LoadUserData();
    }

    // This method will save the user data to PlayerPrefs using JSON
    public void SaveUserData()
    {
        // Generate the unique URL with the current UID
        string uniqueURL = baseURL + currentUID;

        // Prepare the user data
        UserData userData = new UserData
        {
            uid = currentUID,
            name = userName,
            email = userEmail,
            phone = userPhone,
            uniqueURL = uniqueURL
        };

        // Convert the user data to JSON
        string jsonData = JsonUtility.ToJson(userData);

        // Save the data in PlayerPrefs
        PlayerPrefs.SetString("UserData_" + currentUID, jsonData);

        // Increment the UID for the next user/session
        currentUID++;

        // Save the PlayerPrefs
        PlayerPrefs.Save();

        Debug.Log("User data saved successfully!");
    }

    // This method will load all saved user data from PlayerPrefs
    public void LoadUserData()
    {
        for (int i = 1; i < currentUID; i++)
        {
            string jsonData = PlayerPrefs.GetString("UserData_" + i, "{}");

            if (!string.IsNullOrEmpty(jsonData) && jsonData != "{}")
            {
                // Deserialize JSON data to get the user information
                UserData userData = JsonUtility.FromJson<UserData>(jsonData);

                // Debugging the loaded data
                Debug.Log("Loaded User Data " + i + ": ");
                Debug.Log("UID: " + userData.uid);
                Debug.Log("Name: " + userData.name);
                Debug.Log("Email: " + userData.email);
                Debug.Log("Phone: " + userData.phone);
                Debug.Log("Unique URL: " + userData.uniqueURL);
            }
        }
    }

    // UserData class to represent the structure of the data
    [System.Serializable]
    public class UserData
    {
        public int uid;
        public string name;
        public string email;
        public string phone;
        public string uniqueURL; // Add uniqueURL field
    }
}
