using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class MainMenu : MonoBehaviour
{
    [SerializeField] Button playButton;
    [SerializeField] Button quitButton;
    [SerializeField] string gameScene = "Game";
    [SerializeField] float fadeDuration = 0.5f;

    CanvasGroup group;
    bool leaving;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        group.alpha = 0f;
        if (playButton != null) playButton.onClick.AddListener(Play);
        if (quitButton != null) quitButton.onClick.AddListener(Quit);
    }

    void Start() => StartCoroutine(Fade(0f, 1f, null));

    void Play()
    {
        if (leaving) return;

        leaving = true;
        StartCoroutine(Fade(group.alpha, 0f, () => SceneManager.LoadScene(gameScene)));
    }

    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    IEnumerator Fade(float from, float to, Action done)
    {
        group.interactable = false;

        for (float t = 0f; t < fadeDuration; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(from, to, t / fadeDuration);
            yield return null;
        }

        group.alpha = to;
        group.interactable = to > 0f;
        done?.Invoke();
    }
}
