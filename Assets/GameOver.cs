using UnityEngine;

public class GameOver : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            Debug.Log("Game Over!");
            Time.timeScale = 0; // stop the game
        }
    }
}
