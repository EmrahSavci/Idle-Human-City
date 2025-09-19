using UnityEngine;
using System.IO;
using System.Collections.Generic;
using UnityEditor;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    private string savePath;
    public TurretGameData gameData = new TurretGameData();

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
            gameData = JsonUtility.FromJson<TurretGameData>(json);
            Debug.Log("Veriler yüklendi.");
        }
        else
        {
            Debug.Log("Kayýt bulunamadý, yeni kayýt oluþturuluyor.");
            gameData = new TurretGameData();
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
public class ZombieData
{
    
    public float health = 25f;
    public float damage = 5f;
    public float runSpeed = 5f;
       // saniyede kaç atýþ
    
}
[System.Serializable]
public class TurretGameData
{
    public long totalMoney=0;
    public List<TurretData> turrets = new List<TurretData>();
    public ZombieData zombieData = new ZombieData();
}
