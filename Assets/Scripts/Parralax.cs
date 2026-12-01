using UnityEngine;

public class Parralax : MonoBehaviour
{
    public Transform cam;
    public float factor;
    private Vector3 startPos;
    private Vector3 camStart;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
        camStart = cam.position;
    }

    private void LateUpdate() // learned this while looking up how to apply parralax, this function runs AFTER all updated calls. It adds to the feel of parralax
    {
        Vector3 camMove = cam.position - camStart;

        transform.position = startPos + new Vector3(camMove.x * factor, camMove.y, 0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
