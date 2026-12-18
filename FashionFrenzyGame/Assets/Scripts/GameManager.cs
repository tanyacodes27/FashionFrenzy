using UnityEngine;

// Put this on ONE empty object in the scene called "GameManager".
// For now it only holds the list of all clothes the game can ask for.
// Later it will also keep the score.
public class GameManager : MonoBehaviour
{
    // "static" means there is only ONE shared copy, so any script can say
    // GameManager.Instance to find it, without needing a link in the Inspector.
    public static GameManager Instance;

    [Header("All clothes a customer can wish for (3 of each)")]
    public ClothingOption[] tops;
    public ClothingOption[] bottoms;
    public ClothingOption[] shoes;

    [Header("Difficulty: seconds each customer waits")]
    public float easyTime = 40f;
    public float mediumTime = 30f;
    public float hardTime = 20f;

    public float PatienceTime
    {
        get
        {
            if (GameSettings.difficulty == 0) return easyTime;
            if (GameSettings.difficulty == 2) return hardTime;
            return mediumTime;
        }
    }

    // Awake runs before any Start, so Instance is ready when customers start.
    void Awake()
    {
        Instance = this;
    }

    [Header("Score and counters (watch these while playing)")]
    public int delightScore;
    public int servedCount;
    public int lostCount;
    public int finishedCount;

    [Header("Level settings")]
    public int totalCustomers = 6;
    public int oneStarScore = 400;
    public int twoStarScore = 700;
    public int threeStarScore = 1000;

    public void AddDelight(int points)
    {
        delightScore += points;
        if (UIManager.Instance != null) UIManager.Instance.UpdateHUD();
    }

    public void CustomerFinished(bool served)
    {
        finishedCount++;

        if (served) servedCount++;
        else lostCount++;

        if (UIManager.Instance != null) UIManager.Instance.UpdateHUD();

        if (finishedCount >= totalCustomers)
        {
            EndLevel();
        }
    }

    void EndLevel()
    {
        int stars = 0;
        if (delightScore >= oneStarScore) stars = 1;
        if (delightScore >= twoStarScore) stars = 2;
        if (delightScore >= threeStarScore) stars = 3;

        Debug.Log("LEVEL COMPLETE! Delight score: " + delightScore + " | Stars: " + stars);

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowResult(delightScore, stars, servedCount, lostCount);
        }
    }
}
