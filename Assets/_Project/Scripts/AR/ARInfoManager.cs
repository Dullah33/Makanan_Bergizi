using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Mengelola HUD panel informasi dinamis pada scene 02_ARScan, panduan pemindaian, kontrol carousel, dan audio narasi.
/// </summary>
public class ARInfoManager : MonoBehaviour
{
    [Header("HUD Panels")]
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private GameObject scanGuideOverlay;
    [SerializeField] private TMP_Text scanGuideText;

    [Header("Text & Badge Elements")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text examplesText;
    [SerializeField] private GameObject stuntingBadge;

    [Header("Carousel Controls")]
    [SerializeField] private GameObject carouselControlsRoot;
    [SerializeField] private UnityEngine.UI.Button prevSlideButton;
    [SerializeField] private UnityEngine.UI.Button nextSlideButton;
    [SerializeField] private Transform dotIndicatorContainer;
    [SerializeField] private Sprite dotSprite;

    [Header("Audio & Navigasi")]
    [SerializeField] private UnityEngine.UI.Button playAudioButton;
    [SerializeField] private TMP_Text playAudioButtonLabel;
    [SerializeField] private UnityEngine.UI.Button homeButton;
    [SerializeField] private AudioSource localNarrationSource;

    private readonly List<UnityEngine.UI.Image> dotImages = new List<UnityEngine.UI.Image>();
    private readonly List<ARCardInfo> trackedCards = new List<ARCardInfo>();
    private ARCardInfo currentCard;
    private AudioClip activeNarrationClip;
    private bool wasNarrationPlaying;

    private static readonly Color DotActiveColor = new Color(0.118f, 0.494f, 0.282f, 1f);
    private static readonly Color DotInactiveColor = new Color(0.75f, 0.80f, 0.77f, 1f);

    private void Awake()
    {
        if (prevSlideButton != null)
        {
            prevSlideButton.onClick.RemoveAllListeners();
            prevSlideButton.onClick.AddListener(OnClickPrevSlide);
        }

        if (nextSlideButton != null)
        {
            nextSlideButton.onClick.RemoveAllListeners();
            nextSlideButton.onClick.AddListener(OnClickNextSlide);
        }

        if (playAudioButton != null)
        {
            playAudioButton.onClick.RemoveAllListeners();
            playAudioButton.onClick.AddListener(PlayActiveAudio);
        }

        if (homeButton != null)
        {
            homeButton.onClick.RemoveAllListeners();
            homeButton.onClick.AddListener(OnClickHome);
        }
    }

    private void Start()
    {
        if (infoPanel != null) infoPanel.SetActive(false);
        if (scanGuideOverlay != null) scanGuideOverlay.SetActive(true);
        if (scanGuideText != null)
            scanGuideText.text = "Arahkan Kamera ke Kartu / Poster Marker";
    }

    private void Update()
    {
        bool playing = IsAnyNarrationPlaying();
        if (playing != wasNarrationPlaying)
        {
            wasNarrationPlaying = playing;
            UpdateAudioButtonState();
        }
    }

    public void ShowCardInfo(ARCardInfo card)
    {
        if (card == null) return;
        trackedCards.Remove(card);
        trackedCards.Add(card);
        currentCard = card;

        if (scanGuideOverlay != null) scanGuideOverlay.SetActive(false);
        if (infoPanel != null) infoPanel.SetActive(true);

        activeNarrationClip = card.narrationClip;

        if (titleText != null) titleText.text = card.foodTitle;
        if (descriptionText != null) descriptionText.text = card.description;
        if (examplesText != null) examplesText.text = string.IsNullOrEmpty(card.foodExamples) ? "" : $"Contoh: {card.foodExamples}";
        if (stuntingBadge != null) stuntingBadge.SetActive(card.isStuntingKey);

        bool hasCarousel = card.FoodCarousel != null && card.FoodCarousel.ItemCount > 1;
        if (carouselControlsRoot != null)
            carouselControlsRoot.SetActive(hasCarousel);

        if (!hasCarousel)
            ClearDots();

        UpdateAudioButtonState();
    }

    public void UpdateSlideInfo(
        string slideTitle,
        string slideDesc,
        string slideExamples,
        bool isStuntingKey,
        AudioClip slideClip,
        int activeIndex,
        int totalCount)
    {
        if (titleText != null && !string.IsNullOrEmpty(slideTitle))
            titleText.text = slideTitle;

        if (descriptionText != null && !string.IsNullOrEmpty(slideDesc))
            descriptionText.text = slideDesc;

        if (examplesText != null && !string.IsNullOrEmpty(slideExamples))
            examplesText.text = slideExamples;

        if (stuntingBadge != null)
            stuntingBadge.SetActive(isStuntingKey || (currentCard != null && currentCard.isStuntingKey));

        if (slideClip != null)
            activeNarrationClip = slideClip;
        else if (currentCard != null)
            activeNarrationClip = currentCard.narrationClip;

        if (carouselControlsRoot != null)
            carouselControlsRoot.SetActive(totalCount > 1);

        RebuildOrUpdateDots(activeIndex, totalCount);
        UpdateAudioButtonState();
    }

    public void HideCardInfo(ARCardInfo card)
    {
        trackedCards.Remove(card);
        if (currentCard != card) return;

        // Jika masih ada kartu lain yang terdeteksi, alihkan HUD ke kartu tersebut
        for (int i = trackedCards.Count - 1; i >= 0; i--)
        {
            ARCardInfo fallback = trackedCards[i];
            if (fallback != null && fallback.IsTracked)
            {
                ShowCardInfo(fallback);
                if (fallback.FoodCarousel != null)
                    fallback.FoodCarousel.RefreshCurrentSlide();
                return;
            }
            trackedCards.RemoveAt(i);
        }

        currentCard = null;
        activeNarrationClip = null;
        StopActiveAudio();
        ClearDots();

        if (infoPanel != null) infoPanel.SetActive(false);
        if (scanGuideOverlay != null) scanGuideOverlay.SetActive(true);
    }

    public void PlayActiveAudio()
    {
        if (AudioNarrationManager.HasInstance)
            AudioNarrationManager.Instance.PlayClickSFX();

        if (activeNarrationClip == null) return;

        if (AudioNarrationManager.HasInstance)
        {
            if (AudioNarrationManager.Instance.IsNarrationPlaying)
                AudioNarrationManager.Instance.StopNarration();
            else
                AudioNarrationManager.Instance.PlayNarration(activeNarrationClip);
        }
        else if (localNarrationSource != null)
        {
            if (localNarrationSource.isPlaying)
                localNarrationSource.Stop();
            else
            {
                localNarrationSource.clip = activeNarrationClip;
                localNarrationSource.Play();
            }
        }

        UpdateAudioButtonState();
    }

    private bool IsAnyNarrationPlaying()
    {
        if (AudioNarrationManager.HasInstance && AudioNarrationManager.Instance.IsNarrationPlaying)
            return true;
        return localNarrationSource != null && localNarrationSource.isPlaying;
    }

    private void StopActiveAudio()
    {
        if (AudioNarrationManager.HasInstance)
            AudioNarrationManager.Instance.StopNarration();

        if (localNarrationSource != null && localNarrationSource.isPlaying)
            localNarrationSource.Stop();

        UpdateAudioButtonState();
    }

    private void UpdateAudioButtonState()
    {
        bool hasClip = activeNarrationClip != null;
        if (playAudioButton != null)
            playAudioButton.interactable = hasClip;
        if (playAudioButtonLabel != null)
        {
            if (!hasClip)
                playAudioButtonLabel.text = "NARASI (SIAPKAN AUDIO)";
            else
                playAudioButtonLabel.text = IsAnyNarrationPlaying() ? "HENTIKAN NARASI" : "PUTAR NARASI";
        }
    }

    private void OnClickPrevSlide()
    {
        if (AudioNarrationManager.HasInstance)
            AudioNarrationManager.Instance.PlayClickSFX();

        if (currentCard != null && currentCard.FoodCarousel != null)
        {
            StopActiveAudio();
            currentCard.FoodCarousel.Previous();
        }
    }

    private void OnClickNextSlide()
    {
        if (AudioNarrationManager.HasInstance)
            AudioNarrationManager.Instance.PlayClickSFX();

        if (currentCard != null && currentCard.FoodCarousel != null)
        {
            StopActiveAudio();
            currentCard.FoodCarousel.Next();
        }
    }

    private void OnClickHome()
    {
        if (AudioNarrationManager.HasInstance)
            AudioNarrationManager.Instance.PlayClickSFX();

        StopActiveAudio();
        SceneNavigator.Instance.GoToMainMenu();
    }

    private void RebuildOrUpdateDots(int activeIndex, int totalCount)
    {
        if (dotIndicatorContainer == null) return;

        if (dotImages.Count != totalCount)
        {
            ClearDots();
            for (int i = 0; i < totalCount; i++)
            {
                GameObject dotObj = new GameObject($"Dot_{i}", typeof(RectTransform), typeof(UnityEngine.UI.Image));
                dotObj.transform.SetParent(dotIndicatorContainer, false);
                UnityEngine.UI.Image img = dotObj.GetComponent<UnityEngine.UI.Image>();
                img.sprite = dotSprite;
                img.raycastTarget = false;
                RectTransform rt = dotObj.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(18f, 18f);
                dotImages.Add(img);
            }
        }

        for (int i = 0; i < dotImages.Count; i++)
        {
            bool isActive = i == activeIndex;
            dotImages[i].color = isActive ? DotActiveColor : DotInactiveColor;
            dotImages[i].rectTransform.localScale = isActive ? Vector3.one * 1.25f : Vector3.one * 0.85f;
        }
    }

    private void ClearDots()
    {
        for (int i = 0; i < dotImages.Count; i++)
        {
            if (dotImages[i] != null)
                Destroy(dotImages[i].gameObject);
        }
        dotImages.Clear();
    }
}
