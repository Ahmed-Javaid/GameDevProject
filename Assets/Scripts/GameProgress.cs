using UnityEngine;

public static class GameProgress
{
    // Highest level the player may enter (Level 1 is always open).
    public static int UnlockedLevel()
    {
        return PlayerPrefs.GetInt("UnlockedLevel", 1);
    }

    public static bool IsCompleted(int level)
    {
        return PlayerPrefs.GetInt("Level" + level + "Complete", 0) == 1;
    }

    public static void CompleteLevel(int level)
    {
        PlayerPrefs.SetInt("Level" + level + "Complete", 1);
        if (level + 1 > UnlockedLevel())
            PlayerPrefs.SetInt("UnlockedLevel", level + 1);
        PlayerPrefs.Save();
    }
}