using Cysharp.Threading.Tasks;
using System;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class Zombie : MonoBehaviour,IDamagable
{

    [SerializeField] ZombieValues zombieValues;
    [SerializeField] Transform target;
    public Action myDeath;
    public bool isMove = false;
    
    string currentState;


    float health;
    bool isDie = false;

    [Header("Components")]
    Animator animator;
    BoxCollider boxCollider;
    [SerializeField] ParticleSystem bloodEffect;
    
    void Start()
    {
       animator = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider>();


        health = zombieValues.Health;

        if (target == null)
        {
            // Target bir defa bulunur
            FindNewTarget();
        }
    }
    

    async void OnTargetDied(Health deadTarget)
    {
        if (target != null && deadTarget.transform == target)
        {
            await UniTask.Delay(1000);
            FindNewTarget();
        }
    }

    void FindNewTarget()
    {
        GameObject t = GameObject.FindGameObjectWithTag("target");
        if (t != null) target = t.transform;
        target.gameObject.GetComponent<Health>().OnTargetDie += OnTargetDied;
        Debug.Log("target:" + t.transform.parent.name);
    }

   
    // Update is called once per frame
    void Update()
    {
        if (isDie || target==null || !isMove) return;




        float sqrDist = (transform.position - target.position).sqrMagnitude;
        float attackRangeSqr = zombieValues.attackRange * zombieValues.attackRange;

        if (sqrDist > attackRangeSqr && isMove)
        {
            AnimationBlendPlay("Walk", zombieValues.moveAnimationBlendValues[UnityEngine.Random.Range(0, zombieValues.moveAnimationBlendValues.Length)], zombieValues.speed);

            //Follow target
            transform.position = Vector3.MoveTowards(transform.position, target.position, zombieValues.speed * Time.deltaTime);

            //Look At to target
            Vector3 dir=target.position - transform.position;

            Quaternion look=Quaternion.LookRotation(dir,Vector3.up);
            transform.rotation= Quaternion.Lerp(transform.rotation, look, 5 * Time.deltaTime);
            //transform.LookAt(target.position);
        }
        else
        {
            AnimationBlendPlay("Attack", zombieValues.attackAnimationBlendValues[UnityEngine.Random.Range(0, zombieValues.attackAnimationBlendValues.Length)], zombieValues.speed);
        }
    }
    //Brown Up animasyonuna evet olarak atandý
    public void StartMove()
    {
        isMove = true;
    }
    void AnimationBlendPlay(string blendName,float value,float speed)
    {
        if (currentState == blendName) return; // ayný animasyonu tekrar tetikleme

        animator.SetFloat(blendName, value);
        animator.speed = speed;
        animator.CrossFadeInFixedTime(blendName, 0.1f);
        currentState = blendName;
    }
    public async void Damage(float damage)
    {
        if (isDie) return;

        isMove = false;
        AnimationBlendPlay("Hit", UnityEngine.Random.Range(0f, 1f), 1);

        bloodEffect.Play();

        await UniTask.WaitUntil(() =>
        {
            var stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            return stateInfo.IsName(currentState) && stateInfo.normalizedTime >= 1f;
        });
        health -= damage;

        if (health <= 0f)
            Die();
        else
            isMove = true;
    }
    public void Attack()
    {
        if(target==null || isDie) return;

        IDamagable damageable = target.gameObject.GetComponent<IDamagable>();
        if (damageable != null)
        {
            damageable.Damage(zombieValues.damage);
        }
    }
   
    public void Die()
    {
        target.gameObject.GetComponent<Health>().OnTargetDie -= OnTargetDied;
        isDie =true;
        isMove = false;
        AnimationBlendPlay("Die",   UnityEngine.Random.Range(0, 2), 1);
        boxCollider.enabled = false;
        GetComponent<Health>().OnTargetDie?.Invoke(GetComponent<Health>());
    }
}
