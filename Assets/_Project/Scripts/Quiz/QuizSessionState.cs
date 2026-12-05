using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Menyimpan kategori sasaran utama dan sub-profil TargetProfileData yang sedang aktif pada sesi kuis.
/// </summary>
public class QuizSessionState : MonoBehaviour
{
    [Header("Daftar Profil Tersedia (7 Sub-Kategori)")]
    [SerializeField] private List<TargetProfileData> availableProfiles = new List<TargetProfileData>();

    [Header("State Sesi Aktif")]
    [SerializeField] private UserMainCategory selectedMainCategory = UserMainCategory.IbuHamil;
    [SerializeField] private TargetProfileData activeProfile;

    public event Action<TargetProfileData> OnProfileChanged;

    public UserMainCategory SelectedMainCategory => selectedMainCategory;
    public TargetProfileData ActiveProfile => activeProfile;
    public IReadOnlyList<TargetProfileData> AvailableProfiles => availableProfiles;

    private void Awake()
    {
        if (activeProfile == null && availableProfiles.Count > 0)
        {
            List<TargetProfileData> matching = GetProfilesForCategory(selectedMainCategory);
            activeProfile = matching.Count > 0 ? matching[0] : availableProfiles[0];
        }
    }

    public void SelectMainCategory(UserMainCategory category)
    {
        selectedMainCategory = category;
        List<TargetProfileData> matching = GetProfilesForCategory(category);
        if (matching.Count > 0)
        {
            SelectProfile(matching[0]);
        }
    }

    public void SelectProfile(TargetProfileData profile)
    {
        if (profile == null) return;
        selectedMainCategory = profile.mainCategory;
        activeProfile = profile;
        OnProfileChanged?.Invoke(activeProfile);
    }

    public List<TargetProfileData> GetProfilesForCategory(UserMainCategory category)
    {
        List<TargetProfileData> results = new List<TargetProfileData>();
        for (int i = 0; i < availableProfiles.Count; i++)
        {
            if (availableProfiles[i] != null && availableProfiles[i].mainCategory == category)
                results.Add(availableProfiles[i]);
        }
        return results;
    }

    public void SetAvailableProfiles(List<TargetProfileData> profiles)
    {
        availableProfiles = profiles ?? new List<TargetProfileData>();
    }
}
