using System;
using System.Collections.Generic;
using UnityEngine;

public class SpawnHumanManager : MonoBehaviour
{
    public static SpawnHumanManager instance;

    [SerializeField] private GameObject[] _humans;
    [SerializeField] private Transform _spawnPoint;
    public List<Build> ActiveBuilds = new List<Build>();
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
   public void AddBuild(Build build)
    {
        if(!ActiveBuilds.Contains(build))
            ActiveBuilds.Add(build);
    }
    void SpawnHuman()
    {
        GameObject _human = Instantiate(_humans[UnityEngine.Random.Range(0, _humans.Length)],_spawnPoint.position,Quaternion.identity);
        _human.GetComponent<HumanController>().Init(ActiveBuilds[UnityEngine.Random.Range(0,ActiveBuilds.Count)].HumanReachToHome);
    }
    
}
