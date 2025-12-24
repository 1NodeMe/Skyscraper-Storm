using UnityEngine;
using DG.Tweening;

public class UIShowHideTweener : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private RectTransform target;      // Панель
    [SerializeField] private CanvasGroup canvasGroup;   // Для альфы

    [Header("Tween Settings")]
    [SerializeField] private float duration = 0.35f;
    [SerializeField] private float moveOffset = 60f;    // Насколько вниз уходит при скрытии
    [SerializeField] private Ease showEase = Ease.OutCubic;
    [SerializeField] private Ease hideEase = Ease.InCubic;
    [SerializeField] private bool ignoreTimeScale = true;

    private Vector2 basePos;
    private Tween currentMove;
    private Tween currentFade;
    private bool isShown = false;

    void Awake()
    {
        if (target == null) target = (RectTransform)transform;
        if (canvasGroup == null) canvasGroup = target.GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = target.gameObject.AddComponent<CanvasGroup>();

        basePos = target.anchoredPosition;
        // Начальное состояние — скрыто (если нужно)
        canvasGroup.alpha = 0f;
        target.anchoredPosition = basePos - new Vector2(0, moveOffset);
        target.gameObject.SetActive(false);
    }

    public void Show()
    {
        if (isShown) return;
        isShown = true;

        KillTweens();
        target.gameObject.SetActive(true);

        // Старт из нижней позиции и нулевой альфы
        target.anchoredPosition = basePos - new Vector2(0, moveOffset);
        canvasGroup.alpha = 0f;

        currentMove = target.DOAnchorPos(basePos, duration)
            .SetEase(showEase)
            .SetUpdate(ignoreTimeScale);

        currentFade = canvasGroup.DOFade(1f, duration * 0.9f)
            .SetEase(Ease.Linear)
            .SetUpdate(ignoreTimeScale);
    }

    public void Hide()
    {
        HideEvent();
    }
    public void HideEvent(System.Action onComplete = null)
    {
        if (!isShown) return;
        isShown = false;

        KillTweens();

        currentMove = target.DOAnchorPos(basePos - new Vector2(0, moveOffset), duration)
            .SetEase(hideEase)
            .SetUpdate(ignoreTimeScale);

        currentFade = canvasGroup.DOFade(0f, duration * 0.8f)
            .SetEase(Ease.Linear)
            .SetUpdate(ignoreTimeScale)
            .OnComplete(() =>
            {
                target.gameObject.SetActive(false);
                onComplete?.Invoke();
            });
    }

    private void KillTweens()
    {
        currentMove?.Kill();
        currentFade?.Kill();
    }

    // Быстрый переключатель
    public void Toggle()
    {
        if (isShown) HideEvent();
        else Show();
    }
}
