using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
public class settingsMenu : MonoBehaviour
{
    public AudioMixer audio_mixer;
    public Slider music;
    public Slider sfx;
    public Toggle fullscreen;
    public Text music_text;
    public Text sfx_text;
    public Text fullscreen_text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        music.value=PlayerPrefs.GetFloat("music",0);
        sfx.value=PlayerPrefs.GetFloat("sfx",0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void setMusic(float v)
    {
        audio_mixer.SetFloat("MusicVolume",v);
        PlayerPrefs.SetFloat("music",v);
        PlayerPrefs.Save();
        int music_percnt=(int)((v+80)*1.25);
        music_text.text = music_percnt + "%";
    }
    public void setSFX(float v)
    {
        audio_mixer.SetFloat("SFXVolume",v);
        PlayerPrefs.SetFloat("sfx",v);
        PlayerPrefs.Save();
        int sfx_percnt=(int)((v+80)*1.25);
        sfx_text.text = sfx_percnt + "%";
    }
    public void setfullscreen(bool on)
    {
        Screen.fullScreen=on;
        if(on==true)
        {
            PlayerPrefs.SetInt("fullscreen",1);
            PlayerPrefs.Save();
            fullscreen_text.text="ON";
        }
        else
        {
            PlayerPrefs.SetInt("fullscreen",0);
            PlayerPrefs.Save();
            fullscreen_text.text="OFF";
        }
    }
}
