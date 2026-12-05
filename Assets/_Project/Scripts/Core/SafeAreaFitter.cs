using UnityEngine;

/// <summary>
/// Menyesuaikan RectTransform panel utama di dalam Canvas terhadap area aman layar perangkat (Screen.safeArea),
/// sehingga elemen UI tidak tertutup notch, kamera depan, maupun navigation bar Android.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    [Header("Sumbu Penyesuaian Safe Area")]
    [SerializeField] private bool conformX = true;
    [SerializeField] private bool conformY = true;

    private RectTransform rectTransform;
    private Rect lastSafeArea = Rect.zero;
    private Vector2Int lastScreenSize = Vector2Int.zero;
    private ScreenOrientation lastOrientation = ScreenOrientation.AutoRotation;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        ApplySafeArea();
    }

    private void OnEnable()
    {
        rectTransform = GetComponent<RectTransform>();
        ApplySafeArea();
    }

    private void Update()
    {
        if (lastSafeArea != Screen.safeArea ||
            lastScreenSize.x != Screen.width ||
            lastScreenSize.y != Screen.height ||
            lastOrientation != Screen.orientation)
        {
            ApplySafeArea();
        }
    }

    public void ApplySafeArea()
    {
        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();

        if (Screen.width <= 0 || Screen.height <= 0)
            return;

        Rect safeArea = Screen.safeArea;
        lastSafeArea = safeArea;
        lastScreenSize = new Vector2Int(Screen.width, Screen.height);
        lastOrientation = Screen.orientation;

        if (safeArea.width <= 0f || safeArea.height <= 0f)
            return;

        Vector2 anchorMin = safeArea.position;
        Vector2 anchorMax = safeArea.position + safeArea.size;

        anchorMin.x = conformX ? Mathf.Clamp01(anchorMin.x / Screen.width) : 0f;
        anchorMin.y = conformY ? Mathf.Clamp01(anchorMin.y / Screen.height) : 0f;
        anchorMax.x = conformX ? Mathf.Clamp01(anchorMax.x / Screen.width) : 1f;
        anchorMax.y = conformY ? Mathf.Clamp01(anchorMax.y / Screen.height) : 1f;

        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }
}
