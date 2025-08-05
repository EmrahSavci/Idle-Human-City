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
        turretBarrel.Rotate(barrelRotateSpeed, 0, 0);
    }
    public void Fire()
    {
        muzzleFlare.Play();
        sheelBullet.Play();
        
        
    }
}
