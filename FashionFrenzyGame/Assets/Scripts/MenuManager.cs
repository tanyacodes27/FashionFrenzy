using UnityEngine;
using UnityEngine.SceneManagement;

// Put this on the Canvas in the MainMenu scene.
public class MenuManager : MonoBehaviour
{
    [Header("Drag the three screens in")]
    public GameObject mainPanel;         // title, Play, How to play
    public GameObject difficultyPanel;   // Easy, Medium, Hard, Back
    public GameObject howToPanel;        // instructions, Close

    [Header("Must match the scene's name exactly")]
    public string gameSceneName = "Fashion Frenzy Scene";

    void Start()
    {
        Time.timeScale = 1f;   // in case we arrived from a paused game
        ShowMain();
    }

    // ----- screens -----
    public void ShowMain()         { SetPanels(true, false, false); }
    public void ShowDifficulty()   { SetPanels(false, true, false); }
    public void ShowHowToPlay()    { SetPanels(false, false, true); }

    void SetPanels(bool main, bool difficulty, bool howTo)
    {
        mainPanel.SetActive(main);
        difficultyPanel.SetActive(difficulty);
        howToPanel.SetActive(howTo);
    }

    // ----- difficulty buttons -----
    public void PlayEasy()   { StartGame(0); }
    public void PlayMedium() { StartGame(1); }
    public void PlayHard()   { StartGame(2); }

    void StartGame(int difficulty)
    {
        GameSettings.difficulty = difficulty;
        SceneManager.LoadScene(gameSceneName);
    }
}
