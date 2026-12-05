using System.Collections.Generic;
using UnityEngine;
using TMPro;

/// <summary>
/// Mengatur alur 3 panel pada scene 03_QuizSusunPiring: CategorySelectionPanel, QuizPanel, dan ResultPanel.
/// </summary>
public class QuizSceneController : MonoBehaviour
{
    [Header("Core Quiz Components")]
    [SerializeField] private QuizSessionState sessionState;
    [SerializeField] private PlateManager plateManager;
    [SerializeField] private NutritionCalculator nutritionCalculator;
    [SerializeField] private QuizResultUI quizResultUI;

    [Header("3 Panel Utama")]
    [SerializeField] private GameObject categorySelectionPanel;
    [SerializeField] private GameObject quizPanel;
    [SerializeField] private GameObject resultPanel;

    [Header("Data 20 Bahan Makanan")]
    [SerializeField] private List<FoodData> allFoods = new List<FoodData>();

    [Header("Panel 1 - Pemilihan Kategori & Sub-Profil")]
    [SerializeField] private UnityEngine.UI.Button selectIbuHamilButton;
    [SerializeField] private UnityEngine.UI.Button selectBalitaButton;
    [SerializeField] private Transform subCategoryContainer;
    [SerializeField] private TMP_Text selectedProfilePreviewText;
    [SerializeField] private UnityEngine.UI.Button startQuizButton;
    [SerializeField] private UnityEngine.UI.Button backToMainMenuButton;

    [Header("Panel 2 - Gameplay Susun Piring")]
    [SerializeField] private TMP_Text activeProfileBannerText;
    [SerializeField] private TMP_Text plateProgressSummaryText;
    [SerializeField] private TMP_Text plateEmptyHintText;
    [SerializeField] private RectTransform plateDropAreaRect;
    [SerializeField] private Transform plateItemsListContainer;
    [SerializeField] private PlateItemRowUI plateItemRowPrefab;
    [SerializeField] private Transform foodScrollContent;
    [SerializeField] private FoodItemUI foodCardPrefab;
    [SerializeField] private UnityEngine.UI.Button filterAllButton;
    [SerializeField] private UnityEngine.UI.Button filterKarboButton;
    [SerializeField] private UnityEngine.UI.Button filterProteinButton;
    [SerializeField] private UnityEngine.UI.Button filterSayurButton;
    [SerializeField] private UnityEngine.UI.Button filterBuahButton;
    [SerializeField] private UnityEngine.UI.Button finishQuizButton;
    [SerializeField] private UnityEngine.UI.Button backToCategoryButton;
    [SerializeField] private UnityEngine.UI.Button clearPlateButton;

    private readonly List<UnityEngine.UI.Button> spawnedSubButtons = new List<UnityEngine.UI.Button>();
    private readonly List<FoodItemUI> spawnedFoodCards = new List<FoodItemUI>();
    private readonly List<PlateItemRowUI> spawnedPlateRows = new List<PlateItemRowUI>();
    private int activeFilterIndex = -1; // -1 = Semua, 0..3 = FoodCategory

    private static readonly Color ActiveColor = new Color(0.118f, 0.494f, 0.282f, 1f);
    private static readonly Color InactiveColor = new Color(0.89f, 0.93f, 0.90f, 1f);

    private void Awake()
    {
        RegisterListeners();
    }

    private void OnEnable()
    {
        if (plateManager != null)
            plateManager.OnPlateUpdated += RefreshPlateUI;
        if (sessionState != null)
            sessionState.OnProfileChanged += HandleProfileChanged;
    }

    private void OnDisable()
    {
        if (plateManager != null)
            plateManager.OnPlateUpdated -= RefreshPlateUI;
        if (sessionState != null)
            sessionState.OnProfileChanged -= HandleProfileChanged;
    }

    private void Start()
    {
        PopulateFoodCatalog();
        ShowCategorySelectionPanel();

        if (sessionState != null)
            SelectMainCategory(sessionState.SelectedMainCategory);
    }

    private void RegisterListeners()
    {
        if (selectIbuHamilButton != null)
        {
            selectIbuHamilButton.onClick.RemoveAllListeners();
            selectIbuHamilButton.onClick.AddListener(() =>
            {
                PlayClick();
                SelectMainCategory(UserMainCategory.IbuHamil);
            });
        }

        if (selectBalitaButton != null)
        {
            selectBalitaButton.onClick.RemoveAllListeners();
            selectBalitaButton.onClick.AddListener(() =>
            {
                PlayClick();
                SelectMainCategory(UserMainCategory.Balita);
            });
        }

        if (startQuizButton != null)
        {
            startQuizButton.onClick.RemoveAllListeners();
            startQuizButton.onClick.AddListener(OnClickStartQuiz);
        }

        if (backToMainMenuButton != null)
        {
            backToMainMenuButton.onClick.RemoveAllListeners();
            backToMainMenuButton.onClick.AddListener(OnClickBackToMainMenu);
        }

        if (filterAllButton != null)
        {
            filterAllButton.onClick.RemoveAllListeners();
            filterAllButton.onClick.AddListener(() => ApplyFoodFilter(-1));
        }
        if (filterKarboButton != null)
        {
            filterKarboButton.onClick.RemoveAllListeners();
            filterKarboButton.onClick.AddListener(() => ApplyFoodFilter((int)FoodCategory.Karbohidrat));
        }
        if (filterProteinButton != null)
        {
            filterProteinButton.onClick.RemoveAllListeners();
            filterProteinButton.onClick.AddListener(() => ApplyFoodFilter((int)FoodCategory.Protein));
        }
        if (filterSayurButton != null)
        {
            filterSayurButton.onClick.RemoveAllListeners();
            filterSayurButton.onClick.AddListener(() => ApplyFoodFilter((int)FoodCategory.Sayuran));
        }
        if (filterBuahButton != null)
        {
            filterBuahButton.onClick.RemoveAllListeners();
            filterBuahButton.onClick.AddListener(() => ApplyFoodFilter((int)FoodCategory.Buah));
        }

        if (finishQuizButton != null)
        {
            finishQuizButton.onClick.RemoveAllListeners();
            finishQuizButton.onClick.AddListener(OnClickFinishQuiz);
        }

        if (backToCategoryButton != null)
        {
            backToCategoryButton.onClick.RemoveAllListeners();
            backToCategoryButton.onClick.AddListener(OnClickBackToCategory);
        }

        if (clearPlateButton != null)
        {
            clearPlateButton.onClick.RemoveAllListeners();
            clearPlateButton.onClick.AddListener(() =>
            {
                PlayClick();
                if (plateManager != null) plateManager.ClearPlate();
            });
        }

        if (quizResultUI != null)
        {
            if (quizResultUI.RetryQuizButton != null)
            {
                quizResultUI.RetryQuizButton.onClick.RemoveAllListeners();
                quizResultUI.RetryQuizButton.onClick.AddListener(OnClickRetryQuiz);
            }
            if (quizResultUI.ChangeCategoryButton != null)
            {
                quizResultUI.ChangeCategoryButton.onClick.RemoveAllListeners();
                quizResultUI.ChangeCategoryButton.onClick.AddListener(OnClickBackToCategory);
            }
            if (quizResultUI.MainMenuButton != null)
            {
                quizResultUI.MainMenuButton.onClick.RemoveAllListeners();
                quizResultUI.MainMenuButton.onClick.AddListener(OnClickBackToMainMenu);
            }
        }
    }

    public void SelectMainCategory(UserMainCategory category)
    {
        if (sessionState == null) return;
        sessionState.SelectMainCategory(category);

        SetButtonActiveVisual(selectIbuHamilButton, category == UserMainCategory.IbuHamil);
        SetButtonActiveVisual(selectBalitaButton, category == UserMainCategory.Balita);

        RebuildSubCategoryButtons(category);
        UpdateProfilePreviewText();
    }

    private void RebuildSubCategoryButtons(UserMainCategory category)
    {
        for (int i = 0; i < spawnedSubButtons.Count; i++)
        {
            if (spawnedSubButtons[i] != null)
                Destroy(spawnedSubButtons[i].gameObject);
        }
        spawnedSubButtons.Clear();

        if (subCategoryContainer == null || sessionState == null) return;

        List<TargetProfileData> profiles = sessionState.GetProfilesForCategory(category);
        for (int i = 0; i < profiles.Count; i++)
        {
            TargetProfileData profile = profiles[i];
            GameObject btnObj = new GameObject($"Btn_{profile.subCategoryLabel}", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button), typeof(UnityEngine.UI.LayoutElement));
            btnObj.transform.SetParent(subCategoryContainer, false);

            UnityEngine.UI.LayoutElement le = btnObj.GetComponent<UnityEngine.UI.LayoutElement>();
            le.preferredHeight = 96f;
            le.flexibleWidth = 1f;

            UnityEngine.UI.Image bg = btnObj.GetComponent<UnityEngine.UI.Image>();
            bg.color = InactiveColor;

            GameObject txtObj = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtObj.transform.SetParent(btnObj.transform, false);
            RectTransform txtRt = txtObj.GetComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = new Vector2(16f, 8f);
            txtRt.offsetMax = new Vector2(-16f, -8f);

            TextMeshProUGUI label = txtObj.GetComponent<TextMeshProUGUI>();
            label.text = $"<b>{profile.subCategoryLabel}</b>\n<size=78%>{profile.ageOrTrimesterDescription}</size>";
            label.enableAutoSizing = true;
            label.fontSizeMin = 18f;
            label.fontSizeMax = 30f;
            label.fontSize = 28f;
            label.textWrappingMode = TextWrappingModes.Normal;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;

            UnityEngine.UI.Button btn = btnObj.GetComponent<UnityEngine.UI.Button>();
            TargetProfileData captured = profile;
            btn.onClick.AddListener(() =>
            {
                PlayClick();
                sessionState.SelectProfile(captured);
                RefreshSubButtonHighlights();
                UpdateProfilePreviewText();
            });

            spawnedSubButtons.Add(btn);
        }

        RefreshSubButtonHighlights();
    }

    private void RefreshSubButtonHighlights()
    {
        if (sessionState == null) return;
        List<TargetProfileData> profiles = sessionState.GetProfilesForCategory(sessionState.SelectedMainCategory);
        for (int i = 0; i < spawnedSubButtons.Count && i < profiles.Count; i++)
        {
            bool isSelected = profiles[i] == sessionState.ActiveProfile;
            SetButtonActiveVisual(spawnedSubButtons[i], isSelected);
        }
    }

    private void HandleProfileChanged(TargetProfileData profile)
    {
        UpdateProfilePreviewText();
        RefreshSubButtonHighlights();
    }

    private void UpdateProfilePreviewText()
    {
        if (selectedProfilePreviewText == null || sessionState == null || sessionState.ActiveProfile == null)
            return;

        TargetProfileData p = sessionState.ActiveProfile;
        selectedProfilePreviewText.text =
            $"<b>Target 1x Makan ({p.profileName})</b>\n" +
            $"Kalori: {p.minCalories:F0}–{p.maxCalories:F0} kkal  |  Protein: ≥ {p.minProtein:F0} g  |  Fe: ≥ {p.minIron:F1} mg  |  Ca: ≥ {p.minCalcium:F0} mg\n" +
            $"<i>{p.textureOrSafetyNote}</i>";
    }

    private void PopulateFoodCatalog()
    {
        for (int i = 0; i < spawnedFoodCards.Count; i++)
        {
            if (spawnedFoodCards[i] != null)
                Destroy(spawnedFoodCards[i].gameObject);
        }
        spawnedFoodCards.Clear();

        if (foodScrollContent == null || foodCardPrefab == null) return;

        for (int i = 0; i < allFoods.Count; i++)
        {
            FoodData data = allFoods[i];
            if (data == null) continue;

            FoodItemUI card = Instantiate(foodCardPrefab, foodScrollContent);
            card.name = $"FoodCard_{data.foodName}";
            card.Bind(data, plateManager, plateDropAreaRect);
            spawnedFoodCards.Add(card);
        }

        ApplyFoodFilter(-1);
    }

    private void ApplyFoodFilter(int categoryIndex)
    {
        PlayClick();
        activeFilterIndex = categoryIndex;

        for (int i = 0; i < spawnedFoodCards.Count; i++)
        {
            FoodItemUI card = spawnedFoodCards[i];
            if (card == null || card.FoodData == null) continue;

            bool visible = categoryIndex < 0 || (int)card.FoodData.foodCategory == categoryIndex;
            card.gameObject.SetActive(visible);
        }

        SetButtonActiveVisual(filterAllButton, categoryIndex == -1);
        SetButtonActiveVisual(filterKarboButton, categoryIndex == (int)FoodCategory.Karbohidrat);
        SetButtonActiveVisual(filterProteinButton, categoryIndex == (int)FoodCategory.Protein);
        SetButtonActiveVisual(filterSayurButton, categoryIndex == (int)FoodCategory.Sayuran);
        SetButtonActiveVisual(filterBuahButton, categoryIndex == (int)FoodCategory.Buah);
    }

    private void RefreshPlateUI()
    {
        for (int i = 0; i < spawnedPlateRows.Count; i++)
        {
            if (spawnedPlateRows[i] != null)
                Destroy(spawnedPlateRows[i].gameObject);
        }
        spawnedPlateRows.Clear();

        if (plateManager == null) return;

        List<PlateFoodEntry> entries = plateManager.GetSelectedFoodItems();
        if (plateEmptyHintText != null)
            plateEmptyHintText.gameObject.SetActive(entries.Count == 0);

        if (plateItemsListContainer != null && plateItemRowPrefab != null)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                PlateItemRowUI row = Instantiate(plateItemRowPrefab, plateItemsListContainer);
                row.name = $"PlateRow_{entries[i].food.foodName}";
                row.Bind(entries[i], plateManager);
                spawnedPlateRows.Add(row);
            }
        }

        if (plateProgressSummaryText != null)
        {
            float targetMin = sessionState != null && sessionState.ActiveProfile != null ? sessionState.ActiveProfile.minCalories : 0f;
            float targetMax = sessionState != null && sessionState.ActiveProfile != null ? sessionState.ActiveProfile.maxCalories : 0f;
            plateProgressSummaryText.text =
                $"Porsi: {plateManager.GetTotalPortionCount()}  •  Kelompok: {plateManager.GetDistinctCategoryCount()}/4  •  Energi: {plateManager.GetTotalCalories():F0} kkal (Target {targetMin:F0}–{targetMax:F0})";
        }

        if (finishQuizButton != null)
            finishQuizButton.interactable = entries.Count > 0;
    }

    public void OnClickStartQuiz()
    {
        PlayClick();
        if (plateManager != null)
            plateManager.ClearPlate();

        if (activeProfileBannerText != null && sessionState != null && sessionState.ActiveProfile != null)
            activeProfileBannerText.text = $"Susun Piring: {sessionState.ActiveProfile.profileName}";

        ShowQuizPanel();
        RefreshPlateUI();
    }

    public void OnClickFinishQuiz()
    {
        if (plateManager == null || nutritionCalculator == null || sessionState == null || sessionState.ActiveProfile == null)
            return;

        List<PlateFoodEntry> entries = plateManager.GetSelectedFoodItems();
        if (entries.Count == 0)
        {
            if (AudioNarrationManager.HasInstance)
                AudioNarrationManager.Instance.PlayWarningSFX();
            return;
        }

        QuizEvaluationResult eval = nutritionCalculator.EvaluatePlate(entries, sessionState.ActiveProfile);
        if (AudioNarrationManager.HasInstance)
        {
            if (eval.finalScore >= 60)
                AudioNarrationManager.Instance.PlaySuccessSFX();
            else
                AudioNarrationManager.Instance.PlayWarningSFX();
        }

        if (quizResultUI != null)
            quizResultUI.ShowResult(eval);

        ShowResultPanel();
    }

    public void OnClickRetryQuiz()
    {
        PlayClick();
        if (plateManager != null)
            plateManager.ClearPlate();

        ShowQuizPanel();
        RefreshPlateUI();
    }

    public void OnClickBackToCategory()
    {
        PlayClick();
        if (plateManager != null)
            plateManager.ClearPlate();

        ShowCategorySelectionPanel();
    }

    public void OnClickBackToMainMenu()
    {
        PlayClick();
        SceneNavigator.Instance.GoToMainMenu();
    }

    private void ShowCategorySelectionPanel()
    {
        if (categorySelectionPanel != null) categorySelectionPanel.SetActive(true);
        if (quizPanel != null) quizPanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(false);
    }

    private void ShowQuizPanel()
    {
        if (categorySelectionPanel != null) categorySelectionPanel.SetActive(false);
        if (quizPanel != null) quizPanel.SetActive(true);
        if (resultPanel != null) resultPanel.SetActive(false);
    }

    private void ShowResultPanel()
    {
        if (categorySelectionPanel != null) categorySelectionPanel.SetActive(false);
        if (quizPanel != null) quizPanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(true);
    }

    private static void SetButtonActiveVisual(UnityEngine.UI.Button btn, bool active)
    {
        if (btn == null) return;
        if (btn.targetGraphic != null)
            btn.targetGraphic.color = active ? ActiveColor : InactiveColor;

        TMP_Text txt = btn.GetComponentInChildren<TMP_Text>(true);
        if (txt != null)
            txt.color = active ? Color.white : new Color(0.14f, 0.22f, 0.17f, 1f);
    }

    private static void PlayClick()
    {
        if (AudioNarrationManager.HasInstance)
            AudioNarrationManager.Instance.PlayClickSFX();
    }

    public void SetFoodCatalog(List<FoodData> foods)
    {
        allFoods = foods ?? new List<FoodData>();
    }
}
