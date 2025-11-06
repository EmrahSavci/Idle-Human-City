using UnityEngine;
using System.IO;
using System.Collections.Generic;
using UnityEditor;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    private string savePath;
    public GameData gameData = new GameData();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            savePath = Path.Combine(Application.persistentDataPath, "save.json");
            Load();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Save()
    {
        string json = JsonUtility.ToJson(gameData, true);
        File.WriteAllText(savePath, json);
        Debug.Log("Veriler kaydedildi: " + savePath);
    }

    public void Load()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            gameData = JsonUtility.FromJson<GameData>(json);
            Debug.Log("Veriler yüklendi.");
        }
        else
        {
            Debug.Log("Kayýt bulunamadý, yeni kayýt oluþturuluyor.");
            gameData = new GameData();
        }
    }
    [MenuItem("Tools/Delete Save File")]
    public static void DeleteSaveFile()
    {
        string path = Path.Combine(Application.persistentDataPath, "save.json");

        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("Save file deleted: " + path);
        }
        else
        {
            Debug.LogWarning("Save file not found at: " + path);
        }
    }
    public TurretData GetTurret(string id)
    {
        return gameData.turrets.Find(t => t.id == id);
    }

    public void AddOrUpdateTurret(TurretData turret)
    {
        var existing = GetTurret(turret.id);
        if (existing != null)
        {
            existing.level = turret.level;
            existing.turretIndex = turret.turretIndex;
            existing.health = turret.health;
            existing.damage = turret.damage;
            existing.fireRate = turret.fireRate;
            existing.range = turret.range;
            existing.upgradeCost = turret.upgradeCost;
        }
        else
        {
            gameData.turrets.Add(turret);
        }
    }
    public HomeData GetHome(string id)
    {
        return gameData.homeData.Find(t => t.homeID == id);
    }

    public void OpenOrUpdateHome(HomeData home)
    {
        var homeData = GetHome(home.homeID);
        if (homeData != null)
        {
            homeData.homeIndex=home.homeIndex;
            homeData.homeLevel=home.homeLevel;
            homeData.totalHumanCount=home.totalHumanCount;
            homeData.currentHumanCount=home.currentHumanCount;
            homeData.updateMoneyAmount=home.updateMoneyAmount;
        }
        else
        {
            gameData.homeData.Add(home);
        }
    }
}
[System.Serializable]
public class TurretData
{
    public string id;        // Her turret için benzersiz ID
    public int level = 1;
    public int turretIndex = 0;
    public float health = 25f;
    public float damage = 5f;
    public float fireRate = 1f;   // saniyede kaç atýþ
    public float range = 5f;
    public int upgradeCost = 100;
    public bool isOpen = false;
    public System.Action update;
}
[System.Serializable]
public class ZombieData
{
    
    public float health = 25f;
    public float damage = 5f;
    public float runSpeed = 5f;
       
    
}
[System.Serializable]
public class HumanSpawnData
{
    public int curretHumanCount = 0;
    public int maxSpawnCount=5;
    public long capacityMoney=50;

    public float spawnHumanMoney = 1f;

    public float spawnSpeedTimer = 3f;
    public long spawnSpeedMoney = 100;

}


[System.Serializable]

public class HomeData
{
    public string homeID = "A Blok_Home1";
    public bool isActive = false;
    public int homeIndex = 0;
    public int homeLevel = 1;
    public int barValue = 1;
    public int totalHumanCount = 5;
    public int currentHumanCount = 0;

    public long firstEarnMoneyAmount = 10;
    public long updateMoneyAmount = 100;

    public long x3MoneyAmount=500;
    public bool isx3Buying = false;

    public long autoCollectMoneyAmount = 600;
    public bool isAutoCollectBuying = false;

    public float earnMoneyTimer = 3f;

    public Sprite[] homeImage=new Sprite[2];
}

[System.Serializable]

public class GameData
{
    public long totalMoney=0;
    public List<TurretData> turrets = new List<TurretData>();
    public ZombieData zombieData = new ZombieData();
    public HumanSpawnData humanSpawnData =new HumanSpawnData();
    public List<HomeData> homeData =new List<HomeData>();
}
