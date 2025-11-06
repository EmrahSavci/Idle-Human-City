using System;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public class HumanController : MonoBehaviour
{
    [Header("Components")]
    private NavMeshAgent m_Agent;


    [Header("Targets")]
    public Transform targetHome;
    public bool isAtHome = false;

    public Action AtHomeAction;
    void Start()
    {
        m_Agent = GetComponent<NavMeshAgent>();
    }
    public void Init(HumanReachToHome buildAction)
    {
        AtHomeAction = buildAction.BuildHumanReach;
        targetHome = buildAction.doorEnterPoint;
    }
    private void OnEnable()
    {
        isAtHome = false;
    }
    // Update is called once per frame
    void Update()
    {
        if (targetHome != null)
        {
            m_Agent.SetDestination(targetHome.position);
            float distance = (targetHome.position - transform.position).sqrMagnitude;
            if (distance < m_Agent.stoppingDistance && !isAtHome)
            {
                m_Agent.isStopped = true;
                isAtHome = true;
                AtHomeAction?.Invoke();
                gameObject.SetActive(false);
                
            }
        }
    }
}
