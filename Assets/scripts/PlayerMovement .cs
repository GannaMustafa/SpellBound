using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;
    public Transform playercamera;
    public float movespeed = 5f;
    public float sprintSpeed = 8f;
    private bool isMoving = false;
    [SerializeField] Animator animator;
    [SerializeField] BoxCollider punch;
    [SerializeField] BoxCollider kick;
    



    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Movement();
        HandleActions();
    }

    void Movement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        bool isSprinting = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        float inputMagnitude = new Vector2(horizontal, vertical).magnitude;


        float speedValue = 0f;
        
        if (inputMagnitude > 0.1f)
        {
            speedValue = isSprinting ? 1f : 0.5f;
        }
        else
        {
            speedValue = 0f; 
        }
        
        animator.SetFloat("Speed", speedValue);

        Vector3 camForward = playercamera.forward;
        Vector3 camRight = playercamera.right;

        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = (camForward * vertical + horizontal * camRight).normalized;
        

        float currentSpeed = isSprinting ? sprintSpeed : movespeed;

        Vector3 velocity = new Vector3(moveDir.x * currentSpeed, rb.linearVelocity.y, moveDir.z * currentSpeed);

        rb.linearVelocity = velocity;
    }
     void HandleActions()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            animator.SetTrigger("Kick");
        } 
        if (Input.GetKeyDown(KeyCode.T))
        {
            animator.SetTrigger("Punch");
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            animator.SetTrigger("Dance");
        }
        if (Input.GetKeyDown(KeyCode.X))
        {
            animator.SetTrigger("Shoot");
        }
    }
    public float kickForce = 10f;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ground"))
        {
            if (kick != null)
            {
                other.attachedRigidbody.AddForce(transform.forward * kickForce, ForceMode.Impulse);
            }
            if (punch != null)
            {
                other.attachedRigidbody.AddForce(transform.forward * kickForce, ForceMode.Impulse );
            }
        }
    }
}