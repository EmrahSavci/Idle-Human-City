using System;
using TMPro;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance;
    public int increaseAMount = 0;
    public TextMeshProUGUI totalMoney_Text;
    public event Action<long> OnMoneyChanged; // UI için event
    public long Money => SaveManager.Instance.gameData.totalMoney;
    private readonly string[] suffixes = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "De" };

    private void OnEnable()
    {
        OnMoneyChanged += UpdateMoneyUI;
    }
    private void OnDisable()
    {
        OnMoneyChanged -= UpdateMoneyUI;
    }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    private void Start()
    {
        
        OnMoneyChanged?.Invoke(Money);
    }
    private void Update()
    {
        if(Input.GetMouseButtonDown(1))
        {
            AddMoney(increaseAMount);
        }
    }
    public void AddMoney(int amount)
    {
        SaveManager.Instance.gameData.totalMoney += amount;
        SaveManager.Instance.Save();
        OnMoneyChanged?.Invoke(Money);
    }

    public bool SpendMoney(int amount)
    {
        if (SaveManager.Instance.gameData.totalMoney >= amount)
        {
            SaveManager.Instance.gameData.totalMoney -= amount;
            SaveManager.Instance.Save();
            OnMoneyChanged?.Invoke(Money);
            return true;
        }
        return false;
    }
    public void UpdateMoneyUI(long money)
    {
        totalMoney_Text.text=FormatMoney(money);
    }
    public string FormatMoney(long amount)
    {
        int index = 0;
        double value = amount;

        while (value >= 1000 && index < suffixes.Length - 1)
        {
            value /= 1000;
            index++;
        }

        return value.ToString("0.#") + suffixes[index];
    }
}

