using UnityEngine;

namespace Prefab
{
    public class Task3_FallingCoins : MonoBehaviour
    {
        public GameObject coinPrefab;

        void Start()
        {
            for (int i = 0; i < 5; i++)
            {
                Vector3 pos = new Vector3(i * 1.5f - 3f, 5f, 0f);
                Instantiate(coinPrefab, pos, Quaternion.identity);
            }

            Debug.Log("Created: 5");
        }
    }
}