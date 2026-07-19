using UnityEngine;

public class FirstPersonCamera : MonoBehaviour
{
    public float mouseSensetivity = 2f; 
    public float clampAngle = 80f;
    public Transform playerCamera;

    private float rotx; 
    private float roty; 

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        roty = transform.rotation.eulerAngles.y;
        rotx = 0f;
    }

    void Update()
    {
        HandleMouseLook();
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensetivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensetivity;

        roty += mouseX;
        rotx -= mouseY; 

        rotx = Mathf.Clamp(rotx, -clampAngle, clampAngle);

        transform.rotation = Quaternion.Euler(0f, roty, 0f);

        playerCamera.localRotation = Quaternion.Euler(rotx, 0f, 0f);
    }
}