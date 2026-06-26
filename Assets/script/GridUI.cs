using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

[System.Serializable]
public class SlotSymboll
{
    public Sprite spritee;
    public int maxCountt;
}

public class GridUI : MonoBehaviour
{
    public static GridUI insanceGrid;
    public List<SlotSymboll> slotSymbols;
    public Image[] reelImages;
    public float spinSpeed = 0.05f;
    public GameObject PageOne;
    public GameObject PageTwo;

    private bool isSpinning = false;
    private Dictionary<Sprite, int> remainingCounts;

    private Vector3[] originalPositions;
    private Vector3[] originalScales;

    void Awake()
    {
        insanceGrid = this;
    }

    void Start()
    {
        remainingCounts = new Dictionary<Sprite, int>();
        foreach (var symbol in slotSymbols)
        {
            remainingCounts[symbol.spritee] = symbol.maxCountt;
        }

        // Save original positions and scales
        originalPositions = new Vector3[reelImages.Length];
        originalScales = new Vector3[reelImages.Length];
        for (int i = 0; i < reelImages.Length; i++)
        {
            originalPositions[i] = reelImages[i].rectTransform.anchoredPosition3D;
            originalScales[i] = reelImages[i].rectTransform.localScale;
        }

        //StartCoroutine(SpinLoopWatcher());
    }

    public void SpinStart()
    {
        StartCoroutine(SpinSlots());
    }

    IEnumerator SpinLoopWatcher()
    {
        while (!AllSymbolsUsedUp())
        {
            yield return new WaitUntil(() => PageTwo.activeInHierarchy);
            yield return StartCoroutine(SpinSlots());
            yield return new WaitUntil(() => !PageTwo.activeInHierarchy);
            yield return new WaitForSeconds(1f);
        }

        Debug.Log("All symbols used. Loading GameScene...");
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("GameScene");
    }

    IEnumerator SpinSlots()
    {
        if (isSpinning)
            yield break;

        isSpinning = true;

        // Reset visuals
        foreach (Image img in reelImages)
        {
            img.rectTransform.localScale = Vector3.one;
        }

        int totalSteps = Random.Range(15, 25);
        int currentIndex = 0;
        float currentSpeed = spinSpeed;

        for (int i = 0; i < totalSteps; i++)
        {
            AnimateSlotHighlight(currentIndex);
            yield return new WaitForSeconds(currentSpeed);
            ResetSlot(currentIndex);

            currentIndex = (currentIndex + 1) % reelImages.Length;
            currentSpeed += 0.01f;
        }

        int selectedIndex = currentIndex % reelImages.Length;
        Sprite selectedSprite = GetRandomAvailableSprite();

        if (selectedSprite != null)
        {
            reelImages[selectedIndex].sprite = selectedSprite;
            remainingCounts[selectedSprite]--;
            Debug.Log($"Selected slot {selectedIndex} got {selectedSprite.name}, remaining: {remainingCounts[selectedSprite]}");

            // Final animation
            Sequence bounce = DOTween.Sequence();
            bounce.Append(reelImages[selectedIndex].rectTransform.DOScale(1.3f, 0.3f).SetEase(Ease.OutBack));
            bounce.Append(reelImages[selectedIndex].rectTransform.DOScale(1f, 0.3f).SetEase(Ease.InOutSine));
            yield return bounce.WaitForCompletion();
        }

        // Restore all to original position and scale
        for (int i = 0; i < reelImages.Length; i++)
        {
            reelImages[i].rectTransform.anchoredPosition3D = originalPositions[i];
            reelImages[i].rectTransform.localScale = originalScales[i];
        }

        isSpinning = false;
        yield return StartCoroutine(SwitchPage());
    }

    void AnimateSlotHighlight(int index)
    {
        reelImages[index].rectTransform.DOScale(1.2f, 0.2f).SetEase(Ease.OutQuad);
    }

    void ResetSlot(int index)
    {
        reelImages[index].rectTransform.DOScale(1f, 0.15f).SetEase(Ease.InOutQuad);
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
            return null;

        return available[Random.Range(0, available.Count)];
    }

    bool AllSymbolsUsedUp()
    {
        foreach (var count in remainingCounts.Values)
        {
            if (count > 0)
                return false;
        }
        return true;
    }

    IEnumerator SwitchPage()
    {
        yield return new WaitForSeconds(10f);
        PageOne.SetActive(true);
        PageTwo.SetActive(false);
    }
}
