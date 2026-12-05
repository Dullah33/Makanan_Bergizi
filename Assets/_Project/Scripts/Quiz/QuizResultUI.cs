using System.Text;
using UnityEngine;
using TMPro;

/// <summary>
/// Menampilkan hasil evaluasi skor kuis, rincian 6 zat gizi beserta statusnya, saran perbaikan menu, dan tombol aksi lanjutan.
/// </summary>
public class QuizResultUI : MonoBehaviour
{
    [Header("Score & Header")]
    [SerializeField] private TMP_Text profileHeaderText;
    [SerializeField] private TMP_Text scoreValueText;
    [SerializeField] private TMP_Text summaryTitleText;
    [SerializeField] private TMP_Text totalCaloriesText;
    [SerializeField] private UnityEngine.UI.Image scoreBadgeBackground;

    [Header("Rincian & Saran")]
    [SerializeField] private TMP_Text nutrientBreakdownText;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private TMP_Text disclaimerText;

    [Header("Tombol Navigasi Hasil")]
    [SerializeField] private UnityEngine.UI.Button retryQuizButton;
    [SerializeField] private UnityEngine.UI.Button changeCategoryButton;
    [SerializeField] private UnityEngine.UI.Button mainMenuButton;

    public UnityEngine.UI.Button RetryQuizButton => retryQuizButton;
    public UnityEngine.UI.Button ChangeCategoryButton => changeCategoryButton;
    public UnityEngine.UI.Button MainMenuButton => mainMenuButton;

    public void ShowResult(QuizEvaluationResult result)
    {
        if (result == null) return;

        if (profileHeaderText != null)
            profileHeaderText.text = $"Profil Sasaran: {result.profileName}";

        if (scoreValueText != null)
            scoreValueText.text = $"{result.finalScore}";

        if (summaryTitleText != null)
            summaryTitleText.text = result.summaryTitle;

        if (totalCaloriesText != null)
            totalCaloriesText.text = $"Total Energi: {result.totalCalories:F0} kkal  •  Keberagaman: {result.distinctGroupCount}/4 Kelompok";

        if (scoreBadgeBackground != null)
        {
            if (result.finalScore >= 85)
                scoreBadgeBackground.color = new Color(0.118f, 0.56f, 0.30f, 1f);
            else if (result.finalScore >= 60)
                scoreBadgeBackground.color = new Color(0.86f, 0.55f, 0.12f, 1f);
            else
                scoreBadgeBackground.color = new Color(0.78f, 0.24f, 0.22f, 1f);
        }

        if (nutrientBreakdownText != null)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < result.nutrientEvaluations.Count; i++)
            {
                NutrientEvaluation eval = result.nutrientEvaluations[i];
                string statusTag = FormatStatusRichText(eval.status);
                sb.AppendLine($"<b>{eval.nutrientName}:</b> {eval.actualValue:F1} {eval.unit}  <i>(Target {eval.targetRangeText})</i> — {statusTag}");
            }
            nutrientBreakdownText.text = sb.ToString().TrimEnd();
        }

        if (feedbackText != null)
            feedbackText.text = result.detailedFeedback;

        if (disclaimerText != null)
            disclaimerText.text = result.safetyDisclaimer;
    }

    private static string FormatStatusRichText(NutrientStatus status)
    {
        switch (status)
        {
            case NutrientStatus.Sesuai:
                return "<color=#1E7E48><b>[Sesuai]</b></color>";
            case NutrientStatus.Kurang:
                return "<color=#C0392B><b>[Kurang]</b></color>";
            case NutrientStatus.Berlebih:
                return "<color=#D35400><b>[Berlebih]</b></color>";
            default:
                return status.ToString();
        }
    }
}
