using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(CanvasGroup))]
public class WorldLabel : MonoBehaviour
{
    public Transform target;
    public RectTransform uiText;
    public Vector3 offset;
    [SerializeField] private float transitionSpeed = 20;
    private CanvasGroup _canvasGroup;

    void Start()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    void Update()
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(target.position + offset);
        uiText.position = screenPos;
    }

    public void Show()
    {
        _canvasGroup.alpha = Mathf.Lerp(_canvasGroup.alpha, 1, transitionSpeed * Time.deltaTime);
    }

    public void Hide()
    {
        _canvasGroup.alpha = Mathf.Lerp(_canvasGroup.alpha, 0, transitionSpeed * Time.deltaTime);
    }
}
