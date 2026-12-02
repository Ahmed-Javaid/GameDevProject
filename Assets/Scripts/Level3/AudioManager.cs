using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource musicSource, sfxSource;
    public static AudioManager Instance;
    public AudioClip jump, coin, stomp, portal, beacon, gate, bootsOn, bootsOff, checkpoint, gameOver, victory, hurt; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        musicSource.volume = VolumeSettings.Music;
    }

    void Awake()
    {
        Instance = this; // assigns the static copy to the object
    }

    public void Play(AudioClip clip) {
    sfxSource.PlayOneShot(clip, VolumeSettings.Sfx);  
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
