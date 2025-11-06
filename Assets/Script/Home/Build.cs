using System;
using UnityEngine;

public class Build : MonoBehaviour
{

    public HumanReachToHome HumanReachToHome;
   
    private void OnEnable()
    {
       HumanReachToHome.BuildHumanReach += GetComponentInParent<BuildBase>().GetHuman;
    }
    private void OnDisable()
    {
        HumanReachToHome.BuildHumanReach -= GetComponentInParent<BuildBase>().GetHuman;
    }
    public void Init()
    {
        
        SpawnHumanManager.instance.AddBuild(this);
    }
    
}
[System.Serializable]
public class HumanReachToHome
{
    public Action BuildHumanReach;
    public Transform doorEnterPoint;
}
