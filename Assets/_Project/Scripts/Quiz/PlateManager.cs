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
    [SerializeField] private float plateSurfaceY = 0.025f;
    [SerializeField] private float plateUsableRadius = 0.175f;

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
            SpawnPlateVisualIfConfigured(food);
        }

        ReflowPlateVisuals();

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

        ReflowPlateVisuals();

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
            ReflowPlateVisuals();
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

    private void SpawnPlateVisualIfConfigured(FoodData food)
    {
        if (plate3DPreviewRoot == null || food.foodPrefab == null) return;
        if (spawnedPlateVisuals.ContainsKey(food)) return;

        GameObject visual = Instantiate(food.foodPrefab, plate3DPreviewRoot);
        visual.name = $"PlateVisual_{food.foodName}";
        spawnedPlateVisuals[food] = visual;
    }

    /// <summary>
    /// Menata ulang posisi dan ukuran seluruh model 3D makanan di atas piring secara otomatis per kuadran
    /// agar setiap aset pas, rapi, tidak tumpang tindih, dan menyesuaikan jumlah item di kuadrannya.
    /// </summary>
    private void ReflowPlateVisuals()
    {
        if (plate3DPreviewRoot == null || spawnedPlateVisuals.Count == 0) return;

        FoodCategory[] categories =
        {
            FoodCategory.Karbohidrat,
            FoodCategory.Sayuran,
            FoodCategory.Protein,
            FoodCategory.Buah
        };

        for (int c = 0; c < categories.Length; c++)
        {
            FoodCategory cat = categories[c];
            List<PlateFoodEntry> catEntries = new List<PlateFoodEntry>();
            for (int i = 0; i < selectedFoods.Count; i++)
            {
                PlateFoodEntry e = selectedFoods[i];
                if (e != null && e.food != null && e.food.foodCategory == cat && spawnedPlateVisuals.ContainsKey(e.food))
                    catEntries.Add(e);
            }

            int count = catEntries.Count;
            if (count == 0) continue;

            // Ukuran target tiap model menyesuaikan jumlah item dalam 1 kuadran agar selalu muat rapi
            float targetFootprint;
            if (count == 1) targetFootprint = plateUsableRadius * 0.72f;
            else if (count == 2) targetFootprint = plateUsableRadius * 0.54f;
            else if (count == 3) targetFootprint = plateUsableRadius * 0.45f;
            else targetFootprint = plateUsableRadius * 0.38f;

            Vector2 quadCenter = GetQuadrantCenter(cat);

            for (int idx = 0; idx < count; idx++)
            {
                PlateFoodEntry entry = catEntries[idx];
                GameObject visual = spawnedPlateVisuals[entry.food];
                if (visual == null) continue;

                float portionBoost = 1f + Mathf.Min(entry.portionCount - 1, 3) * 0.06f;
                float desiredSize = targetFootprint * portionBoost;

                Vector2 slotOffset = GetSlotOffsetInQuadrant(idx, count, plateUsableRadius * 0.24f);
                Vector2 targetXZ = quadCenter + slotOffset;

                // Clamp agar tidak pernah keluar dari area dalam piring
                float maxAllowedR = plateUsableRadius - desiredSize * 0.35f;
                if (targetXZ.magnitude > maxAllowedR && maxAllowedR > 0.02f)
                    targetXZ = targetXZ.normalized * maxAllowedR;

                FitVisualToSlot(visual, new Vector3(targetXZ.x, plateSurfaceY, targetXZ.y), desiredSize, idx);
            }
        }
    }

    private Vector2 GetQuadrantCenter(FoodCategory category)
    {
        float r = plateUsableRadius * 0.50f;
        switch (category)
        {
            case FoodCategory.Karbohidrat: return new Vector2(-r, -r); // Kiri-Bawah
            case FoodCategory.Sayuran:     return new Vector2(-r,  r); // Kiri-Atas
            case FoodCategory.Protein:     return new Vector2( r, -r); // Kanan-Bawah
            case FoodCategory.Buah:
            default:                       return new Vector2( r,  r); // Kanan-Atas
        }
    }

    private static Vector2 GetSlotOffsetInQuadrant(int index, int total, float spread)
    {
        if (total <= 1) return Vector2.zero;
        if (total == 2)
            return index == 0 ? new Vector2(-spread * 0.75f, spread * 0.25f) : new Vector2(spread * 0.75f, -spread * 0.25f);

        float angle = (index / (float)total) * Mathf.PI * 2f + 0.5f;
        return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * spread;
    }

    private void FitVisualToSlot(GameObject visual, Vector3 localSlotPos, float targetMaxDim, int index)
    {
        Transform t = visual.transform;
        t.localPosition = Vector3.zero;
        t.localRotation = Quaternion.Euler(0f, (index * 30f) % 360f, 0f);
        t.localScale = Vector3.one;

        Renderer[] renderers = visual.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            t.localPosition = localSlotPos;
            return;
        }

        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            b.Encapsulate(renderers[i].bounds);

        float maxDim = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
        float scaleFactor = maxDim > 0.0001f ? (targetMaxDim / maxDim) : 1f;
        scaleFactor = Mathf.Clamp(scaleFactor, 0.15f, 3.0f);
        t.localScale = Vector3.one * scaleFactor;

        // Hitung ulang bounds setelah skalasi agar bagian bawah tepat menempel di permukaan piring
        b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            b.Encapsulate(renderers[i].bounds);

        Vector3 desiredWorldPos = plate3DPreviewRoot.TransformPoint(localSlotPos);
        Vector3 bottomCenterWorld = new Vector3(b.center.x, b.min.y, b.center.z);
        t.position += (desiredWorldPos - bottomCenterWorld);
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
