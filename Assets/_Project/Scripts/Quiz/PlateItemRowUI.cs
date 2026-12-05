using UnityEngine;
using TMPro;

/// <summary>
/// Mengontrol tampilan satu baris makanan yang sudah berada di piring beserta kontrol porsi (+ / - / Hapus).
/// </summary>
public class PlateItemRowUI : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text detailText;
    [SerializeField] private TMP_Text portionText;
    [SerializeField] private UnityEngine.UI.Button increaseButton;
    [SerializeField] private UnityEngine.UI.Button decreaseButton;
    [SerializeField] private UnityEngine.UI.Button removeButton;

    private FoodData boundFood;
    private PlateManager plateManager;

    public void Bind(PlateFoodEntry entry, PlateManager manager)
    {
        if (entry == null || entry.food == null) return;

        boundFood = entry.food;
        plateManager = manager;

        if (iconImage != null)
        {
            iconImage.sprite = entry.food.foodIcon;
            iconImage.preserveAspect = true;
        }

        float subtotalCalories = entry.food.calories * entry.portionCount;
        if (nameText != null) nameText.text = entry.food.foodName;
        if (detailText != null) detailText.text = $"{entry.food.servingDescription} • {subtotalCalories:F0} kkal";
        if (portionText != null) portionText.text = $"{entry.portionCount}x";

        if (increaseButton != null)
        {
            increaseButton.onClick.RemoveAllListeners();
            increaseButton.onClick.AddListener(() =>
            {
                if (plateManager != null && boundFood != null)
                    plateManager.UpdatePortion(boundFood, 1);
            });
        }

        if (decreaseButton != null)
        {
            decreaseButton.onClick.RemoveAllListeners();
            decreaseButton.onClick.AddListener(() =>
            {
                if (plateManager != null && boundFood != null)
                    plateManager.UpdatePortion(boundFood, -1);
            });
        }

        if (removeButton != null)
        {
            removeButton.onClick.RemoveAllListeners();
            removeButton.onClick.AddListener(() =>
            {
                if (plateManager != null && boundFood != null)
                    plateManager.RemoveFood(boundFood);
            });
        }
    }
}
