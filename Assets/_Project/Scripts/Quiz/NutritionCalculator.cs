using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public enum NutrientStatus
{
    Kurang,
    Sesuai,
    Berlebih
}

[Serializable]
public struct NutrientEvaluation
{
    public string nutrientName;
    public float actualValue;
    public string unit;
    public string targetRangeText;
    public NutrientStatus status;
}

public class QuizEvaluationResult
{
    public int finalScore;
    public float totalCalories;
    public float totalProtein;
    public float totalIron;
    public float totalCalcium;
    public float totalFat;
    public float totalCarbohydrate;
    public int distinctGroupCount;
    public string profileName;
    public string summaryTitle;
    public string detailedFeedback;
    public string safetyDisclaimer;
    public List<NutrientEvaluation> nutrientEvaluations = new List<NutrientEvaluation>();
}

/// <summary>
/// Menghitung akumulasi zat gizi seluruh makanan di piring, mengevaluasi status kecukupan, dan memberi skor edukatif (0-100).
/// </summary>
public class NutritionCalculator : MonoBehaviour
{
    public QuizEvaluationResult EvaluatePlate(List<PlateFoodEntry> entries, TargetProfileData target)
    {
        QuizEvaluationResult res = new QuizEvaluationResult();
        if (entries == null || target == null)
        {
            res.summaryTitle = "Data Tidak Lengkap";
            res.detailedFeedback = "Pilih profil sasaran dan tambahkan bahan makanan terlebih dahulu.";
            return res;
        }

        res.profileName = target.profileName;
        HashSet<FoodCategory> distinctGroups = new HashSet<FoodCategory>();

        for (int i = 0; i < entries.Count; i++)
        {
            PlateFoodEntry entry = entries[i];
            if (entry == null || entry.food == null || entry.portionCount <= 0) continue;

            int p = entry.portionCount;
            res.totalCalories += entry.food.calories * p;
            res.totalProtein += entry.food.protein * p;
            res.totalIron += entry.food.iron * p;
            res.totalCalcium += entry.food.calcium * p;
            res.totalFat += entry.food.fat * p;
            res.totalCarbohydrate += entry.food.carbohydrate * p;
            distinctGroups.Add(entry.food.foodCategory);
        }

        res.distinctGroupCount = distinctGroups.Count;

        // Evaluasi status Kurang / Sesuai / Berlebih untuk 6 zat gizi utama
        NutrientStatus calStatus = EvaluateRange(res.totalCalories, target.minCalories, target.maxCalories);
        NutrientStatus proStatus = EvaluateRange(res.totalProtein, target.minProtein, target.maxProtein);
        NutrientStatus ironStatus = EvaluateRange(res.totalIron, target.minIron, target.maxIron);
        NutrientStatus caStatus = EvaluateRange(res.totalCalcium, target.minCalcium, target.maxCalcium);
        NutrientStatus carbStatus = EvaluateRange(res.totalCarbohydrate, target.minCarbohydrate, target.maxCarbohydrate);
        NutrientStatus fatStatus = EvaluateRange(res.totalFat, target.minFat, target.maxFat);

        res.nutrientEvaluations.Add(new NutrientEvaluation
        {
            nutrientName = "Energi / Kalori",
            actualValue = res.totalCalories,
            unit = "kkal",
            targetRangeText = $"{target.minCalories:F0}-{target.maxCalories:F0} kkal",
            status = calStatus
        });
        res.nutrientEvaluations.Add(new NutrientEvaluation
        {
            nutrientName = "Protein",
            actualValue = res.totalProtein,
            unit = "g",
            targetRangeText = $"{target.minProtein:F1}-{target.maxProtein:F1} g",
            status = proStatus
        });
        res.nutrientEvaluations.Add(new NutrientEvaluation
        {
            nutrientName = "Zat Besi (Fe)",
            actualValue = res.totalIron,
            unit = "mg",
            targetRangeText = $"{target.minIron:F1}-{target.maxIron:F1} mg",
            status = ironStatus
        });
        res.nutrientEvaluations.Add(new NutrientEvaluation
        {
            nutrientName = "Kalsium (Ca)",
            actualValue = res.totalCalcium,
            unit = "mg",
            targetRangeText = $"{target.minCalcium:F0}-{target.maxCalcium:F0} mg",
            status = caStatus
        });
        res.nutrientEvaluations.Add(new NutrientEvaluation
        {
            nutrientName = "Karbohidrat",
            actualValue = res.totalCarbohydrate,
            unit = "g",
            targetRangeText = $"{target.minCarbohydrate:F0}-{target.maxCarbohydrate:F0} g",
            status = carbStatus
        });
        res.nutrientEvaluations.Add(new NutrientEvaluation
        {
            nutrientName = "Lemak",
            actualValue = res.totalFat,
            unit = "g",
            targetRangeText = $"{target.minFat:F0}-{target.maxFat:F0} g",
            status = fatStatus
        });

        float score = 0f;
        StringBuilder advice = new StringBuilder();

        // 1. Kesesuaian Kalori (Bobot 25%)
        if (calStatus == NutrientStatus.Sesuai)
        {
            score += 25f;
        }
        else if (calStatus == NutrientStatus.Kurang)
        {
            float ratio = target.minCalories > 0f ? res.totalCalories / target.minCalories : 0f;
            score += Mathf.Clamp(ratio * 25f, 0f, 20f);
            advice.AppendLine($"• Kalori masih kurang ({res.totalCalories:F0} dari target {target.minCalories:F0}–{target.maxCalories:F0} kkal). Tambahkan porsi makanan pokok (nasi/jagung/kentang) atau lauk.");
        }
        else
        {
            score += 15f;
            advice.AppendLine($"• Kalori berlebih ({res.totalCalories:F0} kkal, batas {target.maxCalories:F0} kkal). Kurangi jumlah porsi karbohidrat atau lemak agar seimbang.");
        }

        // 2. Kecukupan Protein (Bobot 25%)
        if (proStatus == NutrientStatus.Sesuai)
        {
            score += 25f;
        }
        else if (proStatus == NutrientStatus.Kurang)
        {
            float ratio = target.minProtein > 0f ? res.totalProtein / target.minProtein : 0f;
            score += Mathf.Clamp(ratio * 25f, 0f, 20f);
            advice.AppendLine($"• Protein masih kurang ({res.totalProtein:F1} g dari min {target.minProtein:F1} g). Tambahkan protein hewani (telur, ikan kembung, ayam) atau tempe untuk cegah stunting.");
        }
        else
        {
            score += 20f;
            advice.AppendLine($"• Protein cukup tinggi ({res.totalProtein:F1} g). Sesuaikan kembali porsi lauk agar seimbang dengan sayur dan buah.");
        }

        // 3. Kecukupan Zat Besi (Bobot 15%)
        if (ironStatus == NutrientStatus.Sesuai)
        {
            score += 15f;
        }
        else if (ironStatus == NutrientStatus.Kurang)
        {
            float ratio = target.minIron > 0f ? res.totalIron / target.minIron : 0f;
            score += Mathf.Clamp(ratio * 15f, 0f, 12f);
            advice.AppendLine($"• Zat besi masih rendah ({res.totalIron:F1} mg dari min {target.minIron:F1} mg). Tambahkan bayam, tempe, atau ikan kembung.");
        }
        else
        {
            score += 13f;
        }

        // 4. Kecukupan Kalsium (Bobot 20%)
        if (caStatus == NutrientStatus.Sesuai)
        {
            score += 20f;
        }
        else if (caStatus == NutrientStatus.Kurang)
        {
            float ratio = target.minCalcium > 0f ? res.totalCalcium / target.minCalcium : 0f;
            score += Mathf.Clamp(ratio * 20f, 0f, 16f);
            advice.AppendLine($"• Kalsium masih kurang ({res.totalCalcium:F0} mg dari min {target.minCalcium:F0} mg). Tambahkan tahu putih, bayam, atau jeruk manis.");
        }
        else
        {
            score += 17f;
        }

        // 5. Keberagaman 4 Kelompok Pangan Isi Piringku (Bobot 15%)
        score += (distinctGroups.Count / 4f) * 15f;
        if (distinctGroups.Count < 4)
        {
            List<string> missingGroups = new List<string>();
            if (!distinctGroups.Contains(FoodCategory.Karbohidrat)) missingGroups.Add("Karbohidrat");
            if (!distinctGroups.Contains(FoodCategory.Protein)) missingGroups.Add("Protein");
            if (!distinctGroups.Contains(FoodCategory.Sayuran)) missingGroups.Add("Sayuran");
            if (!distinctGroups.Contains(FoodCategory.Buah)) missingGroups.Add("Buah");
            advice.AppendLine($"• Keberagaman piring baru {distinctGroups.Count}/4 kelompok pangan. Belum ada: {string.Join(", ", missingGroups)}.");
        }

        if (carbStatus == NutrientStatus.Berlebih)
            advice.AppendLine($"• Karbohidrat cenderung berlebih ({res.totalCarbohydrate:F1} g). Pertahankan porsi 1/3 piring saja.");
        if (fatStatus == NutrientStatus.Berlebih)
            advice.AppendLine($"• Lemak cenderung berlebih ({res.totalFat:F1} g). Seimbangkan dengan sayuran dan buah segar.");

        res.finalScore = Mathf.RoundToInt(Mathf.Clamp(score, 0f, 100f));

        if (res.finalScore >= 85)
            res.summaryTitle = "Komposisi Gizi Sangat Baik!";
        else if (res.finalScore >= 60)
            res.summaryTitle = "Cukup Baik, Perlu Sedikit Penyesuaian";
        else
            res.summaryTitle = "Menu Belum Seimbang, Yuk Perbaiki!";

        if (!string.IsNullOrEmpty(target.textureOrSafetyNote))
            advice.AppendLine($"\nCatatan ({target.subCategoryLabel}): {target.textureOrSafetyNote}");

        res.detailedFeedback = advice.Length > 0
            ? advice.ToString().TrimEnd()
            : "Seluruh komponen gizi utama dan 4 kelompok pangan Isi Piringku sudah terpenuhi dengan baik!";

        res.safetyDisclaimer =
            "Catatan Edukasi: Skor dan evaluasi ini adalah simulasi pembelajaran komposisi menu, bukan alat diagnosis medis. " +
            "Bila balita atau ibu hamil mengalami gangguan pertumbuhan/gizi, segera konsultasikan ke dokter, bidan, atau ahli gizi di Puskesmas/Posyandu.";

        return res;
    }

    private static NutrientStatus EvaluateRange(float value, float minVal, float maxVal)
    {
        if (value < minVal) return NutrientStatus.Kurang;
        if (maxVal > 0f && value > maxVal) return NutrientStatus.Berlebih;
        return NutrientStatus.Sesuai;
    }
}
