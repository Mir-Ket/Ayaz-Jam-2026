using UnityEngine;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Ses Dosyaları (Audio Clips)")]
    public AudioClip backgroundMusic;
    public AudioClip clickSound;
    public AudioClip compressorSound;

    [Header("Ses Seviyesi Ayarları")]
    [Range(0f, 1f)] public float masterVolume = 0.7f;
    public float volumeStep = 0.1f; // N ve M tuşuna her basışta %10 değişim

    [Header("Ayrı Ayrı Ses Dengesi")]
    [Range(0f, 1f)] public float bgmVolume = 0.5f;
    [Range(0f, 1f)] public float clickVolume = 1f;
    [Range(0f, 1f)] public float compressorVolume = 0.8f;

    [Header("UI (Opsiyonel)")]
    public TextMeshProUGUI volumeText;

    private AudioSource bgmSource;
    private AudioSource sfxSource;
    private AudioSource compressorSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // 3 ayrı ses kaynağını otomatik oluştur (Inspector'dan tek tek eklemene gerek yok)
        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;

        compressorSource = gameObject.AddComponent<AudioSource>();
        compressorSource.loop = true;
        compressorSource.playOnAwake = false;

        ApplyVolumes();
    }

    private void Start()
    {
        // Arka plan müziğini başlat
        if (backgroundMusic != null)
        {
            bgmSource.clip = backgroundMusic;
            bgmSource.Play();
        }

        if (compressorSound != null)
        {
            compressorSource.clip = compressorSound;
        }
    }

    private void Update()
    {
        // N tuşu: Sesi yükselt
        if (IsVolumeUpPressed())
        {
            ChangeVolume(volumeStep);
        }

        // M tuşu: Sesi azalt
        if (IsVolumeDownPressed())
        {
            ChangeVolume(-volumeStep);
        }

        // Her sol tıkta tıklama sesi çal
        if (IsLeftClickPressed())
        {
            PlayClickSound();
        }

        // Kompresör açıksa sesini çal, kapalıysa kapat
        UpdateCompressorSound();
    }

    public void PlayClickSound()
    {
        if (clickSound != null)
        {
            // PlayOneShot sayesinde hızlı tıkladığında sesler birbirini kesmez
            sfxSource.PlayOneShot(clickSound, clickVolume);
        }
    }

    private void UpdateCompressorSound()
    {
        if (GameManager.Instance == null || compressorSound == null) return;

        bool shouldPlay = GameManager.Instance.isCompressorActive;

        if (shouldPlay && !compressorSource.isPlaying)
        {
            compressorSource.clip = compressorSound;
            compressorSource.Play();
        }
        else if (!shouldPlay && compressorSource.isPlaying)
        {
            compressorSource.Stop();
        }
    }

    public void ChangeVolume(float delta)
    {
        masterVolume = Mathf.Clamp01(masterVolume + delta);
        ApplyVolumes();
        Debug.Log($"Ses Seviyesi: %{Mathf.RoundToInt(masterVolume * 100)}");
    }

    private void ApplyVolumes()
    {
        AudioListener.volume = masterVolume;

        if (bgmSource != null) bgmSource.volume = bgmVolume;
        if (sfxSource != null) sfxSource.volume = clickVolume;
        if (compressorSource != null) compressorSource.volume = compressorVolume;

        if (volumeText != null)
            volumeText.text = $"Ses: %{Mathf.RoundToInt(masterVolume * 100)}";
    }

    private bool IsLeftClickPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }

    private bool IsVolumeUpPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.nKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.N);
#endif
    }

    private bool IsVolumeDownPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.M);
#endif
    }
}