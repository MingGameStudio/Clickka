using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("Variables")]

    [SerializeField] public bool _unlockedJump;
    [SerializeField] public bool _unlockedLeftMovement;
    [SerializeField] public bool _unlockedRightMovement;
    // public bool UnlockedJump => _unlockedJump;
    // public bool UnlockedLeftMovement => _unlockedLeftMovement;
    // public bool UnlockedRightMovement => _unlockedRightMovement;

    // Idk how to set up protection so i'll just leave it here like this for now

    [Header("Movement")]
    [SerializeField] float LeftMovementAmount = 5;
    [SerializeField] float RightMovementAmount = 5;

    [Header("Jump")]
    [SerializeField] float JumpStrength = 10f;
    [SerializeField] private bool canJump;
    [SerializeField] private LayerMask jumpableGround;
    [SerializeField] private Transform GroundDetector;
    [SerializeField] private float GroundDetectorRadius = 0.2f;

    [Header("Coyote Time")]
    [SerializeField] private float coyoteTime = 0.2f;
    [SerializeField] private float coyoteTimeCounter;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        _unlockedJump = true;
        _unlockedLeftMovement = true;
        _unlockedRightMovement = true;
        // FOR NOW ZEHAAHAHAHHA, ignore my blackbeard ahh laugh
    }
    void Update()
    {
        if (canJump && rb.linearVelocityY <= 0f)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else {
            coyoteTimeCounter -= Time.deltaTime;
        }
        canJump = Physics2D.OverlapCircle(GroundDetector.transform.position, GroundDetectorRadius, jumpableGround);
        if (Input.GetKeyDown(KeyCode.UpArrow) || 
        Input.GetKeyDown(KeyCode.W) || 
        Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
    } 
    void Jump()
    {
        if (_unlockedJump == true)
        {
            if (coyoteTimeCounter > 0f)
            {
                coyoteTimeCounter = 0f;
                rb.AddForce(new Vector2(0, JumpStrength), ForceMode2D.Impulse);
            }
        }
    }
    void FixedUpdate()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        float previousYVelocity = rb.linearVelocity.y;
        rb.linearVelocity = new Vector2(0,previousYVelocity);
        // this basically resets the velocity to 0, so the player doesn't keep moving when no input is given.
        // it keeps shit snappy (:
        if (_unlockedLeftMovement == true)
        {
            if (moveInput < 0)
            {
                rb.linearVelocity = new Vector2(-1 * LeftMovementAmount, rb.linearVelocity.y);
            }
            
        }
        if (_unlockedRightMovement == true)
        {
            if (moveInput > 0)
            {
                rb.linearVelocity = new Vector2(1 * RightMovementAmount, rb.linearVelocity.y);
            }
        }
    }



}
