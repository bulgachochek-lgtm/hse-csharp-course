using UnityEngine;

namespace Objects
{
    public class Task1_FinishZone : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                Debug.Log("Level complete!");
                Destroy(other.gameObject);
            }
        }
    }
}