using UnityEngine;

public class UpdatePanels : MonoBehaviour
{
   public static UpdatePanels instance;

    public TurretUpdatePanel TurretUpdatePanel;
    private void Awake()
    {
        instance = this; 
    }
    public void ShowTurretUpdatePanel(TurretData turretData)
    {
        TurretUpdatePanel.gameObject.SetActive(true);
        TurretUpdatePanel.GetSelectedTurretData(turretData);
    }
}
