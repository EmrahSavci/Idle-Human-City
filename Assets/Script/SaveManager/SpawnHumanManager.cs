using System;
using UnityEngine;

public class SpawnHumanManager : MonoBehaviour
{
    public static SpawnHumanManager instance;

    [SerializeField] private GameObject[] _humans;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Transform _humanTargetHome;
    public Action spawnHuman;

    private void OnEnable()
    {
        spawnHuman += SpawnHuman;
    }
    private void OnDisable()
    {
        spawnHuman -= SpawnHuman;
    }
    private void Awake()
    {
        instance = this; 
    }
    void Start()
    {
        
    }
    void SpawnHuman()
    {
        GameObject _human = Instantiate(_humans[UnityEngine.Random.Range(0, _humans.Length)],_spawnPoint.position,Quaternion.identity);
        _human.GetComponent<HumanController>().targetHome = _humanTargetHome;
    }
    
}
