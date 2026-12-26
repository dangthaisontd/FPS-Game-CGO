using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    [Header("Mouse seting")]
    [SerializeField] private float mouseSensivity = 500f;
    [SerializeField] private float xRotation;
    [SerializeField] private float yRotation;
    [SerializeField] private float MinX =-90f;
    [SerializeField] private float MaxX = 90f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensivity * Time.deltaTime;

        xRotation -= mouseY;
        yRotation += mouseX;
        xRotation =Mathf.Clamp(xRotation, MinX, MaxX);
        transform.rotation= Quaternion.Euler(xRotation, yRotation, 0);
    }
}
