// Remembers the chosen difficulty when the game changes from the menu to the level.
// It is not attached to anything: just save it in Assets/Scripts.
public static class GameSettings
{
    public static int difficulty = 1;   // 0 = Easy, 1 = Medium, 2 = Hard

    public static string DifficultyName()
    {
        if (difficulty == 0) return "Easy";
        if (difficulty == 2) return "Hard";
        return "Medium";
    }
}
