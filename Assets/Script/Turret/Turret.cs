using Cysharp.Threading.Tasks;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Turret : MonoBehaviour
{

    
    

    [Space(20)]
    [Header("FİRE PREFAB")]
    [SerializeField] ParticleSystem sheelBullet;
    [SerializeField] ParticleSystem muzzleFlare;
    
    public Transform[] bulletSpawnPositions;
    [SerializeField] Transform turretBarrel;
    public float barrelRotateSpeed = 1f;
    
    [SerializeField] MainTurret mainTurret;
    [SerializeField] Transform pylon;
    public Transform enemyTarget;
     void Start()
    {
        //InvokeRepeating(nameof(Fire), 1, 1);
    }

    // Update is called once per frame
    private void OnEnable()
    {
        mainTurret = GetComponentInParent<MainTurret>();
        mainTurret.fire += Fire;
    }
    private void OnDisable()
    {
        mainTurret.fire -= Fire;
    }
    private void Update()
    {
        
        
        if(enemyTarget != null)
        {
            // turretBarrel.Rotate(barrelRotateSpeed, 0, 0);
            Vector3 aimPoint = enemyTarget.position + Vector3.up*2;
            Vector3 dir = aimPoint - pylon.position;
           
            Debug.DrawRay(pylon.position, dir,Color.red);
            if (dir.sqrMagnitude > 0.01f)
            {
                Vector3 dirToTarget = enemyTarget.position - pylon.position;
                dirToTarget.y = 0; // Y eksenindeki farkı yok say → sadece sağ-sol dönüş
                if (dirToTarget.sqrMagnitude > 0.01f)
                {
                    Quaternion lookY = Quaternion.LookRotation(dirToTarget, Vector3.up);
                    pylon.rotation = Quaternion.Lerp(pylon.rotation, lookY, barrelRotateSpeed * Time.deltaTime);
                }


            }

        }
    }
    public void Fire()
    {
        muzzleFlare.Play();
        sheelBullet.Play();
        
        
    }
}
