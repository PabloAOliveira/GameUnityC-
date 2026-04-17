using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float speed = 3f;
    public float detectionRange = 5f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (player != null && collision.gameObject == player.gameObject)
        {
            GameOver();
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (player != null && collider.gameObject == player.gameObject)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        Time.timeScale = 0f;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}