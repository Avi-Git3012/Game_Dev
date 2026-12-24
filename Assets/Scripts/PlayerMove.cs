using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public float speed = 6f;
    public float limitX = 10f;
    public float limitY = 6f;

    Rigidbody rb;
    Vector2 input;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        var k = Keyboard.current;
        float x = 0, y = 0;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1;
        if (k.wKey.isPressed || k.upArrowKey.isPressed) y += 1;
        if (k.sKey.isPressed || k.downArrowKey.isPressed) y -= 1;
        input = new Vector2(x, y).normalized;
    }

    void FixedUpdate()
    {
        Vector3 p = rb.position + new Vector3(input.x, input.y, 0) * speed * Time.fixedDeltaTime;
        p.x = Mathf.Clamp(p.x, -limitX, limitX);
        p.y = Mathf.Clamp(p.y, -limitY, limitY);
        rb.MovePosition(p);
    }
}