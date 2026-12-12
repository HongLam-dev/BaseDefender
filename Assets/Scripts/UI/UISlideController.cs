using UnityEngine;
using System.Collections;

public class UISlideController : MonoBehaviour
{
    [SerializeField] private RectTransform target;
    [SerializeField] private Vector2 hiddenPosition;
    [SerializeField] private Vector2 shownPosition;
    [SerializeField] private float duration = 0.3f;

    private Coroutine slideCoroutine;
    private bool isVisible;

    public void Toggle()
    {
        if (isVisible)
            Hide();
        else
            Show();
    }

    public void Show()
    {
        isVisible = true;
        StartSlide(shownPosition);
    }

    public void Hide()
    {
        isVisible = false;
        StartSlide(hiddenPosition);
    }

    private void StartSlide(Vector2 destination)
    {
        if (slideCoroutine != null)
            StopCoroutine(slideCoroutine);

        slideCoroutine = StartCoroutine(Slide(destination));
    }

    private IEnumerator Slide(Vector2 destination)
    {
        Vector2 start = target.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            t = Mathf.SmoothStep(0f, 1f, t);

            target.anchoredPosition = Vector2.Lerp(start, destination, t);

            yield return null;
        }

        target.anchoredPosition = destination;
        slideCoroutine = null;
    }
}