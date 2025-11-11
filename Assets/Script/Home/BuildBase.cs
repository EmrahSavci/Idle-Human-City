using TMPro;
using UnityEngine;

public class BuildBase : MonoBehaviour
{
    [Header("Data Values")]
    [SerializeField] private BuildValuesSO homeFirstValues;
    
    [Space(15)]
    [Header("Referances")]
    [SerializeField] private HomeData homeData;
    [SerializeField] private BuildMoneyPanel homeMoneyPanel;
    [SerializeField] private Build[] _childHomes;
    [SerializeField] private MeshRenderer buildBuyArea;
    [SerializeField] private TextMeshProUGUI buildBuyMoneyAmountText;
    [SerializeField] private Material buyAreaEnableMat;
    [SerializeField] private Material buyAreaDisableMat;

    private void OnEnable()
    {
       
    }

    private void OnDisable()
    {
        MoneyManager.Instance.OnMoneyChanged-= OnChangedMoney;
    }
    private void OnMouseDown()
    {
        if (homeData.isActive)
            UpdatePanels.instance.ShowHomeUpdatePanel(homeData, homeFirstValues.blockName, homeFirstValues.homeName);
        else if(MoneyManager.Instance.SpendMoney((int)homeData.firstEarnMoneyAmount))
        {
            OpenedHome();
            homeData.isActive = true;
            SaveManager.Instance.OpenOrUpdateHome(homeData);
            SaveManager.Instance.Save();
        }
    }
    private void Awake()
    {
        homeMoneyPanel = GetComponentInChildren<BuildMoneyPanel>();
    }
    void Start()
    {
        MoneyManager.Instance.OnMoneyChanged += OnChangedMoney;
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
            homeData.barValue = homeFirstValues.barValue;
            homeData.homeImage = homeFirstValues.homeImage;
            SaveManager.Instance.OpenOrUpdateHome(homeData);
            SaveManager.Instance.Save();
        }
        if (homeData.isActive)
        {
            OpenedHome();
            
        }
        else
        OnChangedMoney(MoneyManager.Instance.Money);
    }
    void OpenedHome()
    {
        buildBuyArea.gameObject.SetActive(false);
        _childHomes[homeData.homeIndex].gameObject.SetActive(true);

        homeMoneyPanel.homeData = homeData;
        homeMoneyPanel._peopleCountPanel.gameObject.SetActive(true);
        homeMoneyPanel.UpdateHumanCountAtHome(homeData.currentHumanCount, homeData.totalHumanCount);

        if (homeData.currentHumanCount != homeData.totalHumanCount)
        {
            _childHomes[homeData.homeIndex].Init();


        }
        else
            homeMoneyPanel.CircleBarFill(homeData.earnMoneyTimer);
    }
    public void OnChangedMoney(long money)
    {
        buildBuyMoneyAmountText.text = MoneyManager.Instance.FormatMoney(homeFirstValues.homeOpenMoneyAmount)+"$";
        if(SaveManager.Instance.gameData.totalMoney < homeFirstValues.homeOpenMoneyAmount)
        {
            buildBuyArea.material = buyAreaDisableMat;
        }
        else
        {
            buildBuyArea.material= buyAreaEnableMat;

        }
    }
    public void GetHuman()
    {
        homeData.currentHumanCount++;
        homeMoneyPanel.UpdateHumanCountAtHome(homeData.currentHumanCount, homeData.totalHumanCount);
        if(homeData.currentHumanCount>=homeData.totalHumanCount)
        {
            homeMoneyPanel.CircleBarFill(homeData.earnMoneyTimer);
        }
        SaveManager.Instance.OpenOrUpdateHome(homeData);
        SaveManager.Instance.Save();
    }
    public void DeathHuman()
    {

    }
}
