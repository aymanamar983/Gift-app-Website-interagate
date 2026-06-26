using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;

[System.Serializable]
public class SlotSymbol
{
    public Sprite sprite;
    public int maxCount;
}

public class SlotMachine : MonoBehaviour
{
    public static SlotMachine Instance;

    public List<SlotSymbol> slotSymbols;
    public Image[] reelImages;
    public float spinSpeed = 0.05f;
    public GameObject PageOne;
    public GameObject PageTwo;
    public GameObject video;
    public RenderTexture winren;
    private bool isSpinning = false;
    private Dictionary<Sprite, int> remainingCounts;
    public AudioSource winAud;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        LoadMaxCountsFromText();
        remainingCounts = new Dictionary<Sprite, int>();

        foreach (var symbol in slotSymbols)
        {
            if (symbol.sprite == null)
            {
                Debug.LogWarning("⚠️ A SlotSymbol sprite is missing in the inspector!");
                continue;
            }

            if (!remainingCounts.ContainsKey(symbol.sprite))
            {
                Debug.Log($"✅ Initializing symbol: {symbol.sprite.name} with count {symbol.maxCount}");
                remainingCounts[symbol.sprite] = symbol.maxCount;
            }
            else
            {
                Debug.LogWarning($"⚠️ Duplicate sprite found: {symbol.sprite.name} — ignoring duplicate entry.");
            }
        }

        //bool loaded = LoadRemainingCounts();





        winAud.Stop();
        video.SetActive(false);
        SingleVideoPlayerController.InsanceVid.StopVideo();
    }

    public void Ready()
    {
        StartCoroutine(SpinSlots());
    }

    void Update()
    {
        
    }


    IEnumerator SpinSlots()
    {
        if (isSpinning)
            yield break;

        isSpinning = true;
        winAud.Play();
        float spinDuration = 10f;
        float elapsed = 0f;

        int[] spriteIndexes = new int[reelImages.Length];
        float spinSpeed = 0.1f;

        // Start spinning animation
        while (elapsed < spinDuration)
        {
            for (int i = 0; i < reelImages.Length; i++)
            {
                spriteIndexes[i] = (spriteIndexes[i] + 1) % slotSymbols.Count;
                Sprite spinSprite = slotSymbols[spriteIndexes[i]].sprite;

                if (spinSprite != null)
                {
                    reelImages[i].sprite = spinSprite;
                }
                else
                {
                    Debug.LogWarning($"SlotSymbol at index {spriteIndexes[i]} has a null sprite!");
                }
            }

            yield return new WaitForSeconds(spinSpeed);
            elapsed += spinSpeed;
        }

        // Final selected symbols
        for (int i = 0; i < reelImages.Length; i++)
        {
            Sprite selected = GetRandomAvailableSprite();
            if (selected != null)
            {
                reelImages[i].sprite = selected;
                reelImages[i].SetNativeSize();

                // Force refresh
                reelImages[i].gameObject.SetActive(false);
                reelImages[i].gameObject.SetActive(true);
            }
            else
            {
                Debug.LogWarning("No available sprite to assign. All symbols may be exhausted.");
                SceneManager.LoadScene("SceneTwo");
                yield break;
            }
        }

        Canvas.ForceUpdateCanvases();
        yield return new WaitForSeconds(0.5f); // Show final symbols for a moment

        CheckFirstSixSymbolsMatches(); // Safe to check now

        isSpinning = false;
        winAud.Stop();

        yield return new WaitForSeconds(20f); // Wait before showing next page

        PageOne.SetActive(true);
        winren.Release();
        video.SetActive(false);
        PageTwo.SetActive(false);
    }







    Sprite GetRandomAvailableSprite()
    {
        List<Sprite> available = new List<Sprite>();

        foreach (var entry in remainingCounts)
        {
            if (entry.Value > 0)
                available.Add(entry.Key);
        }

        if (available.Count == 0)
        {
            Debug.LogError("❌ All symbols have been used up!");
            SceneManager.LoadScene("SceneTwo");
            return null;
        }

        Sprite selected = available[Random.Range(0, available.Count)];

        // 🛡️ Decrease count immediately to prevent overuse
        remainingCounts[selected]--;

        Debug.Log($"🎰 Selected sprite: {selected.name}, remaining: {remainingCounts[selected]}");

        return selected;
    }


    void CheckFirstSixSymbolsMatches()
    {

        if (slotSymbols.Count != 20)
        {
            Debug.LogWarning("Exactly 20 symbols are expected.");
            return;
        }

        int[] matchCounts = new int[slotSymbols.Count];

        for (int i = 0; i < reelImages.Length; i++)
        {
            if (reelImages[i] == null || reelImages[i].sprite == null)
                continue;

            for (int j = 0; j < slotSymbols.Count; j++)
            {
                if (reelImages[i].sprite == slotSymbols[j].sprite)
                    matchCounts[j]++;
            }
        }

        for (int i = 0; i < slotSymbols.Count; i++)
        {
            if (matchCounts[i] > 0)
            {
                Debug.Log($"✅ Symbol[{i}] matched {matchCounts[i]} times.");
                // Optional: call a method to play a video or show effect
                PageTwo.SetActive(false);
                PlayCorrespondingVideo(i);
            }
            else
            {
                Debug.Log($"❌ Symbol[{i}] did not match.");
            }
        }
    }

    void PlayCorrespondingVideo(int index)
    {
        if (index < 0 || index >= 20) // Check for valid index range
        {
            Debug.LogWarning("Invalid video index: " + index);
            return;
        }

        switch (index)
        {
            case 0: SingleVideoPlayerController.InsanceVid.PlayVidOne(); break;
            case 1: SingleVideoPlayerController.InsanceVid.PlayVidTwo(); break;
            case 2: SingleVideoPlayerController.InsanceVid.PlayVidThree(); break;
            case 3: SingleVideoPlayerController.InsanceVid.PlayVidFour(); break;
            case 4: SingleVideoPlayerController.InsanceVid.PlayVidFive(); break;
            case 5: SingleVideoPlayerController.InsanceVid.PlayVidSix(); break;
            case 6: SingleVideoPlayerController.InsanceVid.PlayVidSeven(); break;
            case 7: SingleVideoPlayerController.InsanceVid.PlayVidEight(); break;
            case 8: SingleVideoPlayerController.InsanceVid.PlayVidNinth(); break;
            case 9: SingleVideoPlayerController.InsanceVid.PlayVidTenth(); break;
            case 10: SingleVideoPlayerController.InsanceVid.PlayVidElevth(); break;
            case 11: SingleVideoPlayerController.InsanceVid.PlayVidTwel(); break;
            case 12: SingleVideoPlayerController.InsanceVid.PlayVidThirteen(); break;
            case 13: SingleVideoPlayerController.InsanceVid.PlayVidFourteen(); break;
            case 14: SingleVideoPlayerController.InsanceVid.PlayVidFifteen(); break;
            case 15: SingleVideoPlayerController.InsanceVid.PlayVidSixteen(); break;
            case 16: SingleVideoPlayerController.InsanceVid.PlayVidSeventeen(); break;
            case 17: SingleVideoPlayerController.InsanceVid.PlayVidEighteen(); break;
            case 18: SingleVideoPlayerController.InsanceVid.PlayVidNinthteen(); break;
            case 19: SingleVideoPlayerController.InsanceVid.PlayVidTwenteen(); break;
            default: Debug.LogWarning("No video for index " + index); break;
        }
    }


    IEnumerator SwitchPage()
    {
        //video.SetActive(true);
        yield return new WaitForSeconds(1f);
        video.SetActive(true);
        PageOne.SetActive(true);
        PageTwo.SetActive(false);
    }

    // Optional debug method
    public void DebugRemainingCounts()
    {
        foreach (var kvp in remainingCounts)
        {
            Debug.Log($"Sprite: {kvp.Key?.name}, Remaining: {kvp.Value}");
        }
    }

    void LoadMaxCountsFromText()
    {
        string path = System.IO.Path.Combine(Application.streamingAssetsPath, "ReelSymbolMaxCounts.txt");

        if (!System.IO.File.Exists(path))
        {
            Debug.LogError("MaxCount file not found at " + path);
            return;
        }

        string[] lines = System.IO.File.ReadAllLines(path);

        if (lines.Length != slotSymbols.Count)
        {
            Debug.LogWarning($"Count mismatch: expected {slotSymbols.Count}, but got {lines.Length} lines in the file.");
        }

        for (int i = 0; i < slotSymbols.Count && i < lines.Length; i++)
        {
            if (int.TryParse(lines[i], out int count))
            {
                slotSymbols[i].maxCount = count;
            }
            else
            {
                Debug.LogWarning($"Invalid number at line {i + 1}: '{lines[i]}'");
            }
        }
    }

    void SaveRemainingCounts()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, "RemainingCounts.txt");
        List<string> lines = new List<string>();

        foreach (var symbol in slotSymbols)
        {
            if (symbol.sprite != null && remainingCounts.TryGetValue(symbol.sprite, out int count))
            {
                lines.Add(count.ToString());
            }
            else
            {
                lines.Add("0"); // Fallback to 0 if missing
            }
        }

        System.IO.File.WriteAllLines(path, lines);
        Debug.Log("Remaining counts saved to: " + path);
    }
    void OnApplicationQuit()
    {
        SaveRemainingCounts();
    }

    bool LoadRemainingCounts()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, "RemainingCounts.txt");

        if (!System.IO.File.Exists(path))
            return false;

        string[] lines = System.IO.File.ReadAllLines(path);

        if (lines.Length != slotSymbols.Count)
        {
            Debug.LogWarning("Saved remaining count lines don't match symbol count.");
            return false;
        }

        remainingCounts = new Dictionary<Sprite, int>();

        for (int i = 0; i < slotSymbols.Count; i++)
        {
            if (int.TryParse(lines[i], out int count))
            {
                slotSymbols[i].maxCount = count;
                if (slotSymbols[i].sprite != null)
                    remainingCounts[slotSymbols[i].sprite] = count;
            }
            else
            {
                Debug.LogWarning($"Invalid saved count on line {i + 1}: {lines[i]}");
            }
        }

        return true;
    }


}
