/*using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;
    public Transform playercamera;
    public float movespeed = 4f;
    public float sprintspeed = 8f;
    public float kickforce = 5f;
    private bool isMoving = false;
    [SerializeField] Animator animator;

    [SerializeField] BoxCollider punch;
    [SerializeField] BoxCollider kick;



    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        Movement();
        HandleActions();
    }


    void Movement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        bool isSprinting = Input.GetKeyDown(KeyCode.LeftShift)|| Input.GetKeyDown(KeyCode.RightShift);

        float inputMagnitude = new Vector2(horizontal, vertical).magnitude;

        isMoving = inputMagnitude > 0.1f;

        float targetSpeed = 0f;

        if (isMoving)
        {
            targetSpeed = isSprinting ? 1f : 0.5f;
        }
        animator.SetFloat("Speed", targetSpeed);



        Vector3 camForward = playercamera.forward;
        Vector3 camRight = playercamera.right;

        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = (camForward * vertical + horizontal * camRight).normalized;

        float currentspeed=isSprinting? sprintspeed: movespeed;

        Vector3 velocity = new Vector3(moveDir.x * currentspeed, rb.linearVelocity.y, moveDir.z * currentspeed);

        rb.linearVelocity = velocity;
    }

    void HandleActions()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            animator.SetTrigger("Punch");
        }
        if (Input.GetKeyDown(KeyCode.K))
        {
            animator.SetTrigger("Kick");
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            animator.SetTrigger("Dance");
        }


    }
    private void OnTriggerEnter(Collider other)
    {


        if (!other.CompareTag("Ground"))
        {
            if (kick != null)
            {
                other.gameObject.GetComponent<Rigidbody>().AddForce(transform.forward * kickforce);
            }
            if (punch != null)
            {
                other.gameObject.GetComponent<Rigidbody>().AddForce(transform.forward * kickforce);
            } 
        }
    }
}*/