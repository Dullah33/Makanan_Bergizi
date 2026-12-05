using UnityEngine;

/// <summary>
/// Kategori sasaran utama aplikasi edukasi pencegahan stunting.
/// </summary>
public enum UserMainCategory
{
    IbuHamil,
    Balita
}

/// <summary>
/// Menyimpan rentang target kecukupan gizi untuk 1 kali makan utama berdasarkan sub-profil sasaran.
/// Mengacu pada Pedoman PMBA Kemenkes RI dan AKG Permenkes No. 28 Tahun 2019.
/// </summary>
[CreateAssetMenu(fileName = "NewTargetProfile", menuName = "AR Isi Piringku/Target Profile")]
public class TargetProfileData : ScriptableObject
{
    [Header("Identitas Profil")]
    public UserMainCategory mainCategory;
    public string profileName;
    public string subCategoryLabel;
    [TextArea(1, 2)]
    public string ageOrTrimesterDescription;

    [Header("Rentang Target 1 Kali Makan Utama")]
    [Tooltip("Target minimum energi (kkal)")]
    public float minCalories;
    [Tooltip("Target maksimum energi (kkal)")]
    public float maxCalories;

    [Tooltip("Target minimum protein (gram)")]
    public float minProtein;
    [Tooltip("Batas atas wajar protein sekali makan (gram)")]
    public float maxProtein;

    [Tooltip("Target minimum zat besi (mg)")]
    public float minIron;
    [Tooltip("Batas atas wajar zat besi sekali makan (mg)")]
    public float maxIron;

    [Tooltip("Target minimum kalsium (mg)")]
    public float minCalcium;
    [Tooltip("Batas atas wajar kalsium sekali makan (mg)")]
    public float maxCalcium;

    [Tooltip("Target minimum karbohidrat (gram)")]
    public float minCarbohydrate;
    [Tooltip("Batas atas wajar karbohidrat sekali makan (gram)")]
    public float maxCarbohydrate;

    [Tooltip("Target minimum lemak (gram)")]
    public float minFat;
    [Tooltip("Batas atas wajar lemak sekali makan (gram)")]
    public float maxFat;

    [Header("Catatan Tekstur / Keamanan Pangan")]
    [TextArea(2, 4)]
    public string textureOrSafetyNote;
}
