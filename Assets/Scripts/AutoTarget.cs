using UnityEngine;

public class AutoTarget : MonoBehaviour
{
    [SerializeField] Projectile projectilePrefab;
    [SerializeField] float cooldown = 0.5f;

    float nextShot;

    void Update()
    {
        if (Time.time < nextShot) return;

        GameObject nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (!enemy.TryGetComponent(out Health health) || health.IsDead) continue;

            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance < nearestDistance)
            {
                nearest = enemy;
                nearestDistance = distance;
            }
        }

        if (nearest == null) return;

        Vector2 direction = nearest.transform.position - transform.position;
        Projectile projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        projectile.Launch(direction);
        nextShot = Time.time + cooldown;
    }
}