using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// Put this on the HUDCanvas object.
// It shows the score, the customer count, the delight bar, the banner,
// the pause menu, the result panel and floating "+150" text.
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Drag these in")]
    public TMP_Text delightText;
    public TMP_Text customersText;
    public Slider delightBar;
    public Image star1;       // children of DelightBar; the script places them
    public Image star2;
    public Image star3;

    [Header("Star colours")]
    public Color starOff = new Color(0.35f, 0.35f, 0.35f, 1f);   // dim until earned
    public Color starOn = new Color(1f, 1f, 1f, 1f);             // full colour when earned

    [Header("Star placement")]
    public float starSize = 60f;       // width and height of each star
    public float starYOffset = 0f;     // + moves stars up, - moves them down (0 = centred on the bar)

    [Header("Result panel (starts hidden)")]
    public GameObject resultPanel;
    public TMP_Text resultScoreText;
    public Image[] resultStars;        // size 3

    [Header("Level banner (starts hidden)")]
    public GameObject banner;
    public TMP_Text bannerText;

    [Header("Pause (optional)")]
    public GameObject pausePanel;

    [Header("Scene names (must match exactly)")]
    public string menuSceneName = "MainMenu";

    [Header("Floating text (optional)")]
    public GameObject floatingTextPrefab;
    public float floatingTextHeight = 200f;   // how far above the customer it starts (pixels)

    private bool ready = false;   // true only when the HUD boxes are filled in
    private bool paused = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ready = CheckReferences();
        if (!ready) return;

        GameManager gm = GameManager.Instance;

        // The bar and the stars use the thresholds from the GameManager
        delightBar.minValue = 0;
        delightBar.maxValue = gm.threeStarScore;

        PlaceStar(star1, gm.oneStarScore, gm.threeStarScore);
        PlaceStar(star2, gm.twoStarScore, gm.threeStarScore);
        PlaceStar(star3, gm.threeStarScore, gm.threeStarScore);

        UpdateHUD();
    }

    // Tells you exactly which box is empty, instead of crashing the game
    bool CheckReferences()
    {
        bool ok = true;

        if (GameManager.Instance == null) { Debug.LogError("UIManager: there is no GameManager in the scene"); ok = false; }
        if (delightText == null) { Debug.LogError("UIManager: Delight Text is not assigned"); ok = false; }
        if (customersText == null) { Debug.LogError("UIManager: Customers Text is not assigned"); ok = false; }
        if (delightBar == null) { Debug.LogError("UIManager: Delight Bar is not assigned"); ok = false; }
        if (star1 == null) { Debug.LogError("UIManager: Star 1 is not assigned"); ok = false; }
        if (star2 == null) { Debug.LogError("UIManager: Star 2 is not assigned"); ok = false; }
        if (star3 == null) { Debug.LogError("UIManager: Star 3 is not assigned"); ok = false; }

        return ok;
    }

    // The GameManager calls this whenever the score or counts change
    public void UpdateHUD()
    {
        if (!ready) return;

        GameManager gm = GameManager.Instance;

        delightText.text = "Delight: " + gm.delightScore;
        customersText.text = "Customers: " + gm.finishedCount + "/" + gm.totalCustomers;
        delightBar.value = gm.delightScore;

        star1.color = gm.delightScore >= gm.oneStarScore ? starOn : starOff;
        star2.color = gm.delightScore >= gm.twoStarScore ? starOn : starOff;
        star3.color = gm.delightScore >= gm.threeStarScore ? starOn : starOff;
    }

    // Puts a star on the bar at its score mark (400, 700, 1000)
    void PlaceStar(Image star, int score, int maxScore)
    {
        float position = (float)score / maxScore;   // 0 = left end, 1 = right end

        RectTransform rect = star.rectTransform;
        rect.anchorMin = new Vector2(position, 0.5f);
        rect.anchorMax = new Vector2(position, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(starSize, starSize);
        rect.anchoredPosition = new Vector2(0f, starYOffset);
    }

    // ---------- RESULT PANEL ----------

    // The GameManager calls this from EndLevel()
    public void ShowResult(int score, int stars, int served, int lost)
    {
        if (resultPanel == null)
        {
            Debug.LogWarning("UIManager: Result Panel is not assigned");
            return;
        }

        resultPanel.SetActive(true);

        if (resultScoreText != null)
        {
            resultScoreText.text = "Delight Score: " + score + "\nServed: " + served + "   Lost: " + lost;
        }

        if (resultStars != null)
        {
            for (int i = 0; i < resultStars.Length; i++)
            {
                resultStars[i].color = (i < stars) ? starOn : starOff;
            }
        }
    }

    // ---------- BANNER ----------

    public void ShowBanner(string message, float seconds)
    {
        if (banner == null) return;
        if (bannerText != null) bannerText.text = message;
        StartCoroutine(BannerRoutine(seconds));
    }

    IEnumerator BannerRoutine(float seconds)
    {
        banner.SetActive(true);
        yield return new WaitForSeconds(seconds);
        banner.SetActive(false);
    }

    // ---------- BUTTONS (hook these up in each Button's OnClick list) ----------

    public void TogglePause()
    {
        paused = !paused;
        Time.timeScale = paused ? 0f : 1f;
        if (pausePanel != null) pausePanel.SetActive(paused);
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    // ---------- FLOATING TEXT ----------

    // Shows text such as +150 above a spot in the game world
    public void ShowFloatingText(string message, Vector3 worldPosition)
    {
        if (floatingTextPrefab == null) return;

        GameObject floating = Instantiate(floatingTextPrefab, transform);

        Vector3 screenPoint = Camera.main.WorldToScreenPoint(worldPosition);
        screenPoint.z = 0;
        floating.transform.position = screenPoint + new Vector3(0f, floatingTextHeight, 0f);

        TMP_Text label = floating.GetComponent<TMP_Text>();
        if (label != null) label.text = message;
    }
}