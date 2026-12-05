using UnityEngine;
using Vuforia;

/// <summary>
/// Menangani event pelacakan Vuforia ObserverBehaviour pada tiap ImageTarget dan memperbarui visual 3D serta panel HUD.
/// </summary>
[RequireComponent(typeof(ObserverBehaviour))]
public class ARCardInfo : MonoBehaviour
{
    [Header("Metadata Kartu AR")]
    public string foodTitle;
    [TextArea(2, 4)] public string description;
    [TextArea(1, 3)] public string foodExamples;
    public bool isStuntingKey;
    public AudioClip narrationClip;

    [Header("Referensi Opsional")]
    [SerializeField] private ARCardData cardData;
    [SerializeField] private GameObject model3DContainer;
    [SerializeField] private ARInfoManager infoManager;
    [SerializeField] private ARFoodCarousel foodCarousel;

    private ObserverBehaviour observerBehaviour;
    private bool isCurrentlyTracked;

    public ARFoodCarousel FoodCarousel => foodCarousel;
    public ARCardData CardData => cardData;
    public bool IsTracked => isCurrentlyTracked;

    private void Awake()
    {
        observerBehaviour = GetComponent<ObserverBehaviour>();
        if (foodCarousel == null)
            foodCarousel = GetComponentInChildren<ARFoodCarousel>(true);

        if (cardData != null)
        {
            if (string.IsNullOrEmpty(foodTitle))
            {
                foodTitle = cardData.cardTitle;
                description = cardData.description;
                foodExamples = cardData.foodExamples;
                isStuntingKey = cardData.isStuntingKey;
            }

            if (narrationClip == null)
                narrationClip = cardData.narrationClip;
        }

        if (model3DContainer != null)
            model3DContainer.SetActive(false);
    }

    private void Start()
    {
        if (observerBehaviour != null)
        {
            TargetStatus currentStatus = observerBehaviour.TargetStatus;
            bool alreadyTracked = currentStatus.Status == Status.TRACKED ||
                                  currentStatus.Status == Status.EXTENDED_TRACKED;
            if (alreadyTracked)
                OnTargetStatusChanged(observerBehaviour, currentStatus);
        }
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
        bool tracked = status.Status == Status.TRACKED ||
                       status.Status == Status.EXTENDED_TRACKED;

        isCurrentlyTracked = tracked;

        if (tracked)
        {
            if (model3DContainer != null)
            {
                model3DContainer.SetActive(true);
                Renderer[] renderers = model3DContainer.GetComponentsInChildren<Renderer>(false);
                for (int i = 0; i < renderers.Length; i++)
                    renderers[i].enabled = true;
            }

            if (infoManager != null)
                infoManager.ShowCardInfo(this);

            if (foodCarousel != null)
                foodCarousel.RefreshCurrentSlide();
        }
        else
        {
            if (model3DContainer != null)
                model3DContainer.SetActive(false);

            if (infoManager != null)
                infoManager.HideCardInfo(this);
        }
    }

    public void SetReferences(ARInfoManager manager, GameObject container, ARFoodCarousel carousel = null, ARCardData data = null)
    {
        infoManager = manager;
        model3DContainer = container;
        foodCarousel = carousel;
        cardData = data;
    }
}
