using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

public class MainTurret : MonoBehaviour
{
    public string turretPref_ID = "TurretA_4";
    public int turretID = 0;
    [SerializeField] Turret[] childTurrets;
    [Space(20)]
    [Header("Healty")]
    [SerializeField] float healty;
    [SerializeField] float maxHealty;

    [Space(20)]
    [Header("Fire Values")]
    [SerializeField] float damage = 20f;
    [SerializeField] float fireRate = 0.4f;
    public float bulletMoveSpeed = 1f;

    [Space(20)]
    [Header("Bullet Pool")]
    [SerializeField] GameObject[] bullets;
    [SerializeField] Transform bulletFirstPos;
    [SerializeField] int bulletPoolIndex = 0;

    public Action fire;
    public bool isFire = false;
    private void Start()
    {
       Fire().Forget();
    }

    public async UniTask Fire()
    {
        while (isFire)
        {
           
                for (int i = 0; i < childTurrets[turretID].bulletSpawnPositions.Length; i++)
                {

                    Transform bulletPos = childTurrets[turretID].bulletSpawnPositions[i];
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
