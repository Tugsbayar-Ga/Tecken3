using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform player;
    public float speed = 3f;
    public float hp = 100f;

    void Update()
    {
        if (player == null) return;

        // Move to player
        transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        // Spell hit
        if (other.CompareTag("Spell"))
        {
            hp -= 34f;
            Destroy(other.gameObject); // Destroy spell

            // Enemy dies
            if (hp <= 0f)
                Destroy(gameObject);
        }
    }
}