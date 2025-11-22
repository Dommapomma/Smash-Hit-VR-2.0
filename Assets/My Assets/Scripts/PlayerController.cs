using System;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2f;

    [Header("Input Actions")]
    public InputActionProperty moveAction; // Vector2 from left stick or WASD
    public InputActionProperty shootAction; // Button press for shooting

    [Header("Look Settings")]
    public float lookSensitivity = 2f;
    private float xRotation = 0f;

    [SerializeField]
    private int ammoCount = 10;

    [SerializeField]
    private GameObject marble;

    private CharacterController controller;
    private Transform xrCamera;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        xrCamera = Camera.main.transform;

        // Lock and hide cursor in editor for mouse look
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Get move input (Vector2)
        Vector2 input = moveAction.action.ReadValue<Vector2>();

        // Convert input to camera-relative direction
        Vector3 direction =
            xrCamera.forward * input.y +
            xrCamera.right * input.x;

        direction.y = 0f; // keep movement level

        // Apply movement
        controller.Move(direction.normalized * moveSpeed * Time.deltaTime);

        // --- Mouse Look (Editor Only) ---
        if (!UnityEngine.XR.XRSettings.isDeviceActive) // Only when headset not present
        {
            float mouseX = Mouse.current.delta.x.ReadValue() * lookSensitivity;
            float mouseY = Mouse.current.delta.y.ReadValue() * lookSensitivity;

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);

            xrCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            transform.Rotate(Vector3.up * mouseX);
        }
    }

    private void OnEnable()
    {
        shootAction.action.Enable();
        shootAction.action.performed += OnShoot;
    }
    private void OnDisable()
    {
        shootAction.action.performed -= OnShoot;
        shootAction.action.Disable();
    }   
    private void OnShoot(InputAction.CallbackContext context)
    {
        // Instantiate marble at camera position and shoot forward
        GameObject marbleInstance = Instantiate(marble, xrCamera.position + xrCamera.forward * 0.5f, Quaternion.identity);
        marbleInstance.GetComponent<Projectile>().PlayerController = this;
        Rigidbody rb = marbleInstance.GetComponent<Rigidbody>();
        rb.AddForce(xrCamera.forward * 10f, ForceMode.Impulse); // Corrected method call
        ammoCount--;
        if (ammoCount == 0)
            Debug.Log("You Lose");
    }
    public void GainAmmo(int amount)
    {
        ammoCount += amount;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Obstacle")) {
            ammoCount -= 10;
            Debug.Log("Hit Obstacle! Ammo -10");
        }
    }

}