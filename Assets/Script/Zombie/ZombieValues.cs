using UnityEngine;

[CreateAssetMenu(fileName ="Zombie",menuName ="New Zombie")]
public class ZombieValues : ScriptableObject
{
    public AnimationClip[] clips;

    public float Healty;
    public float damage;
    public float speed;
    public float attackRange;
    
}
