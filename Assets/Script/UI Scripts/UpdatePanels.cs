using UnityEngine;

public class UpdatePanels : MonoBehaviour
{
   public static UpdatePanels instance;

    public TurretUpdatePanel TurretUpdatePanel;
    public HomeUpdatePanel HomeUpdatePanel;
    private void Awake()
    {
        instance = this; 
    }
    public void ShowTurretUpdatePanel(TurretData turretData)
    {
        TurretUpdatePanel.gameObject.SetActive(true);
        TurretUpdatePanel.GetSelectedTurretData(turretData);
    }
    public void ShowHomeUpdatePanel(HomeData homeData,string blockName,string homeName)
    {
        HomeUpdatePanel.gameObject.SetActive(true);
        HomeUpdatePanel.GetBuildData(homeData,blockName,homeName);
    }
}
