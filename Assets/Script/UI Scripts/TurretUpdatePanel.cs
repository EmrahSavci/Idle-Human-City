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
    [Header("Healty")]
    [SerializeField] private Slider turretHealtyBar;
    [SerializeField] private TextMeshProUGUI healtyBarValue_Text;
    [SerializeField] private TextMeshProUGUI healtyUpdateValue_Text;

    [Space(10)]
    [Header("Damage")]
    [SerializeField] private Slider turretDamageBar;
    [SerializeField] private TextMeshProUGUI damageBarValue_Text;
    [SerializeField] private TextMeshProUGUI damageUpdateValue_Text;

    [Space(10)]
    [Header("Fire Rate")]
    [SerializeField] private Slider turretFireRateBar;
    [SerializeField] private TextMeshProUGUI firerateBarValue_Text;
    [SerializeField] private TextMeshProUGUI firerateUpdateValue_Text;

    [Space(10)]
    [Header("Radius")]
    [SerializeField] private Slider turretRadiusBar;
    [SerializeField] private TextMeshProUGUI radiusBarValue_Text;
    [SerializeField] private TextMeshProUGUI radiusUpdateValue_Text;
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

        healtyBarValue_Text.text = turret.health.ToString();
        damageBarValue_Text.text = turret.damage.ToString();
        firerateBarValue_Text.text = turret.fireRate.ToString();
        radiusBarValue_Text.text = turret.range.ToString();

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
        //eðer yeterli para var ise güncelle
        if (MoneyManager.Instance.SpendMoney(selectedTurret.upgradeCost))
        {
          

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

            UpdateBarValues(selectedTurret);
        }
        else
        {
            Debug.Log("Yeterli para yok!");
        }
    }

    void UpdateBarValues(TurretData turret)
    {
       
        //Healty bar value animation
        float currentHealtyBarValue = turretHealtyBar.value;
        LeanTween.value(currentHealtyBarValue, turret.health, 0.5f).setOnUpdate((float value)=>turretHealtyBar.value=value);
        healtyBarValue_Text.text = turret.health.ToString();
        healtyUpdateValue_Text.text="+"+(turret.health-currentHealtyBarValue).ToString();

        float currentDamageBarValue = turretDamageBar.value;
        LeanTween.value(currentDamageBarValue, turret.damage, 0.5f).setOnUpdate((float value) => turretDamageBar.value = value);
        damageBarValue_Text.text = turret.damage.ToString();
        damageUpdateValue_Text.text = "+" + (turret.damage - currentDamageBarValue).ToString();

        float currentFireRateBarValue = turretFireRateBar.value;
        LeanTween.value(currentFireRateBarValue, turret.fireRate, 0.5f).setOnUpdate((float value) => turretFireRateBar.value = value);
        firerateBarValue_Text.text = turret.fireRate.ToString();
        firerateUpdateValue_Text.text = "+" + (turret.fireRate - currentFireRateBarValue).ToString();

        float currentRadiusBarValue = turretRadiusBar.value;
        LeanTween.value(currentRadiusBarValue, turret.range, 0.5f).setOnUpdate((float value) => turretRadiusBar.value = value);
        radiusBarValue_Text.text = turret.range.ToString();
        radiusUpdateValue_Text.text = "+" + (turret.range - currentRadiusBarValue).ToString();

        GetSelectedTurretData(turret);

    }
}
