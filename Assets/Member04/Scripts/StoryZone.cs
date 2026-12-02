using UnityEngine;

public class StoryZone : MonoBehaviour
{
    public StoryUI Story;
    [TextArea] public string Message;
    public float Seconds = 7f;
    bool Used;
    void OnTriggerEnter2D(Collider2D Other)
    {
        if (Used)
        {
            return;
        }
        PipLife Pip = Other.GetComponent<PipLife>();
        if (Pip == null || Pip.Over)
        {
            return;
        }
        Used = true;
        Story.Show(Message, Seconds);
    }
}