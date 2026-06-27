using UnityEngine;
using UnityEngine.SceneManagement; // Wajib ditambahkan agar bisa pindah scene
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class CharacterStat : MonoBehaviour
{
    // ==========================================
    // IDENTITAS & STATUS PEMAIN
    // ==========================================
    [Header("=== Identitas Pemain ===")]
    public string playerName = "Valor Knight";
    public int level = 1;
    public int currentExp = 0;
    public int expToNextLevel = 100; 
    public int currentGold = 0;
    public int maxHP = 100;
    public int currentHP;
    public int attackDamage = 15;
    public int maxArmor = 50;
    public int currentArmor;
    // --- TAMBAHKAN INI di paling atas, di bawah header lainnya ---
    [Header("=== Status Pertarungan ===")]
    public static string lastDefeatedEnemy = ""; // Variabel 'Brankas' untuk menyimpan nama musuh

    [Header("=== Inventory / Item ===")]
    public int jumlahPotion = 3;   // Jumlah potion awal
    public int nilaiHeal = 40;     // Berapa HP yang dipulihkan 1 potion
    [SerializeField] private Animator animator;

    [Header("=== UI Display (HUD) ===")]
    public TMPro.TextMeshProUGUI teksNamaPemain;
    public TMPro.TextMeshProUGUI teksLevel;
    public TMPro.TextMeshProUGUI teksGold;
    public TMPro.TextMeshProUGUI teksEXP; // Format: "EXP: 50/100"
    public UnityEngine.UI.Slider expSlider;
    // ==========================================
    // KONTROL & INTERAKSI
    // ==========================================
    [Header("=== Interaksi ===")]
    public bool canMove = true; 
    public float interactionRadius = 2f; 
    public LayerMask interactableLayer; 

    [Header("=== Parameter Animasi ===")]
    public string namaParameterJalan = "isRunning";

    [Header("=== Cutscene Transisi ===")]
    public bool isAutoWalking = false; // Status apakah sedang jalan otomatis
    public string namaSceneBattle = "BattleScene"; // Nama scene pertarungan
    public string namaSceneBattleRat = "BattleSceneRat"; // Untuk Rat
    public bool isFungusCutscene = false;

    [Header("=== Quest System (Antar Scene) ===")]
    public static bool isSlimeDefeated = false; // Ingatan permanen antar scene
    public static bool isRatDefeated = false;
    public string namaSceneAwal = "SampleScene"; // GANTI NAMA INI DENGAN NAMA SCENE DESAMU

    [Header("=== Harga Toko (Shop) ===")]
    public int hargaUpgradeHP = 400;     // UBAH JADI 400
    public int hargaUpgradeAtk = 300;    // UBAH JADI 300
    public int hargaUpgradeArmor = 350;  // UBAH JADI 350
    
    [Header("=== UI Reward Quest (Scene Awal) ===")]
    public GameObject panelRewardQuest;
    public TMPro.TextMeshProUGUI teksRewardQuest;
    // ==========================================
    // MEMORI STATIS (ABADI ANTAR SCENE)
    // ==========================================
    private static int s_Level = 1;
    private static int s_Exp = 0;
    private static int s_Gold = 0;
    private static int s_MaxHP = 100;
    private static int s_CurrentHP = 100;
    private static int s_AttackDamage = 15;
    private static int s_MaxArmor = 50;
    private static int s_CurrentArmor = 50;
    private static int s_JumlahPotion = 3;
    private static int s_HargaUpgradeHP = 400;
    private static int s_HargaUpgradeAtk = 300;
    private static int s_HargaUpgradeArmor = 350;
    private static bool isDataSaved = false; // Penanda apakah sudah ada data tersimpan
    // ==========================================
    // PENGATURAN PERGERAKAN 2D
    // ==========================================
    [Header("=== Pergerakan ===")]
    public float moveSpeed = 6f;
    public float jumpForce = 10f;
    public float gravity = -25f;

    private CharacterController cc;
    private Vector3 velocity;

[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStaticVariables()
    {
        isSlimeDefeated = false;
        isRatDefeated = false;
        isDataSaved = false;
        s_Level = 1;
        s_Exp = 0;
        s_Gold = 0;
        s_MaxHP = 100;
        s_CurrentHP = 100;
        s_AttackDamage = 15;
        s_MaxArmor = 50;
        s_CurrentArmor = 50;
        s_JumlahPotion = 3;
        s_HargaUpgradeHP = 400;
        s_HargaUpgradeAtk = 300;
        s_HargaUpgradeArmor = 350;
    }

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    private void Start()
    {
        if (!isDataSaved)
        {
            currentHP = maxHP;
            currentArmor = maxArmor;
            SaveToStatic();
            isDataSaved = true;
        }
        else
        {
            LoadFromStatic();
        }

        if (panelRewardQuest != null) panelRewardQuest.SetActive(false);

        // ========================================================
        // SISTEM SPAWN & CUTSCENE DI DESA
        // ========================================================
        if (SceneManager.GetActiveScene().name == namaSceneAwal)
        {
            // 1. JIKA BARU MENANG LAWAN SLIME
            if (isSlimeDefeated)
            {
                canMove = false; 
                GameObject titikSpawn = GameObject.Find("SpawnPoint_NPC1");
                if (titikSpawn != null) transform.position = titikSpawn.transform.position;

                Fungus.Flowchart.BroadcastFungusMessage("CutscenePulang");
            }
            // 2. JIKA BARU MENANG LAWAN RAT
            else if (isRatDefeated) // <-- SEKARANG MEMAKAI BOOLEAN INI
            {
                canMove = false; 
                GameObject spawnPoint = GameObject.Find("SpawnPoint_NPC2");
                if (spawnPoint != null) transform.position = spawnPoint.transform.position;
                
                StartCoroutine(TriggerDialogLapor());
            }
        }
        
        UpdateUIHUD();
    }

    public void UpdateUIHUD()
    {
        if (teksNamaPemain != null) teksNamaPemain.text = playerName;
        if (teksLevel != null) teksLevel.text = "LVL: " + level;
        if (teksGold != null) teksGold.text = "GOLD: " + currentGold;
        if (teksEXP != null) teksEXP.text = currentExp + " / " + expToNextLevel;
        if (expSlider != null) expSlider.value = (float)currentExp / expToNextLevel;
    }
    public void SaveToStatic()
    {
        s_Level = level;
        s_Exp = currentExp;
        s_Gold = currentGold;
        s_MaxHP = maxHP;
        s_CurrentHP = currentHP;
        s_AttackDamage = attackDamage;
        s_MaxArmor = maxArmor;
        s_CurrentArmor = currentArmor;
        s_JumlahPotion = jumlahPotion;
        s_HargaUpgradeHP = hargaUpgradeHP;
        s_HargaUpgradeAtk = hargaUpgradeAtk;
        s_HargaUpgradeArmor = hargaUpgradeArmor;
    }

    // Fungsi Penarik Data dari Memori Abadi
    public void LoadFromStatic()
    {
        level = s_Level;
        currentExp = s_Exp;
        currentGold = s_Gold;
        maxHP = s_MaxHP;
        currentHP = s_CurrentHP;
        attackDamage = s_AttackDamage;
        maxArmor = s_MaxArmor;
        currentArmor = s_CurrentArmor;
        jumlahPotion = s_JumlahPotion;
        hargaUpgradeHP = s_HargaUpgradeHP;
        hargaUpgradeAtk = s_HargaUpgradeAtk;
        hargaUpgradeArmor = s_HargaUpgradeArmor;
    }
    
    private void Update()
    {
        // 1. GRAVITASI
        if (cc.isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f; 
        }
        else
        {
            velocity.y += gravity * Time.deltaTime; 
        }

        float moveInput = 0f;

        // 2. KONTROL PERGERAKAN (MANUAL VS OTOMATIS)
        if (isAutoWalking)
        {
            // Jika sedang cutscene, paksa karakter jalan ke kanan
            moveInput = 1f; 
        }
        else if (canMove)
        {
            // Input Manual Player
            if (Input.GetKey(KeyCode.A)) moveInput = -1f; 
            if (Input.GetKey(KeyCode.D)) moveInput = 1f;  

            if (Input.GetKeyDown(KeyCode.W) && cc.isGrounded)
            {
                velocity.y = jumpForce;
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                CariObjekInteraksi();
            }
        }
        if (Time.timeScale == 0f) return; 

        // Sisa kodemu yang lama tetap di bawahnya...
        if (cc.isGrounded && velocity.y < 0f) velocity.y = -2f; 
        else velocity.y += gravity * Time.deltaTime; 

        if (isFungusCutscene)
        {
            cc.Move(new Vector3(0, velocity.y, 0) * Time.deltaTime);
            return; 
        }
        // 3. FLIP KARAKTER
        if (moveInput != 0f)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Sign(moveInput) * Mathf.Abs(scale.x);
            transform.localScale = scale;
        }

        // 4. EKSEKUSI GERAKAN
        Vector3 finalMove = new Vector3(moveInput * moveSpeed, velocity.y, 0f);
        cc.Move(finalMove * Time.deltaTime);

        // 5. ANIMASI
        if (moveInput != 0f)    
            animator.SetBool("isRunning", true);    
        else    
            animator.SetBool("isRunning", false); 
    }
    public void TerimaSerangan(int damage)
    {
        // Jika masih punya armor
        if (currentArmor > 0)
        {
            if (damage <= currentArmor)
            {
                currentArmor -= damage; // Armor menahan semua damage
                Debug.Log($"Armor menahan serangan! Sisa Armor: {currentArmor}");
            }
            else
            {
                int sisaDamage = damage - currentArmor; // Hitung sisa damage yang tembus
                currentArmor = 0; // Armor hancur
                currentHP -= sisaDamage; // Sisa damage masuk ke HP
                Debug.Log($"Armor hancur! Sisa damage {sisaDamage} masuk ke HP. Sisa HP: {currentHP}");
            }
        }
        else
        {
            // Jika armor sudah habis, damage langsung ke HP
            currentHP -= damage;
            Debug.Log($"Terkena serangan langsung! Sisa HP: {currentHP}");
        }

        // Pastikan HP tidak tembus ke angka minus
        if (currentHP < 0) currentHP = 0;
        // --- TAMBAHKAN INI AGAR HP TERUPDATE SAAT TERKENA HIT ---
        SaveToStatic();
    }
    private void CariObjekInteraksi()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, interactionRadius, interactableLayer);
        if (hits.Length > 0)
        {
            IInteractable interactable = hits[0].GetComponent<IInteractable>();
            if (interactable != null)
            {
                interactable.Interact(gameObject);
            }
        }
    }

    public void SetCanMove(bool value)
    {
        canMove = value;
        if (!canMove) 
        {
            animator.SetBool("isRunning", false); 
        }
    }

    // FUNGSI BARU: Dipanggil oleh Fungus saat dialog selesai
    public void MulaiJalanOtomatis()
    {
        canMove = false;       // Matikan kontrol keyboard
        isAutoWalking = true;  // Nyalakan jalan otomatis ke kanan

    } 
    public void TambahReward(int expDapat, int goldDapat)
    {
        currentGold += goldDapat;
        currentExp += expDapat;
        Debug.Log($"Mendapat {expDapat} EXP dan {goldDapat} Gold!");

        // Cek apakah EXP sudah melewati batas untuk naik level
        if (currentExp >= expToNextLevel)
        {
            LevelUp();
        }
        UpdateUIHUD();
        SaveToStatic();
    }

    private void LevelUp()
    {
      // Gunakan 'while' agar jika EXP sangat banyak, level bisa naik berkali-kali sekaligus
        while (currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel; // Kurangi EXP dengan syarat naik level saat ini
            level++; 
            
            // Tingkatkan kesulitan naik level berikutnya (misal: naik 1.5x lipat)
            expToNextLevel = Mathf.RoundToInt(expToNextLevel * 1.5f);

            // Tambah status pemain
            maxHP += 20;
            attackDamage += 5;
            maxArmor += 10;
            
            currentHP = maxHP; // Full heal saat naik level
            currentArmor = maxArmor;

            Debug.Log("Level Naik ke: " + level);
        }

        if (animator != null) animator.SetTrigger("isLevelUp");
        
        // PENTING: Update tampilan UI setelah naik level
        UpdateUIHUD(); 
        SaveToStatic();
    }
    // FUNGSI BARU: Mendeteksi saat karakter menabrak musuh (Slime)
    // FUNGSI BARU: Mendeteksi tabrakan dengan musuh ATAU titik berhenti
    private void OnTriggerEnter(Collider other)
    {
        // 1. Jika menabrak musuh di World Map
        if (isAutoWalking && (other.CompareTag("Enemy") || other.CompareTag("Enemy2")))
        {
            if (SceneManager.GetActiveScene().name != namaSceneBattle && 
                SceneManager.GetActiveScene().name != namaSceneBattleRat)
            {
                isAutoWalking = false;
                
                // Tentukan scene mana yang dituju berdasarkan tag
                string sceneTujuan = (other.CompareTag("Enemy")) ? namaSceneBattle : namaSceneBattleRat;
                
                Debug.Log("Menyentuh musuh! Berpindah ke " + sceneTujuan);
                SceneManager.LoadScene(sceneTujuan);
            }
        }
        // 2. Jika menabrak titik berhenti (StopWalk)
        else if (isAutoWalking && other.CompareTag("StopWalk"))
        {
            isAutoWalking = false;
            canMove = false;

            // Logika pesan dinamis berdasarkan scene saat ini
            string sceneAktif = SceneManager.GetActiveScene().name;
            string pesanDialog = (sceneAktif == namaSceneBattleRat) ? "MulaiDialogRat" : "MulaiDialogSlime";

            Fungus.Flowchart.BroadcastFungusMessage(pesanDialog);
        }
    }
    // Dipanggil oleh Fungus setelah dialog NPC memuji selesai
    public void BeriRewardQuest()
    {
        if (panelRewardQuest != null) panelRewardQuest.SetActive(true);
        if (teksRewardQuest != null) teksRewardQuest.text = "REWARD MISSION:\n+ 300 EXP\n+ 1000 Gold";
        
        TambahReward(300, 1000); // Beri ekstra hadiah!
        isSlimeDefeated = false; // Reset misi agar tidak berulang terus

        SaveToStatic();
    }

    public void BeriRewardRat()
    {
        if (panelRewardQuest != null) panelRewardQuest.SetActive(true);
        if (teksRewardQuest != null) teksRewardQuest.text = "REWARD MISSION:\n+ 500 EXP\n+ 2000 Gold"; // Hadiah lebih besar!
        
        TambahReward(500, 2000); 
        isRatDefeated = false; // Reset misi Rat agar tidak teleport terus saat masuk desa

        SaveToStatic();
    }
    // Dipanggil oleh tombol "OK" di Panel Reward Quest (Scene Awal)
    public void TutupRewardQuest()
    {
        if (panelRewardQuest != null) panelRewardQuest.SetActive(false);
        canMove = true; // Pemain bisa jalan lagi
    }

    IEnumerator TriggerDialogLapor()
    {
        yield return new WaitForSeconds(0.5f); // Tunggu sebentar agar scene stabil
        Fungus.Flowchart.BroadcastFungusMessage("LaporNPC2"); // Pastikan ada blok ini di Fungus
    }
}