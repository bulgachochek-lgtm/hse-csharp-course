using UnityEngine;

namespace Methods
{
    public class Task2_ChargeColor : MonoBehaviour
    {
        public Renderer indicator;

        void Start()
        {
            int percent = 75;
            Color color = GetChargeColor(percent);

            indicator.material.color = color;
            Debug.Log("Charge: " + percent + "%");
        }

        Color GetChargeColor(int percent)
        {
            if (percent < 50)
            {
                return Color.red;
            }
            else if (percent < 100)
            {
                return Color.yellow;
            }
            else
            {
                return Color.green;
            }
        }
    }
}