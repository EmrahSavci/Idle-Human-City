using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

public class MainTurret : MonoBehaviour
{
    
    
    [SerializeField] Turret[] childTurrets;
    [SerializeField] int turretIndex = 0;
    [Space(20)]
    [Header("Healty")]
    [SerializeField] float healty;
    [SerializeField] float maxHealty;

    [Space(20)]
    [Header("Fire Values")]
    [SerializeField] float damage = 20f;
    [SerializeField] float fireRate = 0.4f;
    [SerializeField] float range = 5f;
    public float bulletMoveSpeed = 1f;

    [Space(20)]
    [Header("Bullet Pool")]
    [SerializeField] GameObject[] bullets;
    [SerializeField] Transform bulletFirstPos;
    [SerializeField] int bulletPoolIndex = 0;

    public Action fire;
    public bool isFire = false;
   
    public string turretID; // Inspector’da her turret için farklý ID ver
    public int playerMoney = 500;
    private TurretData data;

    private void Start()
    {
        // Turret verisini al veya yoksa yeni oluþtur
        data = SaveManager.Instance.GetTurret(turretID);
        if (data == null)
        {
            data = new TurretData();
            data.id = turretID;
            SaveManager.Instance.AddOrUpdateTurret(data);
            SaveManager.Instance.Save();
            GetTurretData(data);
        }
    }
    private void OnMouseDown()
    {
        UpdatePanels.instance.ShowTurretUpdatePanel(data);
    }
    public void BuyTurret()
    {
        data = SaveManager.Instance.GetTurret(turretID);
        data.isOpen = true;
        data.id = turretID;
       
        SaveManager.Instance.Save();
        childTurrets[turretIndex].gameObject.SetActive(true);
        GetTurretData(data);
    }
    public void GetTurretData(TurretData data)
    {
        //Turret Daha önce satýn alýnmýþ ise son verilerini çek
        if(data.isOpen)
        {
            turretIndex = data.turretIndex;
            healty = data.health;
            damage = data.damage;
            fireRate = data.fireRate;
            range= data.range;

            childTurrets[turretIndex].gameObject.SetActive(true);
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
            if (data.level % 10 == 0 && data.turretIndex<3)
                data.turretIndex++;

            SaveManager.Instance.AddOrUpdateTurret(data);
            SaveManager.Instance.Save();

            Debug.Log($"{turretID} upgrade yapýldý! Level: {data.level}");
        }
        else
        {
            Debug.Log("Yeterli para yok!");
        }
    }
    public async UniTask Fire()
    {
        while (isFire)
        {
           
                for (int i = 0; i < childTurrets[turretIndex].bulletSpawnPositions.Length; i++)
                {

                    Transform bulletPos = childTurrets[turretIndex].bulletSpawnPositions[i];
                    GameObject _bullet = bullets[bulletPoolIndex];
                    _bullet.transform.position = bulletPos.position;
                    _bullet.SetActive(true);
                   
                    Rigidbody _bulletRb;
                    _bulletRb = _bullet.GetComponent<Rigidbody>();
                    _bulletRb.linearVelocity = Vector3.zero;
                    
                    _bulletRb.AddForce(bulletPos.forward * bulletMoveSpeed);
                    _bullet.GetComponent<TurretBullet>().direction = bulletPos.forward;
                   
                    _bullet.GetComponent<TurretBullet>().scripttableObject.Speed = bulletMoveSpeed;

                    
                    bulletPoolIndex++;
                    if (bulletPoolIndex >= bullets.Length)
                        bulletPoolIndex = 0;
                fire?.Invoke();
                await UniTask.Delay(System.TimeSpan.FromSeconds(fireRate));
            }
                
               
            

           
        }
        
    }
}
