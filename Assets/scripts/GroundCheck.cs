using UnityEngine;

public class GroundCheck : MonoBehaviour
{
   [SerializeField] private PlayerJump playerJump;
    [SerializeField] Animator animator;


    void Start()
    {
        playerJump = GetComponentInParent<PlayerJump>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            playerJump.canJump = true;
            animator.SetBool("isJump",false);

        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            playerJump.canJump = false;
            animator.SetBool("isJump",true);

        }
    }
}
