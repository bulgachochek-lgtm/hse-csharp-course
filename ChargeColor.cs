using UnityEngine;

public class ChargeColor : MonoBehaviour
{
    public Renderer indicator;
    public int charge = 0;

    void Start()
    {
        while (charge < 100)
        {
            charge += 25;

            Color c;
            if (charge < 50)
            {
                c = Color.red;
            }
            else if (charge < 100)
            {
                c = Color.yellow;
            }
            else
            {
                c = Color.green;
            }

            indicator.material.color = c;
            Debug.Log("Charge: " + charge + "%");
        }
    }
}