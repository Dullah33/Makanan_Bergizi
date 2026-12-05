using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlateFoodEntry
{
    public FoodData food;
    public int portionCount;

    public PlateFoodEntry(FoodData data, int count = 1)
    {
        food = data;
        portionCount = Mathf.Max(1, count);
    }
}

/// <summary>
/// Mengelola daftar bahan makanan yang disusun di atas piring, penambahan porsi, pengurangan, dan penghapusan.
/// </summary>
public class PlateManager : MonoBehaviour
{
    [Header("Visual Piring (Opsional)")]
    [SerializeField] private Transform plate3DPreviewRoot;

    private readonly List<PlateFoodEntry> selectedFoods = new List<PlateFoodEntry>();
    private readonly Dictionary<FoodData, GameObject> spawnedPlateVisuals = new Dictionary<FoodData, GameObject>();

    public event Action OnPlateUpdated;

    public void AddFood(FoodData food, int count = 1)
    {
        if (food == null || count <= 0) return;

        PlateFoodEntry existing = selectedFoods.Find(item => item.food == food);
        if (existing != null)
        {
            existing.portionCount += count;
        }
        else
        {
            selectedFoods.Add(new PlateFoodEntry(food, count));
            SpawnPlateVisualIfConfigured(food, selectedFoods.Count - 1);
        }

        if (AudioNarrationManager.HasInstance)
            AudioNarrationManager.Instance.PlayDropSFX();

        OnPlateUpdated?.Invoke();
    }

    public void UpdatePortion(FoodData food, int delta)
    {
        if (food == null) return;

        PlateFoodEntry existing = selectedFoods.Find(item => item.food == food);
        if (existing == null) return;

        existing.portionCount += delta;
        if (existing.portionCount <= 0)
        {
            selectedFoods.Remove(existing);
            DestroyPlateVisual(food);
        }

        if (AudioNarrationManager.HasInstance)
            AudioNarrationManager.Instance.PlayClickSFX();

        OnPlateUpdated?.Invoke();
    }

    public void RemoveFood(FoodData food)
    {
        if (food == null) return;

        int removed = selectedFoods.RemoveAll(item => item.food == food);
        if (removed > 0)
        {
            DestroyPlateVisual(food);
            if (AudioNarrationManager.HasInstance)
                AudioNarrationManager.Instance.PlayClickSFX();
            OnPlateUpdated?.Invoke();
        }
    }

    public List<PlateFoodEntry> GetSelectedFoodItems() => selectedFoods;

    public int GetTotalPortionCount()
    {
        int total = 0;
        for (int i = 0; i < selectedFoods.Count; i++)
            total += selectedFoods[i].portionCount;
        return total;
    }

    public int GetDistinctCategoryCount()
    {
        HashSet<FoodCategory> groups = new HashSet<FoodCategory>();
        for (int i = 0; i < selectedFoods.Count; i++)
        {
            if (selectedFoods[i].food != null)
                groups.Add(selectedFoods[i].food.foodCategory);
        }
        return groups.Count;
    }

    public float GetTotalCalories()
    {
        float total = 0f;
        for (int i = 0; i < selectedFoods.Count; i++)
        {
            if (selectedFoods[i].food != null)
                total += selectedFoods[i].food.calories * selectedFoods[i].portionCount;
        }
        return total;
    }

    public void ClearPlate()
    {
        selectedFoods.Clear();
        foreach (var kvp in spawnedPlateVisuals)
        {
            if (kvp.Value != null)
                Destroy(kvp.Value);
        }
        spawnedPlateVisuals.Clear();
        OnPlateUpdated?.Invoke();
    }

    private void SpawnPlateVisualIfConfigured(FoodData food, int slotIndex)
    {
        if (plate3DPreviewRoot == null || food.foodPrefab == null) return;
        if (spawnedPlateVisuals.ContainsKey(food)) return;

        GameObject visual = Instantiate(food.foodPrefab, plate3DPreviewRoot);
        float angle = (slotIndex % 8) * 45f * Mathf.Deg2Rad;
        float radius = 0.08f;
        visual.transform.localPosition = new Vector3(Mathf.Cos(angle) * radius, 0.01f, Mathf.Sin(angle) * radius);
        visual.transform.localScale = Vector3.one * 0.75f;
        spawnedPlateVisuals[food] = visual;
    }

    private void DestroyPlateVisual(FoodData food)
    {
        if (spawnedPlateVisuals.TryGetValue(food, out GameObject visual))
        {
            if (visual != null) Destroy(visual);
            spawnedPlateVisuals.Remove(food);
        }
    }
}
