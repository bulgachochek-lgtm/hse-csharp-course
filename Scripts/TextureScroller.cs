using UnityEngine;

public class TextureScroller : MonoBehaviour
{
    public float speed = 2f;
    public Vector2 direction = new Vector2(0, -1);  // куда едет текстура
    Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        rend.material.mainTextureOffset = direction * (Time.time * speed);
    }
}