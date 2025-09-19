using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuyTurret : MonoBehaviour
{
    Collider collider;

    [SerializeField] GameObject turretBuildArea;
    [SerializeField] GameObject turretParent;
    [SerializeField] MainTurret childTurret;

    [Space(15)]
    [Header("Buy Button")]
    [SerializeField] Button buyButton;
    [SerializeField] Sprite buttonActiveSprite;
    [SerializeField] Sprite buttonPassiveSprite;
    [SerializeField] TextMeshProUGUI buyButtonMoney_Text;

    TurretData turretData;
    [SerializeField] string turretID;
    MoneyManager moneyManager;

    
    private void OnEnable()
    {

        moneyManager=FindAnyObjectByType<MoneyManager>();
       moneyManager.OnMoneyChanged += OnClickableButton;
    }
    private void OnDisable()
    {
        moneyManager.OnMoneyChanged -= OnClickableButton;
    }
    private void Start()
    {
        collider = GetComponent<Collider>();
        buyButton.onClick.AddListener(BuyTurretFunc);
        turretData = SaveManager.Instance.GetTurret(turretID);
        if (turretData == null)
        {
            turretData = new TurretData();
            turretData.id = turretID;
            SaveManager.Instance.AddOrUpdateTurret(turretData);
            SaveManager.Instance.Save();

        }
        childTurret.turretID = turretID;

        //Eðer daha önceden Turret alaný açýlmýþ ise alan açýk geliyor
        if(turretData.isOpen)
        {   
            collider.enabled = false;
            turretBuildArea.SetActive(false);
            turretParent.SetActive(true);
            childTurret.GetTurretData(turretData);
                
            
        }
        buyButtonMoney_Text.text=MoneyManager.Instance.FormatMoney(childTurret.playerMoney)+" $";
    }

    //Para miktarý deðiþtiðinde buttonun spritýný deðiþtiren button
    void OnClickableButton(long money)
    {   
        //Para yeterli ise aktif oluyor
        if (MoneyManager.Instance.Money >= childTurret.playerMoney)
        {
            buyButton.GetComponent<Image>().sprite = buttonActiveSprite;
        }
        else
            buyButton.GetComponent<Image>().sprite = buttonPassiveSprite;
    }

    //Turret Satýn Alma iþlemi
    public void BuyTurretFunc()
    {
        if (MoneyManager.Instance.SpendMoney(childTurret.playerMoney))
        {
            collider.enabled = false;
            turretBuildArea.SetActive(false);
            turretParent.SetActive(true);
            
            childTurret.BuyTurret();
        }
    }
}
