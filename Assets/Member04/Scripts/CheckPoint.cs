using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    public Transform Spawn;
    public LavaRise Lava;
    public float LavaTop = 8.2f;
    public bool Used;
    public StoryUI Story;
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
        Pip.SetSpawn(Spawn.position);
        Lava.SavePoint(LavaTop);
        GetComponent<SpriteRenderer>().color = Color.green;
        Story.Show("Checkpoint reached! The lava pauses for 3 seconds. " +"If Pip falls, he will return here.",6f);
    }
}