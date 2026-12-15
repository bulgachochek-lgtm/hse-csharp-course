using UnityEngine;

namespace Methods
{
    public class Task6_Highlight : MonoBehaviour
    {
        public GameObject[] markers;

        void Start()
        {
            foreach (GameObject obj in markers)
            {
                Highlight(obj);
            }

            if (markers.Length > 0)
            {
                Highlight(markers[0], Color.yellow);
            }
        }

        void Highlight(GameObject obj)
        {
            obj.GetComponent<Renderer>().material.color = Color.green;
        }

        void Highlight(GameObject obj, Color color)
        {
            obj.GetComponent<Renderer>().material.color = color;
        }
    }
}