using UnityEngine;
using Fungus;

public class NPCInteract : MonoBehaviour, IInteractable
{
    [Header("=== Pengaturan Fungus ===")]
    public Flowchart flowchartDialog;
    public string namaBlockDialog;

    [Header("=== Indikator Spacebar ===")]
    [Tooltip("Tarik GameObject gambar/teks 'Tekan Space' ke sini")]
    public GameObject indikatorSpace;
    [Tooltip("Jarak agar indikator muncul (samakan dengan Interaction Radius milik Player)")]
    public float jarakMuncul = 2f;

    // Menyimpan data player secara otomatis
    private CharacterStat player;

    private void Start()
    {
        // Mencari Player di dalam Scene secara otomatis tanpa perlu di-drag manual
        player = FindObjectOfType<CharacterStat>();
        
        // Pastikan indikator dimatikan saat game baru mulai
        if (indikatorSpace != null)
        {
            indikatorSpace.SetActive(false);
        }
    }

    private void Update()
    {
        // Pastikan player dan indikator tidak kosong
        if (player != null && indikatorSpace != null)
        {
            // Menghitung jarak antara NPC dan Player
            float jarak = Vector3.Distance(transform.position, player.transform.position);

            // Tampilkan indikator JIKA jarak dekat DAN player sedang tidak dalam mode dialog (canMove = true)
            if (jarak <= jarakMuncul && player.canMove)
            {
                indikatorSpace.SetActive(true);
            }
            else
            {
                indikatorSpace.SetActive(false);
            }
        }
    }

    // Fungsi yang dipanggil oleh CharacterStat saat menekan Space
    public void Interact(GameObject interactor)
    {
        if (flowchartDialog != null && flowchartDialog.HasBlock(namaBlockDialog))
        {
            // Sembunyikan indikator agar tidak mengganggu saat sedang ngobrol
            if (indikatorSpace != null)
            {
                indikatorSpace.SetActive(false);
            }

            CharacterStat playerStat = interactor.GetComponent<CharacterStat>();
            if (playerStat != null)
            {
                playerStat.canMove = false; 
            }

            flowchartDialog.ExecuteBlock(namaBlockDialog);
        }
    }
}

// ==========================================
// INTERFACE (WAJIB ADA DI BAWAH)
// ==========================================
public interface IInteractable
{
    void Interact(GameObject interactor);
}