using UnityEngine;

public class Mover : MonoBehaviour
{
    public float speed = 8f;

    void Update()
    {
        // едем навстречу игроку (к меньшему Z)
        transform.Translate(0, 0, -speed * Time.deltaTime, Space.World);

        // проехали мимо игрока, удаляем
        if (transform.position.z < -10f)
            Destroy(gameObject);
    }
}