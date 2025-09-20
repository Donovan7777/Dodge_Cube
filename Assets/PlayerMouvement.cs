using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        // Instant input, no smoothing
        float move = Input.GetAxisRaw("Horizontal");

        // Only move if key pressed (-1 left, 1 right, 0 when no input)
        Vector3 movement = new Vector3(move, 0f, 0f);
        transform.Translate(movement * speed * Time.deltaTime);
    }
}
