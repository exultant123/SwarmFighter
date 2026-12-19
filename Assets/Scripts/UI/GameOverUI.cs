using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] PlayerHealth player;
    [SerializeField] WaveManager waves;
    [SerializeField] CanvasGroup panel;
    [SerializeField] TMP_Text waveText;
    [SerializeField] Button retryButton;
    [SerializeField] Button quitButton;
    [SerializeField] string menuScene = "MainMenu";
    [SerializeField] float delay = 0.6f;
    [SerializeField] float fadeDuration = 0.4f;

    bool shown;

    void Awake()
    {
        if (retryButton != null) retryButton.onClick.AddListener(Retry);
        if (quitButton != null) quitButton.onClick.AddListener(Quit);
        if (panel != null) panel.gameObject.SetActive(false);
    }

    void Update()
    {
        if (shown || player == null || !player.IsDead) return;

        shown = true;
        StartCoroutine(Show());
    }

    void OnDestroy() => Time.timeScale = 1f;

    IEnumerator Show()
    {
        player.gameObject.SetActive(false);
        if (waveText != null && waves != null) waveText.text = $"You reached wave {waves.Wave}";

        yield return new WaitForSecondsRealtime(delay);
        Time.timeScale = 0f;
        if (panel == null) yield break;

        panel.gameObject.SetActive(true);
        panel.interactable = false;

        for (float t = 0f; t < fadeDuration; t += Time.unscaledDeltaTime)
        {
            panel.alpha = t / fadeDuration;
            yield return null;
        }

        panel.alpha = 1f;
        panel.interactable = true;
    }

    void Retry() => Load(SceneManager.GetActiveScene().name);
    void Quit() => Load(menuScene);

    void Load(string scene)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }
}
