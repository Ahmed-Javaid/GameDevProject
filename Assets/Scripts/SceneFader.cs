using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance;

    public CanvasGroup fadeGroup;
    public float fadeTime = 0.5f;

    void Awake()
    {
        // Keep only one fader alive across all scenes
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        StartCoroutine(Fade(1f, 0f));   // fade in when the game starts
    }

    // Call this from ANY script: SceneFader.LoadScene("Level2");
    public static void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;   // un-pause in case we leave from a pause menu

        if (Instance == null)  
        {
            SceneManager.LoadScene(sceneName);
            return;
        }
        Instance.StartCoroutine(Instance.FadeAndLoad(sceneName));
    }

    IEnumerator FadeAndLoad(string sceneName)
    {
        yield return Fade(0f, 1f);          // to black
        SceneManager.LoadScene(sceneName);
        yield return Fade(1f, 0f);          // back to clear
    }

    IEnumerator Fade(float from, float to)
    {
        fadeGroup.blocksRaycasts = true;    // stop clicks during the fade
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;    // works even when paused
            fadeGroup.alpha = Mathf.Lerp(from, to, t / fadeTime);
            yield return null;
        }
        fadeGroup.alpha = to;
        fadeGroup.blocksRaycasts = to > 0.5f;
    }
}