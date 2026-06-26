using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;
using System.IO;

[System.Serializable]
public class ReelSymbolData
{
    public Sprite icon;
    public int maxCount;
}

public class SlotMachineVideo : MonoBehaviour
{
    public static SlotMachineVideo Instance;
    public List<ReelSymbolData> symbols;
    public Image[] reelDisplays;

    [Header("Spin Settings")]
    public float spinDuration = 10f;
    public float initialInterval = 0.15f;
    public float minInterval = 0.02f;

    [Header("UI Panels")]
    public GameObject panelBeforeSpin;
    public GameObject panelAfterSpin;
    public GameObject Conflit;
    public RenderTexture RenderTexture;
    public AudioSource spinAudio;

    private bool isSpinning = false;

    void Awake()
    {
        Instance = this;
        StartCoroutine(WaitAndLoadMaxCountsFromFile());
    }

    void Start()
    {
        for (int i = 0; i < reelDisplays.Length && i < symbols.Count; i++)
        {
            reelDisplays[i].sprite = symbols[i].icon;
        }

        panelAfterSpin.SetActive(false);
        SingleVideoPlayerController.InsanceVid.StopVideo();
        spinAudio.Stop();
    }

    public void StartSpin()
    {
        if (!isSpinning)
        {
            StartCoroutine(SpinRoutine());
        }
    }

    IEnumerator SpinRoutine()
    {
        isSpinning = true;
        spinAudio.Play();

        List<Coroutine> spinCoroutines = new List<Coroutine>();
        for (int i = 0; i < reelDisplays.Length; i++)
        {
            float delay = i * 0.2f;
            spinCoroutines.Add(StartCoroutine(SpinReelAnimation(i, delay)));
        }

        yield return new WaitForSeconds(spinDuration + 1f);
        spinAudio.Stop();

        CheckFirstSixSymbolsMatches();
        isSpinning = false;

        yield return new WaitForSeconds(20f);

        panelBeforeSpin.SetActive(true);
        RenderTexture.Release();
        Conflit.SetActive(false);
        panelAfterSpin.SetActive(false);

        if (AreAllSymbolsDepleted())
        {
            Debug.Log("All symbols used up. Reloading...");
            SceneManager.LoadScene("SceneOne");
        }
    }

    IEnumerator SpinReelAnimation(int reelIndex, float delayStart)
    {
        yield return new WaitForSeconds(delayStart);

        float elapsed = 0f;
        float interval = initialInterval;
        float randomStopTime = Random.Range(9f, spinDuration);

        while (elapsed < randomStopTime)
        {
            var availableSymbols = symbols.Where(s => s.maxCount > 0).ToList();
            if (availableSymbols.Count == 0)
            {
                Debug.LogWarning("No available symbols with maxCount > 0!");
                yield break;
            }

            int randomIndex = Random.Range(0, availableSymbols.Count);
            reelDisplays[reelIndex].sprite = availableSymbols[randomIndex].icon;

            yield return new WaitForSeconds(interval);
            interval = Mathf.Max(minInterval, interval - Time.deltaTime * 0.01f);
            elapsed += interval;
        }

        var finalChoices = symbols.Where(s => s.maxCount > 0).ToList();
        if (finalChoices.Count == 0)
        {
            Debug.LogWarning("No valid final symbols!");
            yield break;
        }

        ReelSymbolData chosen = finalChoices[Random.Range(0, finalChoices.Count)];
        reelDisplays[reelIndex].sprite = chosen.icon;
        chosen.maxCount = Mathf.Max(0, chosen.maxCount - 1);
        Debug.Log($"Symbol '{chosen.icon.name}' used. Remaining: {chosen.maxCount}");

        SaveMaxCountsToFile();
    }

    void CheckFirstSixSymbolsMatches()
    {
        if (symbols.All(s => s.maxCount == 0))
        {
            Debug.LogWarning("All symbols have maxCount == 0. Reloading the scene...");
            SceneManager.LoadScene("SceneOne");
            return;
        }

        if (symbols.Count != 20)
        {
            Debug.LogWarning("Exactly 20 symbols are required to perform the match check.");
            return;
        }

        int[] matchCounts = new int[20];

        for (int i = 0; i < reelDisplays.Length; i++)
        {
            if (reelDisplays[i] == null || reelDisplays[i].sprite == null)
                continue;

            for (int j = 0; j < 20; j++)
            {
                if (reelDisplays[i].sprite == symbols[j].icon)
                    matchCounts[j]++;
            }
        }

        for (int i = 0; i < 20; i++)
        {
            if (matchCounts[i] > 0)
            {
                Debug.Log($"✅ Symbol[{i}] matched {matchCounts[i]} times.");
                panelAfterSpin.SetActive(false);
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
            case 19: SingleVideoPlayerController.InsanceVid.PlayVidNinthteen(); break;
            default: Debug.LogWarning("No video for index " + index); break;
        }
    }

    IEnumerator WaitAndLoadMaxCountsFromFile()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "ReelSymbolMaxCounts.txt");

        while (!File.Exists(path))
        {
            Debug.Log("Waiting for ReelSymbolMaxCounts.txt to be available...");
            yield return new WaitForSeconds(0.1f);
        }

        string[] lines = File.ReadAllLines(path);

        while (lines.Length < symbols.Count)
        {
            Debug.Log("Waiting for file to have enough lines...");
            yield return new WaitForSeconds(0.1f);
            lines = File.ReadAllLines(path);
        }

        bool dataValid = false;
        while (!dataValid)
        {
            dataValid = true;

            for (int i = 0; i < symbols.Count && i < lines.Length; i++)
            {
                if (int.TryParse(lines[i], out int value))
                {
                    symbols[i].maxCount = value;
                    if (value == 0) dataValid = false;
                }
                else
                {
                    Debug.LogWarning($"Invalid maxCount at line {i + 1}: '{lines[i]}'");
                    dataValid = false;
                }
            }

            if (!dataValid)
            {
                Debug.Log("Waiting for non-zero valid maxCounts...");
                yield return new WaitForSeconds(0.1f);
                lines = File.ReadAllLines(path);
            }
        }

        Debug.Log("MaxCount values loaded successfully.");
        SceneManager.LoadScene("SceneOne");
    }

    void SaveMaxCountsToFile()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "ReelSymbolMaxCounts.txt");
        try
        {
            List<string> lines = symbols.Select(s => s.maxCount.ToString()).ToList();
            File.WriteAllLines(path, lines);
            Debug.Log("MaxCounts saved to file.");
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error saving maxCounts: " + ex.Message);
        }
    }

    bool AreAllSymbolsDepleted()
    {
        return symbols.All(s => s.maxCount == 0);
    }
}
