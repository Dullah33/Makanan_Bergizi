using UnityEngine;
using TMPro;

/// <summary>
/// Mengontrol tampilan satu kartu bahan makanan pada FoodSelectionScrollView.
/// </summary>
public class FoodItemUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private UnityEngine.UI.Image iconImage;
    [SerializeField] private UnityEngine.UI.Image categoryBadgeImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text servingText;
    [SerializeField] private TMP_Text caloriesText;
    [SerializeField] private TMP_Text categoryText;
    [SerializeField] private UnityEngine.UI.Button quickAddButton;
    [SerializeField] private DragDropFood dragDropFood;

    private FoodData foodData;
    private PlateManager plateManager;

    public FoodData FoodData => foodData;

    public void Bind(FoodData data, PlateManager manager, RectTransform plateDropArea)
    {
        foodData = data;
        plateManager = manager;

        if (data == null) return;

        if (iconImage != null)
        {
            iconImage.sprite = data.foodIcon;
            iconImage.preserveAspect = true;
        }

        if (nameText != null) nameText.text = data.foodName;
        if (servingText != null) servingText.text = data.servingDescription;
        if (caloriesText != null) caloriesText.text = $"{data.calories:F0} kkal";
        if (categoryText != null) categoryText.text = GetCategoryLabel(data.foodCategory);
        if (categoryBadgeImage != null) categoryBadgeImage.color = GetCategoryColor(data.foodCategory);

        if (dragDropFood == null)
            dragDropFood = GetComponent<DragDropFood>();
        if (dragDropFood != null)
            dragDropFood.Configure(data, manager, plateDropArea);

        if (quickAddButton != null)
        {
            quickAddButton.onClick.RemoveAllListeners();
            quickAddButton.onClick.AddListener(OnClickQuickAdd);
        }
    }

    private void OnClickQuickAdd()
    {
        if (plateManager != null && foodData != null)
            plateManager.AddFood(foodData, 1);
    }

    public static string GetCategoryLabel(FoodCategory cat)
    {
        switch (cat)
        {
            case FoodCategory.Karbohidrat: return "Karbo";
            case FoodCategory.Protein: return "Protein";
            case FoodCategory.Sayuran: return "Sayur";
            case FoodCategory.Buah: return "Buah";
            default: return cat.ToString();
        }
    }

    public static Color GetCategoryColor(FoodCategory cat)
    {
        switch (cat)
        {
            case FoodCategory.Karbohidrat: return new Color(0.85f, 0.56f, 0.14f, 1f);
            case FoodCategory.Protein: return new Color(0.80f, 0.28f, 0.24f, 1f);
            case FoodCategory.Sayuran: return new Color(0.16f, 0.62f, 0.30f, 1f);
            case FoodCategory.Buah: return new Color(0.18f, 0.55f, 0.78f, 1f);
            default: return Color.gray;
        }
    }
}
