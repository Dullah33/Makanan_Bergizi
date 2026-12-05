using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ARCardSlideData
{
    public string slideTitle;
    [TextArea(2, 4)]
    public string slideDescription;
    [TextArea(1, 3)]
    public string foodExamples;
    public bool isStuntingKey;
    public AudioClip narrationClip;
    public FoodData linkedFood;
}

/// <summary>
/// Menyimpan metadata edukasi untuk sebuah kartu atau poster marker AR Vuforia.
/// </summary>
[CreateAssetMenu(fileName = "NewARCardData", menuName = "AR Isi Piringku/AR Card Data")]
public class ARCardData : ScriptableObject
{
    [Header("Informasi Utama Kartu")]
    public string cardTitle;
    [TextArea(2, 4)]
    public string description;
    [TextArea(1, 3)]
    public string foodExamples;
    public bool isStuntingKey;
    public AudioClip narrationClip;

    [Header("Daftar Slide Carousel (Opsional)")]
    public List<ARCardSlideData> slides = new List<ARCardSlideData>();
}
