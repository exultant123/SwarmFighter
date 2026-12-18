using UnityEngine;
using TMPro;

public class DamageNumber : MonoBehaviour
{
    public float floatSpeed = 2f;
    public float lifetime = 1f;
    private TextMeshProUGUI textMesh;
    private float timer;

    void Awake()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
    }

    public void Setup(int damage, Color color)
    {
        textMesh.text = "-" + damage.ToString();
        timer = lifetime;
        Color c = color;
        c.a = 1f;
        textMesh.color = c;
    }

    void Update()
    {
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;
        
        timer -= Time.deltaTime;
        float alpha = Mathf.Clamp01(timer / lifetime+100f);
        Color c = textMesh.color;
        c.a = alpha;
        textMesh.color = c;

        if (timer <= 0f)
        {
            Destroy(gameObject); 
        }
    }
}