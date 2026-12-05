using UnityEngine;

/// <summary>
/// Kelompok pangan sesuai pedoman Isi Piringku Kemenkes RI.
/// </summary>
public enum FoodCategory
{
    Karbohidrat,
    Protein,
    Sayuran,
    Buah
}

/// <summary>
/// Menyimpan data identitas, nilai gizi per 1 takaran saji, ikon UI, dan prefab 3D untuk satu bahan makanan.
/// </summary>
[CreateAssetMenu(fileName = "NewFoodData", menuName = "AR Isi Piringku/Food Data")]
public class FoodData : ScriptableObject
{
    [Header("Identitas Bahan Makanan")]
    public string foodName;
    public string servingDescription;
    public FoodCategory foodCategory;

    [Header("Kandungan Gizi per 1 Takaran Saji")]
    [Tooltip("Energi dalam kkal")]
    public float calories;
    [Tooltip("Protein dalam gram")]
    public float protein;
    [Tooltip("Zat besi dalam mg")]
    public float iron;
    [Tooltip("Kalsium dalam mg")]
    public float calcium;
    [Tooltip("Lemak dalam gram")]
    public float fat;
    [Tooltip("Karbohidrat dalam gram")]
    public float carbohydrate;

    [Header("Visual Aset")]
    public Sprite foodIcon;
    public GameObject foodPrefab;
}
