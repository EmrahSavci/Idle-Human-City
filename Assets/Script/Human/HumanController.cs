using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public class HumanController : MonoBehaviour
{
    [Header("Components")]
    private NavMeshAgent m_Agent;


    [Header("Targets")]
    public Transform targetHome;
    void Start()
    {
        m_Agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if (targetHome != null)
        {
            m_Agent.SetDestination(targetHome.position);
        }
    }
}
