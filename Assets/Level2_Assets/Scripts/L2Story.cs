using UnityEngine;
using System.Collections;
using TMPro;

public class L2Dialogue : MonoBehaviour
{
    public GameObject storyPanel;      
    public TMP_Text storyText;
    [TextArea] public string[] lines;
    public bool playOnStart = false;   

    bool played = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playOnStart) StartCoroutine(PlayStory());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!playOnStart && !played && other.CompareTag("Player"))
            StartCoroutine(PlayStory());
    }
    IEnumerator PlayStory()   //one line every 3 seconds
    {
        played = true;
        storyPanel.SetActive(true);
        foreach (string line in lines)
        {
            storyText.text = line;
            yield return new WaitForSeconds(3f);
        }
        storyPanel.SetActive(false);
    }
}
