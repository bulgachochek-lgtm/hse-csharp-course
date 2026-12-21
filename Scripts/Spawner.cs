using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] prefabs;      // сюда перетащите префабы препятствий и монетки
    public float interval = 1.2f;     // как часто создаём
    public float spawnZ = 30f;        // как далеко от игрока
    public float laneDistance = 2f;   // расстояние между полосами
    public int coinsInRow = 5;        // сколько монет в ряду
    public float coinGap = 1.5f;      // расстояние между монетами в ряду

    void Start()
    {
        InvokeRepeating("Spawn", 1f, interval);
    }

    void Spawn()
    {
        int lane = Random.Range(0, 3);                  // 0, 1 или 2
        float x = (lane - 1) * laneDistance;
        GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];
        float y = prefab.transform.position.y;          // высота берётся из префаба

        if (prefab.CompareTag("Coin"))
        {
            // ряд монет: каждая следующая чуть дальше по Z
            for (int i = 0; i < coinsInRow; i++)
            {
                Vector3 pos = new Vector3(x, y, spawnZ + i * coinGap);
                Instantiate(prefab, pos, Quaternion.identity);
            }
        }
        else
        {
            // обычное препятствие, одна штука
            Instantiate(prefab, new Vector3(x, y, spawnZ), Quaternion.identity);
        }
    }
}