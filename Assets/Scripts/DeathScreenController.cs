using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreenController : MonoBehaviour
{
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] PlayerController playerController;
    [SerializeField] GameObject deathPanel;

    bool shown;

    void Update()
    {
        if (shown || playerHealth==null || !playerHealth.IsDead)
        {
            return;
        }

        shown = true;

        if (playerController!= null)
        {
            Rigidbody2D rb = playerController.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.linearVelocity = Vector2.zero;

            playerController.enabled = false;
        }

        deathPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}