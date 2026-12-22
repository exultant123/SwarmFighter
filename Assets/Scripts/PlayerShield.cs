using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    [SerializeField] CircleCollider2D shieldCollider;
    [SerializeField] GameObject shieldCircle;
    [SerializeField] int damage = 1;

    public bool IsActive { get; private set; } 

    void Awake() => SetActive(false);   

    public void Activate()
    {
        if (IsActive) return;
        SetActive(true);
    }

    void SetActive(bool on)
    {
        IsActive = on;
        shieldCollider.enabled = on;
        shieldCircle.SetActive(on);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsActive) return;

        Health enemy = other.GetComponentInParent<Health>();
        if (enemy == null) return;

        enemy.TakeDamage(damage);

  
    }
}