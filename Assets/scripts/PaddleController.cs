using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleController : MonoBehaviour
{
    public float speed = 10f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // …•½•ûŒü‚Ì“ü—Í‚ğæ“¾
        float inputX = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) inputX -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) inputX += 1f;

        // ƒpƒhƒ‹‚ğ¶‰E‚É“®‚©‚·
        rb.linearVelocity = new Vector2(inputX * speed, 0);
    }
}