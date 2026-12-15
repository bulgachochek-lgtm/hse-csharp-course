using UnityEngine;

namespace Objects
{
    public class Task3_HUD : MonoBehaviour
    {
        void Start()
        {
            GameManager.Instance.OnScoreChanged += UpdateScore;
        }

        void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnScoreChanged -= UpdateScore;
            }
        }

        void UpdateScore(int score)
        {
            Debug.Log("Score: " + score);
        }
    }
}