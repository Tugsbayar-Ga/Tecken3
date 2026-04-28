using UnityEngine;

// Automatically added to projectiles that have no Rigidbody.
// You don't need to manually attach this — SpellManager does it for you.
public class SpellProjectileMover : MonoBehaviour
{
    public Vector3 direction;
    public float speed = 15f;

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }
}