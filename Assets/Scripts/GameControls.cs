using UnityEngine;

// Keys saved in PlayerPrefs so the Controls screen can change them.
public static class GameControls
{
    public static KeyCode Left => Get("Key_Left", KeyCode.A);
    public static KeyCode Right => Get("Key_Right", KeyCode.D);
    public static KeyCode Jump => Get("Key_Jump", KeyCode.Space);
    public static KeyCode Pause => Get("Key_Pause", KeyCode.Escape);

    static KeyCode Get(string saveName, KeyCode defaultKey)
    {
        return (KeyCode)PlayerPrefs.GetInt(saveName, (int)defaultKey);
    }

    public static void Set(string saveName, KeyCode newKey)
    {
        PlayerPrefs.SetInt(saveName, (int)newKey);
        PlayerPrefs.Save();
    }
}