
using UnityEngine;
using System.Collections;

public class MainMenuController : MonoBehaviour
{
    [Header("Menu Panels")]
    [SerializeField] private CanvasGroup homePanel;
    [SerializeField] private CanvasGroup puzzleSelectionPanel;

    [Header("Transition Settings")]
    [SerializeField] private float fadeDuration = 0.5f;

    private Coroutine activeTransition;

    private void Start()
    {
        if (homePanel == null || puzzleSelectionPanel == null)
        {
            Debug.LogError("Menu panels are not assigned.");
            enabled = false;
            return;
        }

        SetPanelState(homePanel, true);
        SetPanelState(puzzleSelectionPanel, false);
    }

    private void SetPanelState(CanvasGroup panel, bool visible)
    {
        panel.alpha = visible ? 1f : 0f;
        panel.interactable = visible;
        panel.blocksRaycasts = visible;
    }

    public void OpenPuzzleSelection()
    {
        ChangePanel(homePanel, puzzleSelectionPanel);
    }

    public void ReturnToHome()
    {
        ChangePanel(puzzleSelectionPanel, homePanel);
    }

    private void ChangePanel(CanvasGroup current, CanvasGroup next)
    {
        if (activeTransition != null)
            StopCoroutine(activeTransition);

        activeTransition = StartCoroutine(
            FadeBetweenPanels(current, next)
        );
    }

    private IEnumerator FadeBetweenPanels(
        CanvasGroup current,
        CanvasGroup next)
    {
        current.interactable = false;
        current.blocksRaycasts = false;

        next.interactable = false;
        next.blocksRaycasts = false;

        float elapsed = 0f;
        float currentStart = current.alpha;
        float nextStart = next.alpha;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / Mathf.Max(fadeDuration, 0.01f)
            );

            current.alpha = Mathf.Lerp(currentStart, 0f, progress);
            next.alpha = Mathf.Lerp(nextStart, 1f, progress);

            yield return null;
        }

        SetPanelState(current, false);
        SetPanelState(next, true);

        activeTransition = null;
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game button pressed.");
        Application.Quit();
    }
}

