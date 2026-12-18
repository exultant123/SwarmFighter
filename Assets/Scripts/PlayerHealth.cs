using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] public GameObject damageNumberPrefab;
    [SerializeField] int maxHealth = 100;
    [SerializeField] Slider healthBar;

    int health;

    public bool IsDead => health <= 0;

    void Start()
    {
        health = maxHealth;
        if (healthBar != null) healthBar.maxValue = maxHealth;
        UpdateBar();
    }

    public void TakeDamage(int amount)
    {
        if (IsDead) return;

        int damage = amount;

        GameObject go = Instantiate(damageNumberPrefab);
        GameObject damageCanvas = GameObject.Find("DamageCanvas");
        go.transform.SetParent(damageCanvas.transform, false); 
        go.transform.position = transform.position + Vector3.up * 0.5f; 

        go.GetComponent<DamageNumber>().Setup(damage,new Color(1f, 0.2f, 0.15f));

        SetHealth(health - amount);
    }

    public void Heal(int amount)
    {
        if (IsDead) return;

        SetHealth(health + amount);
    }

    public void AddMaxHealth(int amount)
    {
        if (IsDead || amount <= 0) return;

        maxHealth += amount;
        if (healthBar != null) healthBar.maxValue = maxHealth;
        SetHealth(health + amount);
    }

    void SetHealth(int value)
    {
        health = Mathf.Clamp(value, 0, maxHealth);
        UpdateBar();
    }

    void UpdateBar()
    {
        if (healthBar != null) healthBar.value = health;
    }

    [ContextMenu("Take 10 damage")]
    void TestDamage() => TakeDamage(10);
}