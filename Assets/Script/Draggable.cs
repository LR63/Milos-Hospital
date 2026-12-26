using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class Draggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [HideInInspector] public Transform parentAfterDrag;
    [SerializeField] private float _panelPadding = 7f; // Petit padding pour éviter que l'objet dépasse du panel (à cause de l'ombre)
    private CanvasGroup _canvasGroup;
    private RectTransform _panelRectTransform;
    public int shapeID;

    void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _panelRectTransform = transform.parent.parent.GetComponent<RectTransform>(); // Récupère le panel de MiniGameDragAndDrop 
    }

    void OnDisable()
    {
        _canvasGroup.blocksRaycasts = true;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        parentAfterDrag = transform.parent;
        transform.SetAsLastSibling();
        _canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_panelRectTransform, eventData.position, eventData.pressEventCamera, out Vector2 localPoint)) return;

        RectTransform item = (RectTransform)transform;
        Rect panel = _panelRectTransform.rect;
        Vector2 size = Vector2.Scale(item.rect.size, item.localScale);
        Vector2 padding = Vector2.one * _panelPadding;
        Vector2 min = panel.min + Vector2.Scale(size, item.pivot) + padding;
        Vector2 max = panel.max - Vector2.Scale(size, Vector2.one - item.pivot) - padding;

        localPoint = Vector2.Max(min, Vector2.Min(max, localPoint));

        transform.position = _panelRectTransform.TransformPoint(localPoint);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _canvasGroup.blocksRaycasts = true;
        transform.SetParent(parentAfterDrag);
    }
}