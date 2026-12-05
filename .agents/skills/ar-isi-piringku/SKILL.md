---
name: unity-vuforia-ar-isi-piringku-v3
description: Blueprint arsitektur Unity 6 LTS, integrasi Vuforia Engine (ARInfoManager & ARCardInfo), manajemen 20 aset FoodData ScriptableObject, mekanik drag-and-drop multi-porsi (PlateManager), dan kalkulator evaluasi gizi (NutritionCalculator).
---

# SKILL GUIDE: IMPLEMENTASI TEKNIS AR & KUIS GIZI (UNITY 6 LTS)

Dokumen ini menjadi acuan teknis pengkodean C# dan penyusunan *Hierarchy* Unity 6 LTS berdasarkan **Rancangan Logika Sistem AR Edukasi Gizi & Kuis Piring Makanan Sehat**.

---

## 1. STRUKTUR FOLDER & MANAJEMEN ASET 3D

### 1.1 Hierarki Folder (`Assets/_Project/`)
```text
Assets/
└── _Project/
    ├── Audio/
    │   ├── Narration/           # Voice-over tiap kartu AR (.mp3 / .ogg)
    │   └── SFX/                 # Efek suara drop makanan & hasil kuis (.wav)
    ├── Data/
    │   ├── Foods/               # 20 ScriptableObject FoodData (5 per kategori)
    │   └── TargetProfiles/      # 7 ScriptableObject NutritionTargetProfileSO
    ├── Materials/               # Material dari Kenney, Itch.io, & Custom
    ├── Models/
    │   ├── Kenney_FoodKit/      # plate-dinner, corn, egg, drumstick, fish, carrot, broccoli, tomato, cabbage, banana, orange, apple, watermelon
    │   ├── LowPolyFoodPack/     # bread_loaf, fried_egg
    │   ├── FruitsAndVeg/        # potato01, papaya01
    │   └── Custom_Blender/      # nasi_mangkuk, tempe, tahu, bayam, sekat_piring
    ├── Prefabs/
    │   ├── AR_Carousels/        # Prefab grup 3D per ImageTarget
    │   └── UI/                  # FoodCardUI_Prefab, PlateItemRowUI_Prefab
    ├── Scenes/
    │   ├── 01_MainMenu.unity
    │   ├── 02_ARScan.unity
    │   └── 03_QuizScene.unity
    └── Scripts/
        ├── Core/
        ├── AR/
        └── Quiz/
```

### 1.2 Standarisasi Import Model 3D (`.fbx`)
Karena aset berasal dari 3 sumber berbeda (*Kenney*, *Itch.io*, *Blender*), lakukan normalisasi berikut saat mengimpor ke Unity:
1. Buat `Empty GameObject` pembungkus (*parent wrapper*) untuk setiap model makanan agar titik *pivot* berada tepat di bagian bawah tengah objek dan skala visualnya seragam di atas piring/kartu.
2. Pasang script `PinchZoomRotate.cs` pada *parent wrapper* tersebut agar pengguna dapat memutar dan memperbesar objek 3D saat dipindai.

---

## 2. IMPLEMENTASI SISTEM AR (`02_ARScan.unity`)

### 2.1 Struktur Hierarchy `02_ARScan`
```text
02_ARScan
├── ARCamera
├── ImageTarget_Poster
│   └── Model3D_PiringSehat (ARCardInfo)
├── ImageTarget_Karbohidrat
│   └── Carousel_Karbohidrat (ARCardInfo + ARFoodCarousel)
├── ImageTarget_Protein
│   └── Carousel_Protein (ARCardInfo + ARFoodCarousel)
├── ImageTarget_SayurBuah
│   └── Carousel_SayurBuah (ARCardInfo + ARFoodCarousel)
├── Canvas
│   ├── PanelHeader (Judul + Tombol Home)
│   ├── ScanGuideOverlay ("Arahkan kamera ke Poster / Kartu Marker")
│   └── PanelInformasi (TextJudul, TextDeskripsi, TextContohMakanan, TombolPrev/Next, TombolAudio)
└── ARInfoManager
```

### 2.2 `ARInfoManager.cs` & `ARCardInfo.cs`
Mengatur pembaruan panel informasi secara dinamis berdasarkan kartu yang sedang dilacak oleh Vuforia `ObserverBehaviour`.

```csharp
using UnityEngine;
using TMPro;

public class ARInfoManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private GameObject scanGuideOverlay;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text examplesText;
    [SerializeField] private GameObject stuntingBadge;
    [SerializeField] private AudioSource narrationSource;

    private ARCardInfo currentCard;

    public void ShowCardInfo(ARCardInfo card)
    {
        currentCard = card;
        if (scanGuideOverlay != null) scanGuideOverlay.SetActive(false);
        if (infoPanel != null) infoPanel.SetActive(true);

        titleText.text = card.foodTitle;
        descriptionText.text = card.description;
        examplesText.text = $"Contoh: {card.foodExamples}";
        if (stuntingBadge != null) stuntingBadge.SetActive(card.isStuntingKey);
    }

    public void HideCardInfo(ARCardInfo card)
    {
        if (currentCard == card)
        {
            currentCard = null;
            if (narrationSource != null && narrationSource.isPlaying) narrationSource.Stop();
            if (infoPanel != null) infoPanel.SetActive(false);
            if (scanGuideOverlay != null) scanGuideOverlay.SetActive(true);
        }
    }

    public void PlayActiveAudio()
    {
        if (currentCard != null && currentCard.narrationClip != null && narrationSource != null)
        {
            narrationSource.Stop();
            narrationSource.clip = currentCard.narrationClip;
            narrationSource.Play();
        }
    }
}
```

```csharp
using UnityEngine;
using Vuforia;

[RequireComponent(typeof(ObserverBehaviour))]
public class ARCardInfo : MonoBehaviour
{
    [Header("Card Metadata")]
    public string foodTitle;
    [TextArea(2, 4)] public string description;
    [TextArea(1, 3)] public string foodExamples;
    public bool isStuntingKey;
    public AudioClip narrationClip;

    [Header("References")]
    [SerializeField] private GameObject model3DContainer;
    [SerializeField] private ARInfoManager infoManager;

    private ObserverBehaviour observerBehaviour;

    private void Awake()
    {
        observerBehaviour = GetComponent<ObserverBehaviour>();
        if (model3DContainer != null) model3DContainer.SetActive(false);
    }

    private void OnEnable()
    {
        if (observerBehaviour != null)
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
    }

    private void OnDisable()
    {
        if (observerBehaviour != null)
            observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        bool isTracked = status.Status == Status.TRACKED ||
                         status.Status == Status.EXTENDED_TRACKED;

        if (isTracked)
        {
            if (model3DContainer != null) model3DContainer.SetActive(true);
            if (infoManager != null) infoManager.ShowCardInfo(this);
        }
        else
        {
            if (model3DContainer != null) model3DContainer.SetActive(false);
            if (infoManager != null) infoManager.HideCardInfo(this);
        }
    }
}
```

---

## 3. IMPLEMENTASI DATA & KALKULATOR GIZI KUIS (`03_QuizScene.unity`)

### 3.1 `FoodData.cs` (ScriptableObject untuk 20 Bahan Makanan)
```csharp
using UnityEngine;

public enum FoodGroupCategory
{
    Karbohidrat,
    Protein,
    Sayur,
    Buah
}

[CreateAssetMenu(fileName = "NewFoodData", menuName = "HealthyQuiz/Food Data")]
public class FoodData : ScriptableObject
{
    public string foodName;
    public FoodGroupCategory foodCategory;
    public string servingDescription; // Contoh: "1 centong (100 g)"
    public Sprite foodIcon;
    public GameObject plateVisualPrefab; // Opsional jika piring menampilkan ikon/miniatur

    [Header("Kandungan Gizi per 1 Takaran Saji")]
    public float calories;     // kkal
    public float protein;      // gram
    public float iron;         // mg (Zat Besi)
    public float calcium;      // mg (Kalsium)
    public float carbohydrate; // gram
    public float fat;          // gram
}
```

### 3.2 `NutritionTargetProfileSO.cs` (Profil Target Ibu Hamil & Balita)
Menyimpan rentang target kecukupan untuk **1 kali makan utama** sesuai sub-profil yang dipilih pengguna.

```csharp
using UnityEngine;

public enum UserMainCategory { IbuHamil, Balita }

[CreateAssetMenu(fileName = "NewTargetProfile", menuName = "HealthyQuiz/Target Profile")]
public class NutritionTargetProfileSO : ScriptableObject
{
    public UserMainCategory mainCategory;
    public string profileName; // Contoh: "Ibu Hamil - Trimester 2" atau "Balita 12-23 Bulan"

    [Header("Rentang Target 1 Kali Makan Utama")]
    public float minCalories;
    public float maxCalories;
    public float minProtein;
    public float minIron;
    public float minCalcium;

    [TextArea(2, 4)]
    public string textureOrSafetyNote; // Catatan tekstur MPASI / keamanan pangan bumil
}
```

### 3.3 `PlateManager.cs` (Manajemen Item & Jumlah Porsi di Piring)
```csharp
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
        portionCount = count;
    }
}

public class PlateManager : MonoBehaviour
{
    private List<PlateFoodEntry> selectedFoods = new List<PlateFoodEntry>();
    public event Action OnPlateUpdated;

    public void AddFood(FoodData food, int count = 1)
    {
        PlateFoodEntry existing = selectedFoods.Find(item => item.food == food);
        if (existing != null)
        {
            existing.portionCount += count;
        }
        else
        {
            selectedFoods.Add(new PlateFoodEntry(food, count));
        }
        OnPlateUpdated?.Invoke();
    }

    public void UpdatePortion(FoodData food, int delta)
    {
        PlateFoodEntry existing = selectedFoods.Find(item => item.food == food);
        if (existing == null) return;

        existing.portionCount += delta;
        if (existing.portionCount <= 0)
        {
            selectedFoods.Remove(existing);
        }
        OnPlateUpdated?.Invoke();
    }

    public void RemoveFood(FoodData food)
    {
        selectedFoods.RemoveAll(item => item.food == food);
        OnPlateUpdated?.Invoke();
    }

    public List<PlateFoodEntry> GetSelectedFoodItems() => selectedFoods;

    public void ClearPlate()
    {
        selectedFoods.Clear();
        OnPlateUpdated?.Invoke();
    }
}
```

### 3.4 `NutritionCalculator.cs` (Kalkulasi Nutrisi & Evaluasi Edukatif)
Menghitung total kalori, protein, zat besi, kalsium, dan keberagaman 4 kelompok makanan, kemudian menghasilkan skor ($0–100$) serta saran perbaikan spesifik.

```csharp
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public struct QuizEvaluationResult
{
    public int finalScore;
    public float totalCalories;
    public float totalProtein;
    public float totalIron;
    public float totalCalcium;
    public float totalCarbs;
    public float totalFat;
    public string summaryTitle;
    public string detailedFeedback;
}

public class NutritionCalculator : MonoBehaviour
{
    public QuizEvaluationResult EvaluatePlate(List<PlateFoodEntry> entries, NutritionTargetProfileSO target)
    {
        QuizEvaluationResult res = new QuizEvaluationResult();
        HashSet<FoodGroupCategory> distinctGroups = new HashSet<FoodGroupCategory>();

        foreach (var entry in entries)
        {
            int p = entry.portionCount;
            res.totalCalories += entry.food.calories * p;
            res.totalProtein += entry.food.protein * p;
            res.totalIron += entry.food.iron * p;
            res.totalCalcium += entry.food.calcium * p;
            res.totalCarbs += entry.food.carbohydrate * p;
            res.totalFat += entry.food.fat * p;
            distinctGroups.Add(entry.food.foodCategory);
        }

        float score = 0f;
        StringBuilder advice = new StringBuilder();

        // 1. Kesesuaian Kalori (Bobot 25%)
        if (res.totalCalories >= target.minCalories && res.totalCalories <= target.maxCalories)
        {
            score += 25f;
        }
        else if (res.totalCalories < target.minCalories)
        {
            score += Mathf.Clamp((res.totalCalories / target.minCalories) * 25f, 0f, 20f);
            advice.AppendLine($"• Energi/Kalori masih kurang ({res.totalCalories:F0} dari target {target.minCalories:F0}–{target.maxCalories:F0} kkal). Tambahkan porsi makanan pokok atau lauk.");
        }
        else
        {
            score += 15f; // Penalti ringan jika berlebih
            advice.AppendLine($"• Energi/Kalori melebihi kebutuhan sekali makan ({res.totalCalories:F0} kkal). Kurangi porsi karbohidrat berlebih.");
        }

        // 2. Kecukupan Protein (Bobot 25%)
        if (res.totalProtein >= target.minProtein)
        {
            score += 25f;
        }
        else
        {
            score += Mathf.Clamp((res.totalProtein / target.minProtein) * 25f, 0f, 20f);
            advice.AppendLine($"• Protein masih kurang ({res.totalProtein:F1} g dari target {target.minProtein:F1} g). Tambahkan lauk tinggi protein seperti telur, ikan kembung, ayam, atau tempe.");
        }

        // 3. Kecukupan Zat Besi (Bobot 15%)
        if (res.totalIron >= target.minIron)
        {
            score += 15f;
        }
        else
        {
            score += Mathf.Clamp((res.totalIron / target.minIron) * 15f, 0f, 12f);
            advice.AppendLine($"• Zat besi masih rendah ({res.totalIron:F1} mg dari target {target.minIron:F1} mg). Tambahkan bayam, tempe, atau ikan.");
        }

        // 4. Kecukupan Kalsium (Bobot 20%)
        if (res.totalCalcium >= target.minCalcium)
        {
            score += 20f;
        }
        else
        {
            score += Mathf.Clamp((res.totalCalcium / target.minCalcium) * 20f, 0f, 16f);
            advice.AppendLine($"• Kalsium masih perlu ditingkatkan ({res.totalCalcium:F0} mg dari target {target.minCalcium:F0} mg). Tambahkan tahu, bayam, atau jeruk.");
        }

        // 5. Keberagaman 4 Kelompok Pangan Isi Piringku (Bobot 15%)
        score += (distinctGroups.Count / 4f) * 15f;
        if (distinctGroups.Count < 4)
        {
            advice.AppendLine($"• Kelengkapan kelompok pangan baru {distinctGroups.Count}/4. Pastikan piring memuat Karbohidrat, Protein, Sayur, dan Buah.");
        }

        res.finalScore = Mathf.RoundToInt(Mathf.Clamp(score, 0f, 100f));

        if (res.finalScore >= 85)
            res.summaryTitle = "Komposisi Gizi Sangat Baik!";
        else if (res.finalScore >= 60)
            res.summaryTitle = "Komposisi Cukup Baik, Perlu Sedikit Penyesuaian";
        else
            res.summaryTitle = "Menu Belum Seimbang, Yuk Perbaiki!";

        if (!string.IsNullOrEmpty(target.textureOrSafetyNote))
            advice.AppendLine($"\nCatatan Khusus ({target.profileName}): {target.textureOrSafetyNote}");

        res.detailedFeedback = advice.Length > 0
            ? advice.ToString()
            : "Seluruh komponen gizi utama dan keberagaman Isi Piringku sudah terpenuhi dengan baik.";

        return res;
    }
}
```

### 3.5 `DragDropFood.cs` (Interaksi Seret Kartu Makanan ke Piring)
Pasang script ini pada prefab kartu makanan di `FoodSelectionScrollView`, serta pasang komponen `IDropHandler` pada `PlateDropArea`.

```csharp
using UnityEngine;
using UnityEngine.EventSystems;

public class DragDropFood : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public FoodData foodData;
    public PlateManager plateManager;

    private Canvas parentCanvas;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Transform originalParent;
    private Vector2 originalAnchoredPos;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = gameObject.AddComponent<CanvasGroup>();
        parentCanvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        originalAnchoredPos = rectTransform.anchoredPosition;
        transform.SetParent(parentCanvas.transform);
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.8f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / parentCanvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        // Cek apakah dilepas di atas area piring (berdasarkan tag "PlateDropArea")
        if (eventData.pointerEnter != null && eventData.pointerEnter.CompareTag("PlateDropArea"))
        {
            if (plateManager != null && foodData != null)
            {
                plateManager.AddFood(foodData, 1);
            }
        }

        // Kembalikan kartu ke slot daftar semula agar pemain bisa menambah porsi lagi
        transform.SetParent(originalParent);
        rectTransform.anchoredPosition = originalAnchoredPos;
    }
}
```

---

## 4. DAFTAR PEMBUATAN 7 `NutritionTargetProfileSO` (SIAP ISI DI INSPECTOR)

| Nama Asset SO | `mainCategory` | `minCalories` | `maxCalories` | `minProtein` | `minIron` | `minCalcium` |
| :--- | :--- | :---: | :---: | :---: | :---: | :---: |
| `Profile_Bumil_T1` | `IbuHamil` | 550 | 650 | 20 | 6.0 | 250 |
| `Profile_Bumil_T2` | `IbuHamil` | 650 | 750 | 25 | 9.0 | 300 |
| `Profile_Bumil_T3` | `IbuHamil` | 650 | 750 | 25 | 9.0 | 300 |
| `Profile_Balita_6_8` | `Balita` | 100 | 150 | 5 | 2.5 | 60 |
| `Profile_Balita_9_11` | `Balita` | 150 | 200 | 7 | 3.0 | 80 |
| `Profile_Balita_12_23` | `Balita` | 250 | 350 | 10 | 3.5 | 120 |
| `Profile_Balita_24_59` | `Balita` | 350 | 450 | 12 | 4.0 | 150 |