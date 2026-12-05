using UnityEngine;
using TMPro; // UI için TextMeshPro (kullanmıyorsan bu satırı ve moneyText kısımlarını silebilirsin)

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Harita Sınırları (X ve Z)")]
    public Vector2 arenaSize = new Vector2(20f, 20f);

    [Header("Prefablar")]
    public GameObject rabbitPrefab;
    public GameObject heartPrefab;
    public GameObject dronePrefab;
    public GameObject scarecrowPrefab;

    [Header("Ekonomi ve İstatistikler")]
    public int money = 0;
    public int cancelReward = 25;
    public float clickPower = 1f;

    [Header("Kompresör Ayarları")]
    public bool hasCompressor = false;
    public bool isCompressorActive = false;
    public float compressorPower = 5f;

    [Header("Yükseltme Fiyatları")]
    public int clickUpgradeCost = 50;
    public int compressorCost = 150;
    public int droneCost = 200;
    public int scarecrowCost = 120;

    [Header("UI (Opsiyonel)")]
    public TextMeshProUGUI moneyText;

    private void Awake()
    {
        Instance = this;
        UpdateUI();
    }

    public void AddMoney(int amount)
    {
        money += amount;
        UpdateUI();
    }

    // 1. Yükseltme: Tıklama Gücü
    public void BuyClickUpgrade()
    {
        if (money < clickUpgradeCost) return;
        money -= clickUpgradeCost;
        clickPower += 1f;
        clickUpgradeCost = Mathf.RoundToInt(clickUpgradeCost * 1.5f);
        UpdateUI();
    }

    // 2. Yükseltme: Kompresör (5 güç, tıklamadan çalışır)
    public void BuyCompressor()
    {
        if (hasCompressor || money < compressorCost) return;
        money -= compressorCost;
        hasCompressor = true;
        isCompressorActive = true;
        UpdateUI();
    }

    public void ToggleCompressor()
    {
        if (!hasCompressor) return;
        isCompressorActive = !isCompressorActive;
    }

    // 3. Yükseltme: Dron (2 güç, rastgele gezer)
    public void BuyDrone()
    {
        if (money < droneCost) return;
        money -= droneCost;
        Vector3 spawnPos = GetRandomPointInArena();
        spawnPos.y = 3f;
        Instantiate(dronePrefab, spawnPos, Quaternion.identity);
        droneCost = Mathf.RoundToInt(droneCost * 1.6f);
        UpdateUI();
    }

    // 4. Yükseltme: Korkuluk (Tavşanları alandan uzak tutar)
    public void BuyScarecrow()
    {
        if (money < scarecrowCost) return;
        money -= scarecrowCost;
        Vector3 spawnPos = GetRandomPointInArena();
        spawnPos.y = 0f;
        Instantiate(scarecrowPrefab, spawnPos, Quaternion.identity);
        scarecrowCost = Mathf.RoundToInt(scarecrowCost * 1.5f);
        UpdateUI();
    }

    public Vector3 GetRandomPointInArena()
    {
        float x = Random.Range(-arenaSize.x / 2f, arenaSize.x / 2f);
        float z = Random.Range(-arenaSize.y / 2f, arenaSize.y / 2f);
        return new Vector3(x, 0f, z);
    }

    private void UpdateUI()
    {
        if (moneyText != null)
            moneyText.text = $"Para: {money} TL";
    }
}