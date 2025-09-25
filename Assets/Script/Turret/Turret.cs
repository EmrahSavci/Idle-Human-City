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
                Quaternion lookRotation = Quaternion.LookRotation(dir, Vector3.up);

                Vector3 euler = lookRotation.eulerAngles;

                // Unity Euler açıları 0–360 arası gelir → önce -180 / 180’e dönüştürelim
                if (euler.x > 180) euler.x -= 360;

                // X açısını -15 ile +15 arası kısıtla
                euler.x = Mathf.Clamp(euler.x, -15f, 15f);

                // Y serbest, Z sabit kalsın
                euler.z = 0f;

                Quaternion clampedRotation = Quaternion.Euler(euler);

                pylon.rotation = Quaternion.Lerp(pylon.rotation, clampedRotation, 5 * Time.deltaTime);

                
            }

        }
    }
    public void Fire()
    {
        muzzleFlare.Play();
        sheelBullet.Play();
        
        
    }
}
