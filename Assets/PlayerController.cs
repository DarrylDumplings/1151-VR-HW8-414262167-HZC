using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; // 用到 LoadScene() 時必須加上這行！

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    float jumpForce = 560.0f;
    float walkForce = 10.0f;
    float maxWalkSpeed = 5.0f;
    Vector3 originalScale;
    ContactFilter2D groundFilter;

    void Start()
    {
        Application.targetFrameRate = 60;
        this.rigid2D = GetComponent<Rigidbody2D>();
        originalScale = transform.localScale;

        groundFilter = new ContactFilter2D();
        groundFilter.useTriggers = false;
        groundFilter.SetNormalAngle(45f, 135f);
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // 跳躍（只有站在地面上才能跳）
        bool isGrounded = this.rigid2D.IsTouching(groundFilter);
        if (kb.spaceKey.wasPressedThisFrame && isGrounded)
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
            transform.localScale = new Vector3(
                Mathf.Abs(originalScale.x) * key,
                originalScale.y,
                originalScale.z);
        }
    }

    // 抵達終點
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Goal")) return;
        Debug.Log("終點");
        SceneManager.LoadScene("ClearScene");
    }
}