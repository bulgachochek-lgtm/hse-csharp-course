using UnityEngine;

namespace Objects
{
    public class Task4_Spawner : MonoBehaviour
    {
        public GameObject bonusPrefab;

        Coroutine spawnRoutine;

        void Start()
        {
            spawnRoutine = StartCoroutine(SpawnWave());
            StartCoroutine(StopAfter());
        }

        System.Collections.IEnumerator SpawnWave()
        {
            while (true)
            {
                Vector3 pos = new Vector3(
                    Random.Range(-5f, 5f),
                    0.5f,
                    Random.Range(-5f, 5f));

                Instantiate(bonusPrefab, pos, Quaternion.identity);
                Debug.Log("Bonus spawned at " + pos);

                yield return new WaitForSeconds(2f);
            }
        }

        System.Collections.IEnumerator StopAfter()
        {
            yield return new WaitForSeconds(10f);
            StopCoroutine(spawnRoutine);
            Debug.Log("Spawning stopped");
        }
    }
}