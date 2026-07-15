using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public float mouseSensetivity = 2f;
    public float clampAngle = 80f;
    public float cameraDistance = 5f;
    public float cameraHeight = 2f;
    public Transform playerCamera;

    private float rotx;
    public float roty;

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
        HandleCameraOrbit();
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensetivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensetivity;

        roty += mouseX;
        rotx += mouseY;
        rotx= Mathf.Clamp(rotx, -clampAngle, clampAngle);

        transform.rotation = Quaternion.Euler(0, roty, 0);
    }
    void HandleCameraOrbit()
    {
        Quaternion camRotation = Quaternion.Euler(-rotx, roty, 0);
        Vector3 camOffset = camRotation*new Vector3(0,cameraHeight,-cameraDistance);

        playerCamera.position = transform.position
            + camOffset;
        playerCamera.LookAt(transform.position + Vector3.up * cameraHeight);
    }
}
