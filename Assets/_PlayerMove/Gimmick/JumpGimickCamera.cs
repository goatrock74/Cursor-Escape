using UnityEngine;

public class JumpGimmickCamera : MonoBehaviour
{
    [SerializeField] private float jump = 20f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // 1. 기존에 떨어지던 속도가 있다면 y축 속도를 0으로 초기화 (상쇄 방지)
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

                // 2. 순간적인 힘(Impulse)을 가해 점프시킴
                rb.AddForce(Vector2.up * jump, ForceMode2D.Impulse);
            }
        }
    }
}