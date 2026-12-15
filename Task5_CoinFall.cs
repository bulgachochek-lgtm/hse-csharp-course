using UnityEngine;

namespace Prefab
{
    public class Task5_CoinFall : MonoBehaviour
    {
        void FixedUpdate()
        {
            if (transform.position.y < -2f)
            {
                Debug.Log(gameObject.name + " fell and was destroyed");
                Destroy(gameObject);
            }
        }
    }
}