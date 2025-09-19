using Cysharp.Threading.Tasks;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Turret : MonoBehaviour
{

    
    

    [Space(20)]
    [Header("FÝRE PREFAB")]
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
            turretBarrel.Rotate(barrelRotateSpeed, 0, 0);

            Vector3 dir = enemyTarget.position - pylon.position;
            //dir.y = 0;

            if (dir.sqrMagnitude > 0.01f)
            {
                Quaternion lookRotation = Quaternion.LookRotation(dir, Vector3.up);
                pylon.rotation = Quaternion.Lerp(pylon.rotation, lookRotation, 5 * Time.deltaTime);
            }

        }
    }
    public void Fire()
    {
        muzzleFlare.Play();
        sheelBullet.Play();
        
        
    }
}
