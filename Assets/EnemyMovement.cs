using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 4f;

    void Update()
    {
        // Always move straight down
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        // Destroy if it goes off the bottom of the screen
        if (transform.position.y < -Camera.main.orthographicSize - 1f)
        {
            Destroy(gameObject);
        }
    }
}
