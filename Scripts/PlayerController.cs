using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float laneDistance = 2f;  // расстояние между полосами
    public float sideSpeed = 15f;    // как быстро перестраиваемся
    public float jumpForce = 15f;     // сила прыжка

    int lane = 1;                    // 0 = левая, 1 = центр, 2 = правая
    bool grounded;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // 1. выбираем полосу
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            lane = Mathf.Max(0, lane - 1);
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            lane = Mathf.Min(2, lane + 1);

        // 2. прыжок, только если стоим на полу
        if (Input.GetKeyDown(KeyCode.Space) && grounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            grounded = false;
        }

        // 3. плавно едем к выбранной полосе
        float targetX = (lane - 1) * laneDistance;
        Vector3 pos = transform.position;
        pos.x = Mathf.MoveTowards(pos.x, targetX, sideSpeed * Time.deltaTime);
        transform.position = pos;
    }

    // Физическое столкновение: пол и препятствия
    void OnCollisionEnter(Collision c)
    {
        if (c.gameObject.CompareTag("Floor"))
            grounded = true;

        if (c.gameObject.CompareTag("Obstacle"))
            GameManager.Instance.GameOver();
    }

    // Триггер: монетки (сквозь них проходим, но они сообщают о касании)
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            GameManager.Instance.AddScore(1);
            Destroy(other.gameObject);
        }
    }
}