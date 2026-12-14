using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    float jumpForce = 680.0f;
    float walkForce = 8.0f;
    float maxWalkSpeed = 4.0f;

    void Start()
    {
        Application.targetFrameRate = 60;
        this.rigid2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // 跳躍
        if (kb.spaceKey.wasPressedThisFrame)
        {
            this.rigid2D.AddForce(transform.up * this.jumpForce);
        }

        // 移動
        int key = 0;
        if (kb.rightArrowKey.isPressed) key = 1;
        if (kb.leftArrowKey.isPressed) key = -1;

        // 速度
        float speedx = Mathf.Abs(this.rigid2D.linearVelocity.x);

        // 速度上限
        if (speedx < this.maxWalkSpeed)
        {
            this.rigid2D.AddForce(transform.right * key * this.walkForce);
        }

        if (key != 0)
        {
            transform.localScale = new Vector3(key, 1, 1);
        }
    }
}