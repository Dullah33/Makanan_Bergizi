using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Menangani penerimaan drop kartu makanan pada area PlateDropArea.
/// </summary>
public class PlateDropZone : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private PlateManager plateManager;
    [SerializeField] private UnityEngine.UI.Image highlightTarget;

    private Color baseColor = Color.white;
    private bool initializedColor;

    private void Awake()
    {
        if (highlightTarget == null)
            highlightTarget = GetComponent<UnityEngine.UI.Image>();

        if (highlightTarget != null)
        {
            baseColor = highlightTarget.color;
            initializedColor = true;
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        ResetHighlight();
        if (eventData == null || eventData.pointerDrag == null) return;

        DragDropFood dragged = eventData.pointerDrag.GetComponent<DragDropFood>();
        if (dragged != null && dragged.FoodData != null && plateManager != null)
        {
            dragged.MarkDroppedOnZone();
            plateManager.AddFood(dragged.FoodData, 1);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (eventData != null && eventData.dragging && highlightTarget != null && initializedColor)
        {
            highlightTarget.color = Color.Lerp(baseColor, new Color(0.55f, 0.90f, 0.65f, 1f), 0.35f);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ResetHighlight();
    }

    private void ResetHighlight()
    {
        if (highlightTarget != null && initializedColor)
            highlightTarget.color = baseColor;
    }

    public void SetPlateManager(PlateManager manager)
    {
        plateManager = manager;
    }
}
