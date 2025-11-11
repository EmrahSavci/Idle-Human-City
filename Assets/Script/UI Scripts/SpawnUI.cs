using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;
using Cysharp.Threading.Tasks;

public class SpawnUI : MonoBehaviour
{
    public static SpawnUI instance { get; private set; }

    [SerializeField] private Sprite greyButton;
    [Header("Referances")]
    [Header("Capacity Button")]
    [SerializeField] private Button _capacityButton;
    [SerializeField] private Sprite _capacityButtonActiveSprite;
    [SerializeField] private TextMeshProUGUI _capacityText;
    [SerializeField] private TextMeshProUGUI _capacityMoneyText;

    [Space(15)]
    [Header("Spawn Button")]
    [SerializeField] private Button _spawnButton;
    [SerializeField] private Sprite _spawnButtonActiveSprite;
    [SerializeField] private TextMeshProUGUI _spawnMoneyText;
    [SerializeField] private Image _spawnHumanImage;
    [SerializeField] private bool isCanSpawn = true;
    [Space(15)]
    [Header("Spawn Speed Button")]
    [SerializeField] private Button _spawnSpeedButton;
    [SerializeField] private Sprite _spawnSpeedButtonActiveSprite;
    [SerializeField] private TextMeshProUGUI _spawnSpeedMoneyText;
    [SerializeField] private TextMeshProUGUI _spawnSpeedTimerText;

    [SerializeField] private HumanSpawnData _spawnData;
    [SerializeField] private MoneyManager _moneyManager;
    private void Awake()
    {
        instance = this;
    }
    private void OnEnable()
    {
        _moneyManager.OnMoneyChanged += OnEarnMoney;
    }
    private void OnDisable()
    {
        _moneyManager.OnMoneyChanged -= OnEarnMoney;
    }
    void Start()
    {
        _spawnData = SaveManager.Instance.gameData.humanSpawnData;

        //Buttons Click Event
        _capacityButton.onClick.AddListener(CapacityButtonClick);
        _spawnButton.onClick.AddListener(SpawnButtonClick);
        _spawnSpeedButton.onClick.AddListener(SpawnSpeedButtonClick);

        GetHumanSpawnData(_spawnData);
    }
    public void OnEarnMoney(long money)
    {
        GetHumanSpawnData(_spawnData);
    }
    public void GetHumanSpawnData(HumanSpawnData data)
    {
        //Capacity Button Values
        _capacityText.text = data.curretHumanCount + "/" + data.maxSpawnCount;
        _capacityMoneyText.text = "$" + MoneyManager.Instance.FormatMoney(data.capacityMoney);
        MoneyControll(_capacityButton.GetComponent<Image>(), _capacityButtonActiveSprite, data.capacityMoney);

        //Spawn button value

        _spawnMoneyText.text = "$" + MoneyManager.Instance.FormatMoney((long)data.spawnHumanMoney);
        MoneyControll(_spawnButton.GetComponent<Image>(), _spawnButtonActiveSprite, (long)data.spawnHumanMoney);


        //Spawn Speed Button Value
        _spawnSpeedMoneyText.text = "$" + MoneyManager.Instance.FormatMoney(data.spawnSpeedMoney);
        _spawnSpeedTimerText.text = data.spawnSpeedTimer + "s/Human";
        MoneyControll(_spawnSpeedButton.GetComponent<Image>(), _spawnSpeedButtonActiveSprite, data.spawnSpeedMoney);

        MoneyManager.Instance.UpdateMoneyUI(MoneyManager.Instance.Money);
    }
    void SpawnButtonClick()
    {
        if (MoneyManager.Instance.SpendMoney((int)_spawnData.spawnHumanMoney) || _spawnData.curretHumanCount >= _spawnData.maxSpawnCount || !isCanSpawn)
        {
            isCanSpawn = false;

            _spawnData.spawnHumanMoney += 0.2f;
            _spawnData.curretHumanCount++;
            _capacityText.text = _spawnData.curretHumanCount + "/" + _spawnData.maxSpawnCount;
            SaveManager.Instance.Save();

            //Spawn Human Event
            SpawnHumanManager.instance.spawnHuman?.Invoke();

            //Image fill amount
            SpawnButtonImageFill();
        }




    }
    void SpawnButtonImageFill()
    {
        _spawnHumanImage.fillAmount = 0;
        _spawnButton.GetComponent<Image>().sprite = greyButton;
        LeanTween.value(0, 1, _spawnData.spawnSpeedTimer).setOnUpdate((float value) => _spawnHumanImage.fillAmount = value).setOnComplete(() =>
        {
            isCanSpawn = true;
            GetHumanSpawnData(_spawnData);
        });

    }
    void CapacityButtonClick()
    {
        if (MoneyManager.Instance.SpendMoney((int)_spawnData.capacityMoney))
        {
            _spawnData.capacityMoney += (int)(_spawnData.capacityMoney * 0.5f);
            _spawnData.maxSpawnCount++;
            SaveManager.Instance.Save();
            GetHumanSpawnData(_spawnData);
        }


    }
    void SpawnSpeedButtonClick()
    {
        if (MoneyManager.Instance.SpendMoney((int)_spawnData.spawnSpeedMoney)) ;

        {
            _spawnData.spawnSpeedMoney += (int)(_spawnData.spawnSpeedMoney * 0.5f);
            _spawnData.spawnSpeedTimer -= 0.1f;
            SaveManager.Instance.Save();
            GetHumanSpawnData(_spawnData);
        }

    }
    void MoneyControll(Image buttonImage, Sprite activeButtonSprite, long buttonMoneyAmount)
    {
        if (SaveManager.Instance.gameData.totalMoney < buttonMoneyAmount)
            buttonImage.sprite = greyButton;
        else
            buttonImage.sprite = activeButtonSprite;
    }

}
