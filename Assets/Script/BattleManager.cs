using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Untuk mengatur teks UI

public enum BattleState { START, PLAYERTURN, ENEMYTURN, WON, LOST }

public class BattleManager : MonoBehaviour
{
    public BattleState state;
    public string namaMusuh; // Isi "Slime" atau "Rat" di Inspector
    [Header("=== Data Pertarungan ===")]
    public CharacterStat playerStat; // Tarik karakter player ke sini
    public EnemyData enemyData;      // Tarik file 'SlimeData' ke sini
    public Animator playerAnimator; // Tarik Animator Player di Arena ke sini
    public Animator enemyAnimator;  // Tarik Animator SlimeEnemy di Arena ke sini
    private int currentEnemyHP;
    private int currentEnemyArmor;

    [Header("=== UI Game Over ===")]
    public GameObject gameOverPanel;

    [Header("=== UI Reference ===")]
    public GameObject battleHUD; // Tarik objek 'BattleHUD' ke sini
    public TextMeshProUGUI teksDialog;
    public Slider playerHPBar;    // Tarik 'Slider_PlayerHP'
    public Slider playerArmorBar; // Tarik 'Slider_PlayerArmor'
    public Slider enemyHPBar;     // Tarik 'Slider_EnemyHP'
    public GameObject rewardPanel; 
    public TextMeshProUGUI teksReward;
    public TextMeshProUGUI teksJumlahPotion;
    private void Start()
    {
        state = BattleState.START;
        StartCoroutine(SetupArena());
    }

    private IEnumerator SetupArena()
    {
        currentEnemyHP = enemyData.maxHP;

        // Setup Nilai Maksimal Slider
        playerHPBar.maxValue = playerStat.maxHP;
        playerArmorBar.maxValue = playerStat.maxArmor;
        enemyHPBar.maxValue = enemyData.maxHP;

        UpdateUIBars(); // Segarkan tampilan bar
        UpdateUITeksPotion();
        teksDialog.text = $"A {enemyData.namaMusuh} appears!";
        yield return new WaitForSeconds(2f);

        state = BattleState.PLAYERTURN;
        teksDialog.text = "Your turn! What will you do?";
    }
 public void MulaiPertarungan()
    {
        battleHUD.SetActive(true); // Munculkan semua UI (Bars, Tombol, Teks)
        state = BattleState.START;
        StartCoroutine(SetupArena());
    }
    private void GiliranPlayer()
    {
        teksDialog.text = "Your turn! What will you do?";
    }

    // FUNGSI INI DISAMBUNGKAN KE TOMBOL "ATTACK" DI UI UNITY
    public void TombolSerang()
    {
        if (state != BattleState.PLAYERTURN) return; 

        // KUNCI LANGSUNG! Ubah state saat itu juga agar tidak bisa di-spam
        state = BattleState.ENEMYTURN; 
        
        StartCoroutine(ProsesPlayerMenyerang());
    }

    private IEnumerator ProsesPlayerMenyerang()
    {
        // 1. Pemicu Animasi Menyerang milik Player
        if (playerAnimator != null) playerAnimator.SetTrigger("isAttacking");

        teksDialog.text = $"You attack! It deals {playerStat.attackDamage} damage!";
        yield return new WaitForSeconds(0.5f); // Jeda singkat agar animasi serang berjalan dulu sebelum musuh bereaksi

        // 2. Pemicu Animasi Terkena Serangan (Hit) milik Musuh
        if (enemyAnimator != null) enemyAnimator.SetTrigger("isHit");

        currentEnemyHP -= playerStat.attackDamage;
        if (currentEnemyHP < 0) currentEnemyHP = 0;

        UpdateUIBars(); 
        yield return new WaitForSeconds(1.0f); // Sisa waktu tunggu Coroutine sebelumnya

        if (currentEnemyHP == 0)
        {
            // 3. Pemicu Animasi Mati milik Musuh
            if (enemyAnimator != null) enemyAnimator.SetTrigger("isDead");
            
            state = BattleState.WON;
            AkhiriPertarungan();
        }
        else
        {
            state = BattleState.ENEMYTURN;
            StartCoroutine(GiliranMusuh());
        }
    }

    private IEnumerator GiliranMusuh()
    {
       teksDialog.text = $"{enemyData.namaMusuh} attacks!";
        
        // 1. Pemicu Animasi Menyerang milik Musuh
        if (enemyAnimator != null) enemyAnimator.SetTrigger("isAttacking");
        
        yield return new WaitForSeconds(0.5f);

        // 2. Pemicu Animasi Terkena Serangan (Hit) milik Player
        if (playerAnimator != null) playerAnimator.SetTrigger("isHit");

        playerStat.TerimaSerangan(enemyData.attackDamage);
        UpdateUIBars(); 
        
        teksDialog.text = $"You are hit!";
        yield return new WaitForSeconds(1.5f);

        if (playerStat.currentHP <= 0)
        {
            // 3. Pemicu Animasi Mati milik Player
            if (playerAnimator != null) playerAnimator.SetTrigger("isDead");
            
            state = BattleState.LOST;
            AkhiriPertarungan();
        }
        else
        {
            state = BattleState.PLAYERTURN;
            GiliranPlayer();
        }
    }

    private void AkhiriPertarungan()
    {
        if (state == BattleState.WON)
        {
            if (battleHUD != null) battleHUD.SetActive(false);
            if (rewardPanel != null) rewardPanel.SetActive(true);

            if (teksReward != null) 
            {
                teksReward.text = $"VICTORY!\n\nYou got:\n+ {enemyData.expReward} EXP\n+ {enemyData.goldReward} Gold";
            }
            // 1. Tambahkan Reward
            playerStat.TambahReward(enemyData.expReward, enemyData.goldReward);
            
            // 2. KUNCI DATA SEGERA (Sangat Penting!)
            playerStat.SaveToStatic();
        }
        else if (state == BattleState.LOST)
        {
            teksDialog.text = "You are dead...";
            
            // --- TAMBAHKAN INI AGAR HP=0 TERSIMPAN (Jika nanti buat fitur Respawn) ---
            playerStat.SaveToStatic();
            
            if (battleHUD != null) battleHUD.SetActive(false);
            Invoke("MunculkanGameOver", 1.5f);
        }
    }
   
   private void MunculkanGameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void TombolHeal()
    {
        if (state != BattleState.PLAYERTURN) return;

        // Cek apakah masih punya potion
        if (playerStat.jumlahPotion <= 0)
        {
            teksDialog.text = "You are out of healing items!";
            return; // Kembalikan tanpa mengubah giliran
        }

        // Kunci giliran agar tidak di-spam
        state = BattleState.ENEMYTURN;
        StartCoroutine(ProsesPlayerHeal());
    }

    private IEnumerator ProsesPlayerHeal()
    {
        playerStat.jumlahPotion--;
        playerStat.currentHP += playerStat.nilaiHeal;
        
        if (playerStat.currentHP > playerStat.maxHP) 
        {
            playerStat.currentHP = playerStat.maxHP;
        }

        UpdateUIBars(); 
        UpdateUITeksPotion(); 

        // --- TAMBAHKAN BARIS INI ---
        playerStat.SaveToStatic(); 

        teksDialog.text = $"You consumed a Potion!";
        yield return new WaitForSeconds(1.5f);

        StartCoroutine(GiliranMusuh());
    }

    // Fungsi untuk memperbarui tulisan angka potion di layar
    public void UpdateUITeksPotion()
    {
        if (teksJumlahPotion != null)
        {
            teksJumlahPotion.text = $"HEAL ({playerStat.jumlahPotion})";
        }
    }

    // Fungsi untuk memperbarui angka/visual pada bar
    private void UpdateUIBars()
    {
        playerHPBar.value = playerStat.currentHP;
        playerArmorBar.value = playerStat.currentArmor;
        enemyHPBar.value = currentEnemyHP;
    }

    // Panggil UpdateUIBars() setiap kali ada serangan di dalam Coroutine serang/musuh
    // Contoh: di dalam proses menyerang, setelah darah berkurang, panggil UpdateUIBars();

    public void TombolTutupReward()
    {
        if (rewardPanel != null) rewardPanel.SetActive(false);
        
        // --- CEK KITA SEDANG BERADA DI SCENE MANA ---
        string sceneSekarang = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

        if (sceneSekarang == "BattleSceneRat")
        {
            // Jika menang di scene Rat
            CharacterStat.isRatDefeated = true; 
        }
        else 
        {
            // Jika menang di scene Slime (atau default)
            CharacterStat.isSlimeDefeated = true; 
        }

        StartCoroutine(CutscenePulang());
    }

    private IEnumerator CutscenePulang()
    {
        teksDialog.text = "Returning to the village...";
        playerStat.isAutoWalking = true;
        
        // --- SIMPAN DATA MUSUH YANG KALAH KE STATIC ---
        // Kita simpan nama musuh yang baru saja dikalahkan
        CharacterStat.lastDefeatedEnemy = this.namaMusuh; 
        
        yield return new WaitForSeconds(2f);
        UnityEngine.SceneManagement.SceneManager.LoadScene(playerStat.namaSceneAwal);
    }

    public void TombolTryAgain()
    {
        // Menyembuhkan pemain agar tidak masuk dengan HP 0 lagi
        playerStat.currentHP = playerStat.maxHP;
        playerStat.SaveToStatic();

        // Memuat ulang BattleScene
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}
