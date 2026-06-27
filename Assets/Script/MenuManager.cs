using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuManager : MonoBehaviour
{
   [Header("=== Pengaturan Scene ===")]
    // Ganti tulisan ini dengan nama scene desamu (harus sama persis huruf besar/kecilnya!)
    public string namaSceneMulai = "SampleScene"; 

    // Fungsi ini akan disambungkan ke tombol Start
    public void MulaiGame()
    {
        Debug.Log("Memuat Scene: " + namaSceneMulai);
        SceneManager.LoadScene(namaSceneMulai);
    }

    // Fungsi ini akan disambungkan ke tombol Exit
    public void KeluarGame()
    {
        Debug.Log("Game Ditutup!"); 
        
        // Perintah ini hanya akan bekerja saat game sudah di-build (di-export) menjadi .exe atau .apk
        Application.Quit(); 
    }
}
