using Cysharp.Threading.Tasks;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class Zombie : MonoBehaviour,IDamagable
{

    [SerializeField] ZombieValues zombieValues;
    [SerializeField] Transform target;
    public bool isMove = false;
    Animator animator;
    string stateName;
    void Start()
    {
       animator = GetComponent<Animator>();
        
    }
    void FindTarget()
    {
        target = GameObject.FindGameObjectWithTag("target").transform;
    }
    // Update is called once per frame
    void Update()
    {
        if(target==null && isMove)
        {
            animator.Play("Idle");
            FindTarget();
        }
        else if(target!=null && isMove)
        {
            if(Vector3.Distance(transform.position, target.position)>zombieValues.attackRange)
            {
                AnimationBlendPlay("Walk", 1, zombieValues.speed);
                transform.position = Vector3.MoveTowards(transform.position, target.position, zombieValues.speed*Time.deltaTime);
            }
            else
            {
               
                AnimationBlendPlay("Attack",1,zombieValues.speed);  
            }
        }
    }
    //Brown Up animasyonuna evet olarak atandý
    public void StartMove()
    {
        isMove = true;
    }
    void AnimationBlendPlay(string blendName,float value,float speed)
    {
        animator.SetFloat(blendName, value);
        animator.speed = speed;
        animator.Play(blendName);
        stateName= blendName;
    }
    public async void Damage(float damage)
    {   
        isMove=false;
        AnimationBlendPlay("Hit", Random.Range(0f,1f), 1);
        await UniTask.WaitUntil(() =>
        {
            var stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            return stateInfo.IsName(stateName) && stateInfo.normalizedTime >= 1f;
        });

        isMove = true;
    }

    public void Attack()
    {
        
        animator.SetFloat("Attack", Random.Range(0,2));
        animator.Play("Attack");
    }
    public void Move()
    {
        animator.SetFloat("Walk", Random.Range(0f, 1f));
        animator.Play("Walking");
    }
    public void Die()
    {

    }
}
