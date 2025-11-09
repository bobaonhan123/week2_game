using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveInput = Vector2.zero;
        
        if (Keyboard.current.wKey.isPressed) moveInput.y = 1;
        if (Keyboard.current.sKey.isPressed) moveInput.y = -1;
        if (Keyboard.current.aKey.isPressed) moveInput.x = -1;
        if (Keyboard.current.dKey.isPressed) moveInput.x = 1;
        
        if (Keyboard.current.upArrowKey.isPressed) moveInput.y = 1;
        if (Keyboard.current.downArrowKey.isPressed) moveInput.y = -1;
        if (Keyboard.current.leftArrowKey.isPressed) moveInput.x = -1;
        if (Keyboard.current.rightArrowKey.isPressed) moveInput.x = 1;
        
        rb.linearVelocity = moveInput.normalized * speed;
    }
}
