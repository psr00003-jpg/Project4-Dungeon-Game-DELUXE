using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Singleton instance so any script can access the GameManager easily
    public static GameManager Instance;

    [Header("Run Progression")]
    public int currentLevel = 1; // Increases every time you beat a boss/treasure room
    public float playerGold = 0f;   // Currency carried across runs
    public float extraMaxHealthPurchased = 0f; // Purchased via health upgrade
    public bool hasVampiricUpgrades = false; // Purchased via leech upgrade
    public int extraSpeedPurchased = 0;
    public float extraWeaponRangePurchased = 1f;
    public float additionalUpgradeCost = 0f;
    public int vampiricHealAmount = 1;
    public float currentHealthBeforeNextLevel = 10f; // Saves player health so you don't get a full heal at the start of each level
    public string info = "";
    public string difficulty = "Normal";
    public float enemyhpmulti = 1f;
    public float enemyspeedmulti = 1f;
    public float enemydamagemulti = 1f;
    public float upgradecostmulti = 1f;

    void Awake()
    {
        // Ensure only one GameManager exists across scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Keeps this object alive when restarting scenes!
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Call this when you want to reset after death (keeps gold/meta-progression if desired)
    public void ResetRun()
    {
        currentLevel = 1;
        playerGold = 0f;
        extraMaxHealthPurchased = 0f;
        extraWeaponRangePurchased = 1f;
        hasVampiricUpgrades = false;
        extraSpeedPurchased = 0;
        additionalUpgradeCost = 0;
        currentHealthBeforeNextLevel = 10;
        info = "";
    }
}