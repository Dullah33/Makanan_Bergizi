using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Mendukung interaksi drag-and-drop dan tap-to-add kartu makanan dari FoodSelectionScrollView ke PlateDropArea.
/// Tetap meneruskan scroll horizontal ke ScrollRect induk saat pengguna menggeser daftar makanan.
/// </summary>
public class DragDropFood : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    [SerializeField] private FoodData foodData;
    [SerializeField] private PlateManager plateManager;
    [SerializeField] private RectTransform plateDropAreaRect;

    private Canvas rootCanvas;
    private ScrollRect parentScrollRect;
    private GameObject dragGhost;
    private RectTransform dragGhostRect;
    private bool isDraggingFood;
    private bool routingToScrollRect;
    private bool droppedOnZone;

    public FoodData FoodData => foodData;

    private void Awake()
    {
        rootCanvas = GetComponentInParent<Canvas>()?.rootCanvas;
        parentScrollRect = GetComponentInParent<ScrollRect>();
    }

    public void Configure(FoodData data, PlateManager manager, RectTransform dropArea)
    {
        foodData = data;
        plateManager = manager;
        plateDropAreaRect = dropArea;
    }

    public void MarkDroppedOnZone()
    {
        droppedOnZone = true;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isDraggingFood || routingToScrollRect || eventData.dragging)
            return;

        if (plateManager != null && foodData != null)
            plateManager.AddFood(foodData, 1);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        droppedOnZone = false;
        isDraggingFood = false;
        routingToScrollRect = false;

        // Jika scroll horizontal aktif dan gerakan awal dominan horizontal, teruskan ke ScrollRect
        if (parentScrollRect != null && parentScrollRect.horizontal &&
            Mathf.Abs(eventData.delta.x) > Mathf.Abs(eventData.delta.y) * 1.15f)
        {
            routingToScrollRect = true;
            parentScrollRect.OnBeginDrag(eventData);
            return;
        }

        isDraggingFood = true;
        CreateDragGhost(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (routingToScrollRect && parentScrollRect != null)
        {
            parentScrollRect.OnDrag(eventData);
            return;
        }

        if (!isDraggingFood || dragGhostRect == null || rootCanvas == null) return;

        RectTransform canvasRect = rootCanvas.GetComponent<RectTransform>();
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, eventData.position, eventData.pressEventCamera, out Vector2 localPos))
        {
            dragGhostRect.anchoredPosition = localPos;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (routingToScrollRect && parentScrollRect != null)
        {
            parentScrollRect.OnEndDrag(eventData);
            routingToScrollRect = false;
            return;
        }

        if (!isDraggingFood) return;
        isDraggingFood = false;

        DestroyDragGhost();

        if (!droppedOnZone && plateDropAreaRect != null && plateManager != null && foodData != null)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(
                plateDropAreaRect, eventData.position, eventData.pressEventCamera))
            {
                plateManager.AddFood(foodData, 1);
            }
        }
    }

    private void CreateDragGhost(PointerEventData eventData)
    {
        if (rootCanvas == null) rootCanvas = GetComponentInParent<Canvas>()?.rootCanvas;
        if (rootCanvas == null) return;

        dragGhost = new GameObject("DragGhost", typeof(RectTransform), typeof(CanvasGroup), typeof(UnityEngine.UI.Image));
        dragGhost.transform.SetParent(rootCanvas.transform, false);
        dragGhost.transform.SetAsLastSibling();

        dragGhostRect = dragGhost.GetComponent<RectTransform>();
        dragGhostRect.sizeDelta = new Vector2(140f, 140f);

        CanvasGroup cg = dragGhost.GetComponent<CanvasGroup>();
        cg.blocksRaycasts = false;
        cg.alpha = 0.9f;

        UnityEngine.UI.Image ghostImg = dragGhost.GetComponent<UnityEngine.UI.Image>();
        ghostImg.raycastTarget = false;
        if (foodData != null && foodData.foodIcon != null)
        {
            ghostImg.sprite = foodData.foodIcon;
            ghostImg.preserveAspect = true;
        }
        else
        {
            ghostImg.color = new Color(0.18f, 0.65f, 0.35f, 0.85f);
        }

        RectTransform canvasRect = rootCanvas.GetComponent<RectTransform>();
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, eventData.position, eventData.pressEventCamera, out Vector2 localPos))
        {
            dragGhostRect.anchoredPosition = localPos;
        }
    }

    private void DestroyDragGhost()
    {
        if (dragGhost != null)
        {
            Destroy(dragGhost);
            dragGhost = null;
            dragGhostRect = null;
        }
    }

    private void OnDisable()
    {
        DestroyDragGhost();
        isDraggingFood = false;
        routingToScrollRect = false;
    }
}
