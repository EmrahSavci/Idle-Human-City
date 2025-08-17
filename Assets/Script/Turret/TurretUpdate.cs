using UnityEngine;

public class TurretUpdate : MonoBehaviour
{
    public string turretID; // Inspector’da her turret için farklı ID ver
    public int playerMoney = 500;
    private TurretData data;

    private void Start()
    {
        // Turret verisini al veya yoksa yeni oluştur
        data = SaveManager.Instance.GetTurret(turretID);
        if (data == null)
        {
            data = new TurretData();
            data.id = turretID;
            SaveManager.Instance.AddOrUpdateTurret(data);
            SaveManager.Instance.Save();
        }
    }

    public void Upgrade()
    {
        if (playerMoney >= data.upgradeCost)
        {
            playerMoney -= data.upgradeCost;

            data.level++;
            data.health += 20f;
            data.damage += 5f;
            data.fireRate += 0.2f;
            data.range += 1f;
            data.upgradeCost += 50;

            SaveManager.Instance.AddOrUpdateTurret(data);
            SaveManager.Instance.Save();

            Debug.Log($"{turretID} upgrade yapıldı! Level: {data.level}");
        }
        else
        {
            Debug.Log("Yeterli para yok!");
        }
    }
}
