using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BackgroundMusic : MonoBehaviour
{
    [Header("=== Music Settings ===")]
    [Tooltip("Tarik file audio/musik (MP3/WAV/OGG) kamu ke sini.")]
    [SerializeField] private AudioClip musicClip;

    [Header("=== Volume Control ===")]
    [Tooltip("Atur volume musik (0 = senyap, 1 = paling keras).")]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.5f;

    private AudioSource audioSource;

    private void Awake()
    {
        // Mengambil komponen AudioSource pada GameObject ini
        audioSource = GetComponent<AudioSource>();
        
        // Konfigurasi AudioSource otomatis via kode agar aman dari kelalaian setup di Unity
        audioSource.clip = musicClip;
        audioSource.loop = true;          // Mengaktifkan fitur looping (berputar terus)
        audioSource.playOnAwake = true;   // Musik langsung berputar saat game dimulai
        audioSource.volume = volume;      // Set volume awal
    }

    private void Start()
    {
        // Jalankan musik jika clip tidak kosong
        if (musicClip != null)
        {
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("[BackgroundMusic] File musik belum dimasukkan ke dalam slot Inspector!");
        }
    }

    private void Update()
    {
        // Sinkronisasi volume secara real-time. 
        // Jika kamu menggeser slider volume di Inspector saat game berjalan, suaranya akan langsung berubah.
        if (audioSource != null && audioSource.volume != volume)
        {
            audioSource.volume = volume;
        }
    }

    /// <summary>
    /// Fungsi publik untuk mengubah volume dari script lain.
    /// Sangat berguna jika nanti kamu ingin menyambungkannya dengan UI Slider di menu Settings.
    /// </summary>
    /// <param name="newVolume">Nilai volume baru antara 0.0 sampai 1.0</param>
    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        if (audioSource != null)
        {
            audioSource.volume = volume;
        }
    }
}