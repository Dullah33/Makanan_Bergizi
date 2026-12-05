using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Mengatur navigasi carousel objek 3D di dalam satu kartu AR dan menyinkronkan info gizi serta indikator dot.
/// </summary>
public class ARFoodCarousel : MonoBehaviour
{
    [Serializable]
    public class CarouselItem
    {
        public string itemTitle;
        [TextArea(2, 4)] public string itemDescription;
        [TextArea(1, 2)] public string itemNutritionInfo;
        public bool isStuntingKey;
        public AudioClip narrationClip;
        public GameObject modelObject;
    }

    [SerializeField] private List<CarouselItem> items = new List<CarouselItem>();
    [SerializeField] private ARInfoManager infoManager;

    private int currentIndex = 0;

    public int ItemCount => items.Count;
    public int CurrentIndex => currentIndex;

    private void Start()
    {
        ApplyActiveSlide(notifyManager: false);
    }

    public void Next()
    {
        if (items.Count <= 1) return;
        currentIndex = (currentIndex + 1) % items.Count;
        ApplyActiveSlide(notifyManager: true);
    }

    public void Previous()
    {
        if (items.Count <= 1) return;
        currentIndex = (currentIndex - 1 + items.Count) % items.Count;
        ApplyActiveSlide(notifyManager: true);
    }

    public void ShowSlide(int index)
    {
        if (items.Count == 0) return;
        currentIndex = Mathf.Clamp(index, 0, items.Count - 1);
        ApplyActiveSlide(notifyManager: true);
    }

    public void RefreshCurrentSlide()
    {
        ApplyActiveSlide(notifyManager: true);
    }

    private void ApplyActiveSlide(bool notifyManager)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].modelObject != null)
                items[i].modelObject.SetActive(i == currentIndex);
        }

        if (notifyManager && infoManager != null && items.Count > 0)
        {
            CarouselItem active = items[currentIndex];
            infoManager.UpdateSlideInfo(
                active.itemTitle,
                active.itemDescription,
                active.itemNutritionInfo,
                active.isStuntingKey,
                active.narrationClip,
                currentIndex,
                items.Count);
        }
    }

    public CarouselItem GetCurrentItem()
    {
        if (items.Count == 0) return null;
        return items[Mathf.Clamp(currentIndex, 0, items.Count - 1)];
    }

    public void Configure(ARInfoManager manager, List<CarouselItem> carouselItems)
    {
        infoManager = manager;
        items = carouselItems ?? new List<CarouselItem>();
        currentIndex = 0;
        ApplyActiveSlide(notifyManager: false);
    }
}
