using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public float speed = 5f;
    public float gravity = -19.62f; // Increased for a "snappier" feel
    public float jumpHeight = 2f;

    private Vector3 velocity;
    private bool isGrounded;

    void Update()
    {
        // 1. Check if the player is touching the ground
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Resets velocity when landing
        }

        // 2. Horizontal Movement (WASD)
        float x = 0;
        float z = 0;
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.wKey.isPressed) z = 1;
            if (kb.sKey.isPressed) z = -1;
            if (kb.aKey.isPressed) x = -1;
            if (kb.dKey.isPressed) x = 1;

            // 3. Jump Logic
            if (kb.spaceKey.wasPressedThisFrame && isGrounded)
            {
                // The physics formula for jump height: sqrt(height * -2 * gravity)
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);

        // 4. Apply Gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}