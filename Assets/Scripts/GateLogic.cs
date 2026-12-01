using UnityEngine;

public class GateLogic : MonoBehaviour
{
    public Sprite openSprite;
    public Sprite closedSprite;
    public bool isOpen;
    private SpriteRenderer sp;

    public ScreenManager screens;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sp = GetComponent<SpriteRenderer>();
        Close();
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    public void Open()
    {
        isOpen = true;
        sp.sprite = openSprite;
    }

    public void Close()
    {
        isOpen = false;
        sp.sprite = closedSprite;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player" && isOpen)
        {
            screens.ShowVictory();
            Debug.Log("victory!"); // will replace with victory screen
        }
    }
}
