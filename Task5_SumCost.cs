using UnityEngine;

namespace Methods
{
    public class Task5_SumCost : MonoBehaviour
    {
        public int[] lodCosts = { 100, 50, 20 };

        void Start()
        {
            int sum1 = SumCost(100, 50, 20);
            Debug.Log("Sum (params): " + sum1);

            int sum2 = SumCost(lodCosts);
            Debug.Log("Sum (array): " + sum2);
        }

        int SumCost(params int[] costs)
        {
            int sum = 0;

            foreach (int cost in costs)
            {
                sum += cost;
            }

            return sum;
        }
    }
}