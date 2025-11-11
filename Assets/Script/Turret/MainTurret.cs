using Cysharp.Threading.Tasks;
using System;
using UnityEditor;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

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
    public Health myHealth;
    [Space(15)]
    [Header("Enemy Target")]
    public LayerMask targetLayer;
    public Transform targetEnemy;
    public bool hasTargetFound;
    private void Start()
    {
        // Turret verisini al veya yoksa yeni oluþtur
       // myHealth=GetComponent<Health>();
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
        if (data.isOpen)
        {
            turretIndex = data.turretIndex;
            healty = data.health;
            damage = data.damage;
            fireRate = data.fireRate;
            range = data.range;
            myHealth.health = healty;
            childTurrets[turretIndex].gameObject.SetActive(true);
        }
    }
    void Update()
    {
        
        Collider[] hits = Physics.OverlapSphere(transform.position, range, targetLayer);
        if (hits.Length > 0)
        {
            if (!hasTargetFound)
            {
                Debug.Log("Alan içindeki obje: " + hits[hits.Length - 1].name);

                targetEnemy = hits[hits.Length-1].transform;
                if (Vector3.Distance(transform.position, targetEnemy.position) > 4)
                {
                    isFire = true;
                    childTurrets[turretIndex].enemyTarget = targetEnemy;

                    FindedTarget();
                    IDamagable zombieHealty=targetEnemy.GetComponent<IDamagable>();
                    if (zombieHealty != null)
                        targetEnemy.gameObject.GetComponent<Health>().OnTargetDie += OnTargetDied;

                       
                   
                            hasTargetFound = true; // Artýk hedef bulundu
                }
                
            }
            if(targetEnemy!=null)
            {
                 if (hasTargetFound && Vector3.Distance(transform.position, targetEnemy.position) <= 4)
                {
                    NullTarget();
                }
            }
            
        }
        else
        {
           
            NullTarget();
            
        }


    }
     void OnTargetDied(Health deadTarget)
    {
        if (targetEnemy != null && deadTarget.transform == targetEnemy)
        {
            
            NullTarget();
        }
    }
    void NullTarget()
    {
        targetEnemy = null;
        childTurrets[turretIndex].enemyTarget = null;
        isFire = false;
        hasTargetFound = false;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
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
            if (data.level % 10 == 0 && data.turretIndex < 3)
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

    //Hedef bulunduðunda yapýlacak iþlemler
    void FindedTarget()
    {
        Fire().Forget();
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
