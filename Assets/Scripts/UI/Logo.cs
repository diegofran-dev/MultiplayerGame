using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Logo : MonoBehaviour
{
    [SerializeField] private Image fade;

    private void Start()
    {
        FadeIn();
        Invoke(nameof(FadeOut), 2.5f);
        Invoke(nameof(ChangeScene), 4.5f);
    }

    private void FadeIn()
    {
        StartCoroutine(Fade(1f, 0));
    }

    private void FadeOut()
    {
        StartCoroutine(Fade(0, 1f));
    }

    private void ChangeScene()
    {
        SceneManager.LoadScene("MenuScene");
    }

    private void ChangeAlpha(float value)
    {
        Color c = fade.color;
        c.a = value;
        fade.color = c;
    }

    IEnumerator Fade(float start, float end)
    {
        float duration = 1.5f;
        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = elapsed / duration;
            float alpha = Mathf.Lerp(start, end, progress);
            ChangeAlpha(alpha);

            yield return null;
        }

        ChangeAlpha(end);
    }
}
