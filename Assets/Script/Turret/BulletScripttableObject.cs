using UnityEngine;

[CreateAssetMenu(fileName ="TurretBullet",menuName ="Turret/Bullet")]
public class BulletScripttableObject : ScriptableObject
{
    public GameObject impactPrefab;
    public float Speed;
    public float Damage = 10f;

   
}
