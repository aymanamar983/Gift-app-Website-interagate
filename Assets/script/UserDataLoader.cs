using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using System.IO;
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine.UI;

[System.Serializable]
public class User
{
    public string name;
    public string email;
    public string phone;
}

public class UserDataLoader : MonoBehaviour
{
    private string json = "";
    private string lastJsonKey = "LastFetchedJson"; // Key for PlayerPrefs
    public GameObject Pageone;
    public GameObject PageTwo;
    //public Text playerName;

    void Start()
    {
        StartCoroutine(CheckForUpdatesLoop());
    }

    IEnumerator CheckForUpdatesLoop()
    {
        string url = "https://mindspiritd11.sg-host.com/latest.php";
        while (true)
        {
            yield return FetchJsonAndLoadSceneIfNew(url);
            yield return new WaitForSeconds(5); // Checks every 5 seconds
        }
    }

    IEnumerator FetchJsonAndLoadSceneIfNew(string url)
    {
        UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            json = request.downloadHandler.text;

            Debug.Log("Fetched JSON Data: " + json); // Log raw JSON for debugging


            string previousJson = PlayerPrefs.GetString(lastJsonKey, "");

            if (json != previousJson)
            {
                Debug.Log("✅ New data detected. Processing...");

                PlayerPrefs.SetString(lastJsonKey, json); // Update stored data

                //playerName.text = json;

                try
                {
                    // Deserialize JSON into users array
                    User[] users = JsonHelper.FromJson<User>(json);

                    //SaveUsersToCSV(users);
                    // Log users array length for debugging
                    if (users != null)
                    {
                        Debug.Log($"Users array length: {users.Length}");
                    }
                    else
                    {
                        Debug.LogWarning("⚠️ Users array is null.");
                    }

                    

                    // Proceed only if the array is valid and not empty
                    if (users != null && users.Length > 0)
                    {
                        //SaveUsersToCSV(users); // Save users data to CSV if valid
                        //playerName.text = users[0].name;
  
                        
                    }
                    else
                    {
                        Debug.LogWarning("⚠️ No valid users to save.");
                        //playerName.text = "No Name Found";
                    }

                }
                catch (Exception ex)
                {
                    Debug.LogError("❌ Error deserializing JSON: " + ex.Message);
                }

                PageSwitch();
                SlotMachine.Instance.Ready();
                
                //SlotMachineVideo.Instance.StartSpin();
                
                
            }
            else
            {
                Debug.Log("No new data. Scene not reloaded.");
            }
        }
        else
        {
            Debug.LogError("❌ Error fetching JSON: " + request.error);
        }
    }

    private bool HasDuplicateFields(User[] users)
    {
        var names = new HashSet<string>();
        var emails = new HashSet<string>();
        var phones = new HashSet<string>();

        foreach (var user in users)
        {
            // Check name
            if (!string.IsNullOrEmpty(user.name) && !names.Add(user.name))
            {
                return true;
            }

            // Check email
            if (!string.IsNullOrEmpty(user.email) && !emails.Add(user.email))
            {
                return true;
            }

            // Check phone
            if (!string.IsNullOrEmpty(user.phone) && !phones.Add(user.phone))
            {
                return true;
            }
        }

        return false; // No duplicates
    }


    public void PageSwitch()
    {
        Pageone.SetActive(false);
        PageTwo.SetActive(true);
    }
}

public static class JsonHelper
{
    public static T[] FromJson<T>(string json)
    {
        if (json.StartsWith("{\"Items\""))
        {
            try
            {
                return JsonUtility.FromJson<Wrapper<T>>(json).Items;
            }
            catch (Exception ex)
            {
                Debug.LogError("Error parsing wrapped JSON: " + ex.Message);
            }
        }
        else if (json.StartsWith("["))
        {
            try
            {
                return JsonUtility.FromJson<Wrapper<T>>(WrapArray(json)).Items;
            }
            catch (Exception ex)
            {
                Debug.LogError("Error parsing array JSON: " + ex.Message);
            }
        }

        return null;
    }

    private static string WrapArray(string rawJson)
    {
        return "{\"Items\":" + rawJson + "}";
    }

    [System.Serializable]
    private class Wrapper<T>
    {
        public T[] Items;
    }
}

