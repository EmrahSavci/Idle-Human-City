using TMPro;
using UnityEngine;

public class BuildBase : MonoBehaviour
{
    [Header("Data Values")]
    [SerializeField] private BuildValuesSO homeFirstValues;
    
    [Space(15)]
    [Header("Referances")]
    [SerializeField] private HomeData homeData;

    [SerializeField] private Build[] _childHomes;
    [SerializeField] private MeshRenderer buildBuyArea;
    [SerializeField] private TextMeshProUGUI buildBuyMoneyAmountText;
    [SerializeField] private Material buyAreaEnableMat;
    [SerializeField] private Material buyAreaDisableMat;

    private void OnEnable()
    {
        MoneyManager.Instance.OnMoneyChanged += OnChangedMoney;
    }

    private void OnDisable()
    {
        MoneyManager.Instance.OnMoneyChanged-= OnChangedMoney;
    }
    private void OnMouseDown()
    {
        UpdatePanels.instance.ShowHomeUpdatePanel(homeData, homeFirstValues.blockName, homeFirstValues.homeName);
    }
    void Start()
    {
        homeData = SaveManager.Instance.GetHome(homeFirstValues._homeID);
        if(homeData == null )
        {
            homeData=new HomeData();

            homeData.homeID = homeFirstValues._homeID;
            homeData.isActive = homeFirstValues.isOpen;
            homeData.homeIndex = homeFirstValues.homeIndex;
            homeData.homeLevel = homeFirstValues.homeLevel;
            homeData.totalHumanCount = homeFirstValues.totalHumanCount;
            homeData.currentHumanCount = homeFirstValues.currentHumanCount;
            homeData.updateMoneyAmount = homeFirstValues.updateMoneyAmount;
            homeData.earnMoneyTimer = homeFirstValues.earnTimer;
            homeData.autoCollectMoneyAmount = homeFirstValues.autoCollectMoneyAmount;
            homeData.x3MoneyAmount = homeFirstValues.x3MoneyAmount;
            homeData.firstEarnMoneyAmount = homeFirstValues.homeOpenMoneyAmount;
            homeData.isAutoCollectBuying = false;
            homeData.isx3Buying = false;
            SaveManager.Instance.OpenOrUpdateHome(homeData);
            SaveManager.Instance.Save();
        }
        OnChangedMoney(MoneyManager.Instance.Money);
    }
    public void OnChangedMoney(long money)
    {
        buildBuyMoneyAmountText.text = MoneyManager.Instance.FormatMoney(homeFirstValues.homeOpenMoneyAmount)+"$";
        if(SaveManager.Instance.gameData.totalMoney < money)
        {
            buildBuyArea.material = buyAreaDisableMat;
        }
        else
        {
            buildBuyArea.material= buyAreaEnableMat;

        }
    }
    
}
