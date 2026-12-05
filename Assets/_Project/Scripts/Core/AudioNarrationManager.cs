using UnityEngine;

/// <summary>
/// Pengelola audio narasi edukasi AR dan efek suara interaksi UI/kuis (Singleton DontDestroyOnLoad).
/// </summary>
public class AudioNarrationManager : MonoBehaviour
{
    private static AudioNarrationManager instance;

    public static bool HasInstance => instance != null;

    public static AudioNarrationManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<AudioNarrationManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject(nameof(AudioNarrationManager));
                    instance = go.AddComponent<AudioNarrationManager>();
                }
            }
            return instance;
        }
    }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource narrationSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Default SFX Clips")]
    [SerializeField] private AudioClip clickSfx;
    [SerializeField] private AudioClip dropSfx;
    [SerializeField] private AudioClip successSfx;
    [SerializeField] private AudioClip warningSfx;

    public bool IsNarrationPlaying => narrationSource != null && narrationSource.isPlaying;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        EnsureAudioSources();
    }

    private void EnsureAudioSources()
    {
        if (narrationSource == null)
        {
            narrationSource = gameObject.AddComponent<AudioSource>();
            narrationSource.playOnAwake = false;
            narrationSource.loop = false;
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
        }
    }

    public void PlayNarration(AudioClip clip)
    {
        if (clip == null) return;
        EnsureAudioSources();
        narrationSource.Stop();
        narrationSource.clip = clip;
        narrationSource.Play();
    }

    public void StopNarration()
    {
        if (narrationSource != null && narrationSource.isPlaying)
        {
            narrationSource.Stop();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        EnsureAudioSources();
        sfxSource.PlayOneShot(clip);
    }

    public void PlayClickSFX() => PlaySFX(clickSfx);
    public void PlayDropSFX() => PlaySFX(dropSfx);
    public void PlaySuccessSFX() => PlaySFX(successSfx);
    public void PlayWarningSFX() => PlaySFX(warningSfx);
}
