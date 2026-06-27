using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("=== Referensi UI ===")]
    public GameObject pauseMenuPanel; // Tarik Panel Pause utamamu ke sini
    public GameObject tombolKembaliDesa; // Tarik tombol Kembali ke Desa ke sini
    public GameObject tombolRetry; // Tarik tombol Retry ke sini

    [Header("=== Pengaturan Nama Scene ===")]
    public string namaSceneDesa = "SampleScene";
    public string namaSceneBattle = "BattleScene";
    public string namaSceneBattle2 = "BattleSceneRat";
    public string namaSceneMenu = "HomeMenu";

    private bool isPaused = false;

    private void Start()
    {
        // Pastikan menu pause selalu tertutup saat scene baru dimulai
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
    }

    private void Update()
    {
        // Tekan tombol ESC untuk membuka/menutup menu Pause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f; // Menghentikan waktu/animasi di dalam game

        // Pengecekan cerdas: Apakah kita sedang berada di BattleScene ATAU BattleSceneRat?
        string sceneSekarang = SceneManager.GetActiveScene().name;
        bool isDiBattle = (sceneSekarang == namaSceneBattle || sceneSekarang == namaSceneBattle2);

        // Aktifkan tombol hanya jika nilai isDiBattle = true
        if (tombolKembaliDesa != null) tombolKembaliDesa.SetActive(isDiBattle);
        if (tombolRetry != null) tombolRetry.SetActive(isDiBattle);
    }

    public void ResumeGame()
    {
        isPaused = false;
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f; // Kembalikan waktu agar game berjalan normal
    }

    // ==========================================
    // FUNGSI UNTUK TOMBOL-TOMBOL DI UI
    // ==========================================

    public void TombolKembaliKeDesa()
    {
        ResumeGame(); // Wajib! Kembalikan waktu menjadi normal sebelum pindah scene
        SceneManager.LoadScene(namaSceneDesa);
    }

    public void TombolRetry()
    {
        ResumeGame();
        // Memuat ulang scene yang sedang aktif saat ini
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void TombolKeluarMenu()
    {
        ResumeGame();
        SceneManager.LoadScene(namaSceneMenu);
    }

    public void TombolKeluarGame()
    {
        Debug.Log("Keluar dari Game!");
        Application.Quit();
    }
}