using UnityEngine;

public static class VolumeSettings
{
    public static float Music
    {
        get { return PlayerPrefs.GetFloat("MusicVolume", 0.8f); }
        set { PlayerPrefs.SetFloat("MusicVolume", value); PlayerPrefs.Save(); }
    }

    public static float Sfx
    {
        get { return PlayerPrefs.GetFloat("SfxVolume", 0.8f); }
        set { PlayerPrefs.SetFloat("SfxVolume", value); PlayerPrefs.Save(); }
    }
}