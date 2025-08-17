using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TurretUpdatePanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI turretLevel_TMP;

    [SerializeField] private TextMeshProUGUI turretUpdateCost_TMP;
    [SerializeField] private Button turretUpdateButton;
    [SerializeField] private Sprite buyActiveButtonSprite;
    [SerializeField] private Sprite buyPassiveButtonSprite;


    [SerializeField] private Image turretLevelImage;
    [SerializeField] private Sprite[] turretLevelSprite;

    [Space(15)]
    [Header("Progress Bars")]
    [SerializeField] private Slider turretHealtyBar;
    [SerializeField] private Slider turretDamageBar;
    [SerializeField] private Slider turretFireRateBar;
    [SerializeField] private Slider turretRadiusBar;

    TurretData selectedTurret;
    private void OnEnable()
    {
        turretUpdateButton.onClick.AddListener(TurretUprate);

        MoneyManager.Instance.OnMoneyChanged += OnClickableButton;
    }
    private void OnDisable()
    {
        turretUpdateButton.onClick.RemoveAllListeners();

        MoneyManager.Instance.OnMoneyChanged -= OnClickableButton;
    }
    public void GetSelectedTurretData(TurretData turret)
    {
        selectedTurret = turret;
        turretLevel_TMP.text = "LEVEL " + turret.level;

        turretLevelImage.sprite= turretLevelSprite[turret.turretIndex];

        turretHealtyBar.value = turret.health;
        turretDamageBar.value=turret.damage;
        turretFireRateBar.value = turret.fireRate;
        turretRadiusBar.value = turret.range;

        turretUpdateCost_TMP.text = turret.upgradeCost.ToString();

        OnClickableButton(turret.upgradeCost);
    }
    void OnClickableButton(long money)
    {
        //Para yeterli ise aktif oluyor
        if (MoneyManager.Instance.Money >= selectedTurret.upgradeCost)
        {
            turretUpdateButton.GetComponent<Image>().sprite = buyActiveButtonSprite;
        }
        else
            turretUpdateButton.GetComponent<Image>().sprite = buyPassiveButtonSprite;
    }

    public void TurretUprate()
    {
        if (MoneyManager.Instance.SpendMoney(selectedTurret.upgradeCost))
        {
          //  playerMoney -= selectedTurret.upgradeCost;

            selectedTurret.level++;
            selectedTurret.health += 20f;
            selectedTurret.damage += 5f;
            selectedTurret.fireRate += 0.2f;
            selectedTurret.range += 1f;
            selectedTurret.upgradeCost += 50;
            if (selectedTurret.level % 10 == 0 && selectedTurret.turretIndex < 3)
                selectedTurret.turretIndex++;

            SaveManager.Instance.AddOrUpdateTurret(selectedTurret);
            SaveManager.Instance.Save();

            Debug.Log($"{selectedTurret.id} upgrade yapýldý! Level: {selectedTurret.level}");

            GetSelectedTurretData(selectedTurret);
        }
        else
        {
            Debug.Log("Yeterli para yok!");
        }
    }
}
