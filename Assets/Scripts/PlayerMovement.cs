using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float rotationSpeed = 10f;
    public float driftSpeed = 1f;
    private float timer = 0;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer; // Cached SpriteRenderer reference
    private Vector2 movementInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        
        // Grab the sprite renderer attached to this object (or its children if needed)
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    void Update()
    {
        // Access the keyboard directly
        var keyboard = Keyboard.current;
        if (keyboard == null) return; // No keyboard connected

        float x = 0;
        float y = 0;

        // Read keys explicitly
        if (keyboard.wKey.isPressed) y = 1;
        if (keyboard.sKey.isPressed) y = -1;
        if (keyboard.dKey.isPressed) x = 1;
        if (keyboard.aKey.isPressed) x = -1;

        // Create the input vector and normalize it for consistent diagonal speed
        movementInput = new Vector2(x, y).normalized;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movementInput * speed;

        if (movementInput.sqrMagnitude > 0.01f)
        {
            timer = 0;
            float targetAngle = Mathf.Atan2(movementInput.y, movementInput.x) * Mathf.Rad2Deg;
            float smoothedAngle = Mathf.MoveTowardsAngle(rb.rotation, targetAngle, rotationSpeed * Time.fixedDeltaTime * 100f);
            rb.MoveRotation(smoothedAngle);
        } 
        else 
        {
            timer += Time.fixedDeltaTime;
        }

        if(timer > 3) {
            float currentZRotation = transform.eulerAngles.z;

            // Calculate the absolute shortest distance to 0 and 180
            float distanceToZero = Mathf.Abs(Mathf.DeltaAngle(currentZRotation, 0f));
            float distanceTo180 = Mathf.Abs(Mathf.DeltaAngle(currentZRotation, 180f));

            float targetAngle = 0;
            // Determine which one is closer
            if (distanceToZero < distanceTo180)
            {
                targetAngle = 0;
            }
            else
            {
                targetAngle = 180;
            }
            
            float smoothedAngle = Mathf.MoveTowardsAngle(rb.rotation, targetAngle, driftSpeed * Time.fixedDeltaTime * 100f);
            rb.MoveRotation(smoothedAngle);
        }

        // Handle sprite flipping based on the final rotation angle
        HandleSpriteFlip();
    }

    private void HandleSpriteFlip()
    {
        if (spriteRenderer == null) return;

        // Unity rotations can wrap past 360 or go negative. 
        // Mathf.DeltaAngle normalizes the angle to a clean range between -180 and 180 degrees.
        float normalizedAngle = Mathf.Abs(Mathf.DeltaAngle(0, rb.rotation));

        // If the absolute normalized angle is greater than 90, the character is facing left.
        if (normalizedAngle > 90f)
        {
            spriteRenderer.flipY = true;
        }
        else
        {
            spriteRenderer.flipY = false;
        }
    }
}