using UnityEngine;
[CreateAssetMenu(fileName = "NewEnemy", menuName = "RPG/Data Musuh")]
public class EnemyData : ScriptableObject
{
[Header("=== Identitas Musuh ===")]
    public string namaMusuh;
    [TextArea] public string deskripsi;

    [Header("=== Status Musuh ===")]
    public int maxHP;
    public int attackDamage;
    public int armor; 

    [Header("=== Reward ===")]
    public int expReward; // EXP yang didapat setelah menang
    public int goldReward; // Gold/Uang yang didapat setelah menang
}
