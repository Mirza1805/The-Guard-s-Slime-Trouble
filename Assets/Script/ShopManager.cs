using UnityEngine;
using TMPro;
using System.Collections; // Wajib ditambahkan untuk Coroutine (waktu jeda)

public class ShopManager : MonoBehaviour
{
    [Header("=== Referensi Utama ===")]
    public CharacterStat player;
    public GameObject panelShop;

    [Header("=== Teks UI Harga & Info ===")]
    public TextMeshProUGUI teksGoldPlayer;
    public TextMeshProUGUI teksHargaHP;
    public TextMeshProUGUI teksHargaAtk;
    public TextMeshProUGUI teksHargaArmor;
    public TextMeshProUGUI teksHargaPotion;

    [Header("=== Pop-Up Status Pembelian ===")]
    public GameObject popupPanel;     // Tarik Panel Pop-Up ke sini
    public TextMeshProUGUI teksPopup; // Tarik Teks di dalam Pop-Up ke sini

    [Header("=== Pengaturan Batas Maksimal ===")]
    public int maxHP = 300;
    public int maxAtk = 50;
    public int maxArmor = 100;
    public int maxPotion = 10;
    
    private int hargaPotionTetap = 350; // Harga potion sudah diubah ke 350

    private void Start()
    {
        if (panelShop != null) panelShop.SetActive(false);
        if (popupPanel != null) popupPanel.SetActive(false); // Sembunyikan popup di awal
    }

    public void BukaToko()
    {
        if (panelShop != null) panelShop.SetActive(true);
        if (player != null) player.SetCanMove(false);
        UpdateTampilanToko();
    }

    public void TutupToko()
    {
        if (panelShop != null) panelShop.SetActive(false);
        if (player != null) player.SetCanMove(true);
    }

    public void UpdateTampilanToko()
    {
        if (player == null) return;
        teksGoldPlayer.text = player.currentGold.ToString();
        teksHargaHP.text = (player.maxHP >= maxHP) ? "MAX" : player.hargaUpgradeHP.ToString();
        teksHargaAtk.text = (player.attackDamage >= maxAtk) ? "MAX" : player.hargaUpgradeAtk.ToString();
        teksHargaArmor.text = (player.maxArmor >= maxArmor) ? "MAX" : player.hargaUpgradeArmor.ToString();
        teksHargaPotion.text = (player.jumlahPotion >= maxPotion) ? "MAX" : hargaPotionTetap.ToString();
    }

    // ==========================================
    // LOGIKA PEMBELIAN & NOTIFIKASI
    // ==========================================
    public void BeliUpgradeHP()
    {
        if (player.maxHP >= maxHP)
        {
            TampilkanPopup("Purchase Failed: Maximum level reached!", Color.black);
            return;
        }

        if (player.currentGold >= player.hargaUpgradeHP)
        {
            player.currentGold -= player.hargaUpgradeHP;
            player.maxHP += 20;
            player.currentHP += 20;
            player.hargaUpgradeHP += 10;
            SelesaikanTransaksi();
            TampilkanPopup("Purchase Successful!", Color.black);
        }
        else
        {
            TampilkanPopup("Purchase Failed: Not enough gold!", Color.black);
        }
    }

    public void BeliUpgradeAttack()
    {
        if (player.attackDamage >= maxAtk)
        {
            TampilkanPopup("Purchase Failed: Maximum level reached!", Color.black);
            return;
        }

        if (player.currentGold >= player.hargaUpgradeAtk)
        {
            player.currentGold -= player.hargaUpgradeAtk;
            player.attackDamage += 5;
            player.hargaUpgradeAtk += 10;
            SelesaikanTransaksi();
            TampilkanPopup("Purchase Successful!", Color.black);
        }
        else
        {
            TampilkanPopup("Purchase Failed: Not enough gold!", Color.black);
        }
    }

    public void BeliUpgradeArmor()
    {
        if (player.maxArmor >= maxArmor)
        {
            TampilkanPopup("Purchase Failed: Maximum level reached!", Color.black);
            return;
        }

        if (player.currentGold >= player.hargaUpgradeArmor)
        {
            player.currentGold -= player.hargaUpgradeArmor;
            player.maxArmor += 10;
            player.currentArmor += 10;
            player.hargaUpgradeArmor += 10;
            SelesaikanTransaksi();
            TampilkanPopup("Purchase Successful!", Color.black);
        }
        else
        {
            TampilkanPopup("Purchase Failed: Not enough gold!", Color.black);
        }
    }

    public void BeliPotion()
    {
        if (player.jumlahPotion >= maxPotion)
        {
            TampilkanPopup("Purchase Failed: Capacity is full!", Color.black);
            return;
        }

        if (player.currentGold >= hargaPotionTetap)
        {
            player.currentGold -= hargaPotionTetap;
            player.jumlahPotion++;
            SelesaikanTransaksi();
            TampilkanPopup("Purchase Successful!", Color.black);
        }
        else
        {
            TampilkanPopup("Purchase Failed: Not enough gold!", Color.black);
        }
    }

    private void SelesaikanTransaksi()
    {
        player.SaveToStatic(); 
        player.UpdateUIHUD();  
        UpdateTampilanToko();  
    }

    // ==========================================
    // SISTEM POP-UP PINTAR
    // ==========================================
    private void TampilkanPopup(string pesan, Color warnaTeks)
    {
        if (popupPanel != null && teksPopup != null)
        {
            popupPanel.SetActive(true);
            teksPopup.text = pesan;
            teksPopup.color = warnaTeks;

            // Hentikan timer sebelumnya (jika pemain klik tombol beli dengan cepat)
            StopAllCoroutines(); 
            // Mulai hitung mundur untuk menghilangkan pop-up
            StartCoroutine(HilangkanPopupOtomatis());
        }
    }

    private IEnumerator HilangkanPopupOtomatis()
    {
        // Pop-up akan tampil selama 1.5 detik
        yield return new WaitForSeconds(1.5f);
        if (popupPanel != null) popupPanel.SetActive(false);
    }
}