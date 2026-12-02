using UnityEngine;

public class CamFollow : MonoBehaviour
{
    public Transform Pip;
    public float LowY = 2f;
    public float HighY = 27f;
    public float LookUp = 1.5f;
    public float Spd = 8f;
    void LateUpdate()
    {
        if (Pip == null)
        {
            return;
        }
        float Y = Pip.position.y + LookUp;
        Y = Mathf.Clamp(Y, LowY, HighY);
        Vector3 Pos = transform.position;
        Pos.y = Mathf.Lerp(Pos.y, Y, Spd * Time.deltaTime);
        transform.position = Pos;
    }
}