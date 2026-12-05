using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Mengatur navigasi Main Menu (Layar 01), dialog konfirmasi keluar, dan panel overlay Panduan & Info Gizi (Layar 02).
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [Header("Layar 01 - Tombol Utama")]
    [SerializeField] private UnityEngine.UI.Button scanArButton;
    [SerializeField] private UnityEngine.UI.Button quizButton;
    [SerializeField] private UnityEngine.UI.Button guideButton;
    [SerializeField] private UnityEngine.UI.Button exitButton;

    [Header("Dialog Konfirmasi Keluar")]
    [SerializeField] private GameObject exitConfirmDialog;
    [SerializeField] private UnityEngine.UI.Button confirmExitYesButton;
    [SerializeField] private UnityEngine.UI.Button confirmExitCancelButton;

    [Header("Layar 02 - Panel Overlay Panduan & Info Gizi")]
    [SerializeField] private GameObject guideOverlayPanel;
    [SerializeField] private UnityEngine.UI.Button closeGuideButton;
    [SerializeField] private UnityEngine.UI.Button tabCaraPakaiButton;
    [SerializeField] private UnityEngine.UI.Button tabPilarGiziButton;
    [SerializeField] private UnityEngine.UI.Button tabStuntingAkgButton;

    [SerializeField] private GameObject contentCaraPakai;
    [SerializeField] private GameObject contentPilarGizi;
    [SerializeField] private GameObject contentStuntingAkg;

    [SerializeField] private TMP_Text tabCaraPakaiLabel;
    [SerializeField] private TMP_Text tabPilarGiziLabel;
    [SerializeField] private TMP_Text tabStuntingAkgLabel;

    private static readonly Color ActiveTabBg = new Color(0.118f, 0.494f, 0.282f, 1f);
    private static readonly Color InactiveTabBg = new Color(0.89f, 0.93f, 0.90f, 1f);
    private static readonly Color ActiveTabText = Color.white;
    private static readonly Color InactiveTabText = new Color(0.15f, 0.24f, 0.19f, 1f);

    private void Awake()
    {
        RegisterListeners();
    }

    private void Start()
    {
        if (exitConfirmDialog != null) exitConfirmDialog.SetActive(false);
        if (guideOverlayPanel != null) guideOverlayPanel.SetActive(false);
    }

    private void RegisterListeners()
    {
        if (scanArButton != null)
        {
            scanArButton.onClick.RemoveAllListeners();
            scanArButton.onClick.AddListener(OnClickStartAR);
        }

        if (quizButton != null)
        {
            quizButton.onClick.RemoveAllListeners();
            quizButton.onClick.AddListener(OnClickStartQuiz);
        }

        if (guideButton != null)
        {
            guideButton.onClick.RemoveAllListeners();
            guideButton.onClick.AddListener(OnClickOpenGuide);
        }

        if (exitButton != null)
        {
            exitButton.onClick.RemoveAllListeners();
            exitButton.onClick.AddListener(OnClickOpenExitConfirm);
        }

        if (confirmExitYesButton != null)
        {
            confirmExitYesButton.onClick.RemoveAllListeners();
            confirmExitYesButton.onClick.AddListener(OnClickConfirmExit);
        }

        if (confirmExitCancelButton != null)
        {
            confirmExitCancelButton.onClick.RemoveAllListeners();
            confirmExitCancelButton.onClick.AddListener(OnClickCancelExit);
        }

        if (closeGuideButton != null)
        {
            closeGuideButton.onClick.RemoveAllListeners();
            closeGuideButton.onClick.AddListener(OnClickCloseGuide);
        }

        if (tabCaraPakaiButton != null)
        {
            tabCaraPakaiButton.onClick.RemoveAllListeners();
            tabCaraPakaiButton.onClick.AddListener(() => SelectGuideTab(0));
        }

        if (tabPilarGiziButton != null)
        {
            tabPilarGiziButton.onClick.RemoveAllListeners();
            tabPilarGiziButton.onClick.AddListener(() => SelectGuideTab(1));
        }

        if (tabStuntingAkgButton != null)
        {
            tabStuntingAkgButton.onClick.RemoveAllListeners();
            tabStuntingAkgButton.onClick.AddListener(() => SelectGuideTab(2));
        }
    }

    public void OnClickStartAR()
    {
        PlayClick();
        SceneNavigator.Instance.GoToARScan();
    }

    public void OnClickStartQuiz()
    {
        PlayClick();
        SceneNavigator.Instance.GoToQuiz();
    }

    public void OnClickOpenGuide()
    {
        PlayClick();
        if (guideOverlayPanel != null)
        {
            guideOverlayPanel.SetActive(true);
            SelectGuideTab(0);
        }
    }

    public void OnClickCloseGuide()
    {
        PlayClick();
        if (guideOverlayPanel != null)
            guideOverlayPanel.SetActive(false);
    }

    public void OnClickOpenExitConfirm()
    {
        PlayClick();
        if (exitConfirmDialog != null)
            exitConfirmDialog.SetActive(true);
    }

    public void OnClickCancelExit()
    {
        PlayClick();
        if (exitConfirmDialog != null)
            exitConfirmDialog.SetActive(false);
    }

    public void OnClickConfirmExit()
    {
        PlayClick();
        SceneNavigator.Instance.QuitApplication();
    }

    public void SelectGuideTab(int tabIndex)
    {
        PlayClick();
        if (contentCaraPakai != null) contentCaraPakai.SetActive(tabIndex == 0);
        if (contentPilarGizi != null) contentPilarGizi.SetActive(tabIndex == 1);
        if (contentStuntingAkg != null) contentStuntingAkg.SetActive(tabIndex == 2);

        SetTabVisual(tabCaraPakaiButton, tabCaraPakaiLabel, tabIndex == 0);
        SetTabVisual(tabPilarGiziButton, tabPilarGiziLabel, tabIndex == 1);
        SetTabVisual(tabStuntingAkgButton, tabStuntingAkgLabel, tabIndex == 2);
    }

    private void SetTabVisual(UnityEngine.UI.Button button, TMP_Text label, bool isActive)
    {
        if (button != null && button.targetGraphic != null)
            button.targetGraphic.color = isActive ? ActiveTabBg : InactiveTabBg;

        if (label != null)
            label.color = isActive ? ActiveTabText : InactiveTabText;
    }

    private void PlayClick()
    {
        if (AudioNarrationManager.HasInstance)
            AudioNarrationManager.Instance.PlayClickSFX();
    }
}
