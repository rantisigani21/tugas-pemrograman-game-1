using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        move();
    }

    // Update is called once per frame
    void Update()
    {
        ReadMovement();
    }

    void move()
    {
        rb.MovePosition(rb.position + moveDirection * (speed * Time.fixedDeltaTime));
    }

    void ReadMovement()
    {
        // Menggunakan Unity Input System dengan WASD dan Arrow Keys
        Vector2 keyboardInput = Vector2.zero;
        
        // WASD
        if (Keyboard.current.wKey.isPressed) keyboardInput.y += 1;
        if (Keyboard.current.sKey.isPressed) keyboardInput.y -= 1;
        if (Keyboard.current.aKey.isPressed) keyboardInput.x -= 1;
        if (Keyboard.current.dKey.isPressed) keyboardInput.x += 1;
        
        // Arrow Keys
        if (Keyboard.current.upArrowKey.isPressed) keyboardInput.y += 1;
        if (Keyboard.current.downArrowKey.isPressed) keyboardInput.y -= 1;
        if (Keyboard.current.leftArrowKey.isPressed) keyboardInput.x -= 1;
        if (Keyboard.current.rightArrowKey.isPressed) keyboardInput.x += 1;
        
        moveDirection = keyboardInput.normalized;
    }
}
