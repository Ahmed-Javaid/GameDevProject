using UnityEngine;
using UnityEngine.InputSystem;

public class PipMove : MonoBehaviour
{
    public InputActionAsset Controls;
    public float Spd = 6f;
    public float JumpForce = 12f;
    Rigidbody2D Body;
    InputAction Move;
    InputAction Jump;
    ContactPoint2D[] Hits = new ContactPoint2D[8];
    float Dir;
    bool JumpReq;
    bool Held;
    bool OnFloor;
    bool CutJump;

    void Awake()
    {
        Body = GetComponent<Rigidbody2D>();
        Move = Controls.FindAction("Player/Move", true);
        Jump = Controls.FindAction("Player/Jump", true);
    }
    void OnEnable()
    {
        Move.Enable();
        Jump.Enable();
    }
    void Update()
    {
        Dir = Move.ReadValue<Vector2>().x;
        Held = Jump.IsPressed();
        if (Jump.WasPressedThisFrame())
        {
            JumpReq = true;
        }
    }
    void FixedUpdate()
    {
        OnFloor = false;
        float Carry = 0f;
        int Count = Body.GetContacts(Hits);
        for (int i = 0; i < Count; i++)
        {
            if (Hits[i].normal.y > 0.5f)
            {
                OnFloor = true;
                MovingPlatform Floor = Hits[i].collider.GetComponent<MovingPlatform>();
                if (Floor == null)
                {
                    Floor = Hits[i].otherCollider.GetComponent<MovingPlatform>();
                }
                if (Floor != null)
                {
                    Carry = Floor.Carry;
                    break;
                }
            }
        }
        Vector2 Vel = Body.linearVelocity;
        Vel.x = Dir * Spd + Carry;
        if (JumpReq && OnFloor && Vel.y <= 0.1f)
        {
            Vel.y = JumpForce;
            CutJump = true;
        }
        JumpReq = false;
        if (!Held && CutJump && Vel.y > 0f)
        {
            Vel.y *= 0.5f;
            CutJump = false;
        }
        if (Vel.y <= 0f)
        {
            CutJump = false;
        }
        Body.linearVelocity = Vel;
    }
    void OnDisable()
    {
        Move.Disable();
        Jump.Disable();
        JumpReq = false;
        Held = false;
        Dir = 0f;
        CutJump = false;
    }
}