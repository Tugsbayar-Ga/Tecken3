using UnityEngine;

public class SpellManager : MonoBehaviour
{
    public Transform castPoint; // CameraPos
    public GameObject spell1; // Explosion
    public GameObject spell2; // Lightning
    public GameObject spell3; // Shield
    public GameObject spell4; // Heal
    public GameObject spell5; // Teleport youtube
    public float castSpeed = 15f;
    public float teleportDistance = 10f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) CastProjectile(spell1);
        if (Input.GetKeyDown(KeyCode.Alpha2)) CastProjectile(spell2);
        if (Input.GetKeyDown(KeyCode.Alpha3)) CastSelf(spell3);
        if (Input.GetKeyDown(KeyCode.Alpha4)) CastSelf(spell4);
        if (Input.GetKeyDown(KeyCode.Alpha5)) Teleport();
    }

    void CastProjectile(GameObject spellPrefab)
    {
        if (spellPrefab == null) return;

        GameObject projectile = Instantiate(spellPrefab, castPoint.position, castPoint.rotation);

        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb != null)
            rb.linearVelocity = castPoint.forward * castSpeed;
        else
        {
            SpellProjectileMover mover = projectile.AddComponent<SpellProjectileMover>();
            mover.direction = castPoint.forward;
            mover.speed = castSpeed;
        }

        Destroy(projectile, 5f);
    }

    void CastSelf(GameObject spellPrefab)
    {
        if (spellPrefab == null) return;

        GameObject effect = Instantiate(spellPrefab, transform.position, Quaternion.identity);
        effect.transform.parent = transform;
        Destroy(effect, 3f);
    }

    void Teleport()
    {
        Vector3 flatForward = new Vector3(castPoint.forward.x, castPoint.forward.y, castPoint.forward.z).normalized;
        Vector3 teleportPos = transform.position + flatForward * teleportDistance;

        RaycastHit hit;
        if (Physics.Raycast(transform.position, flatForward, out hit, teleportDistance))
            teleportPos = hit.point - flatForward * 1f;

        if (spell5 != null)
            Destroy(Instantiate(spell5, transform.position, Quaternion.identity), 2f);

        transform.position = teleportPos;

        if (spell5 != null)
            Destroy(Instantiate(spell5, transform.position, Quaternion.identity), 2f);
    }
}