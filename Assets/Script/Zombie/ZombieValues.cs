using UnityEngine;

[CreateAssetMenu(fileName ="Zombie",menuName ="New Zombie")]
public class ZombieValues : ScriptableObject
{
    

    public float Health;
    public float damage;
    public float speed;
    public float attackRange;
    public float[] moveAnimationBlendValues = { 0f, 0.33f, 0.66f, 1f };
    public float[] attackAnimationBlendValues = { 0f,0.33f,0.66f, 1f };
}
