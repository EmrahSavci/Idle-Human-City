using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HomeUpdatePanel : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI _blockTitle_Text;
    [SerializeField] private TextMeshProUGUI _buildName_Text;
    [SerializeField] private TextMeshProUGUI _buildLevel_Text;
    [SerializeField] private TextMeshProUGUI _earnMoneyAmount_Text;
    [SerializeField] private TextMeshProUGUI _earnTimer_Text;

    [Space(20)]
    [Header("Update Button")]
    [SerializeField] private Button _updateButton;
    [SerializeField] private Image _updateButtonImage;
    [SerializeField] private TextMeshProUGUI _updateButtonMoney_Text;

    [Space(10)]
    [Header("3X Earn Button")]
    [SerializeField] private Button _x3EarnButton;
    [SerializeField] private Image _x3ButtonImage;
    [SerializeField] private TextMeshProUGUI _x3ButtonMoney_Text;

    [Space(10)]
    [Header("Auto Collect Button")]
    [SerializeField] private Button _autoCollectButton;
    [SerializeField] private Image _autoButtonImage;
    [SerializeField] private TextMeshProUGUI _autoButtonMoney_Text;

    [Space(10)]
    [Header("Button Sprites")]
    [SerializeField] private Sprite _greenButtonSprite;
    [SerializeField] private Sprite _greyButtonSprite;

    [Space(10)]
    [Header("Level Slider Bar")]
    [SerializeField] private Slider _levelSliderBar;

    [Space(10)]
    [Header("Home Image")]
    [SerializeField] private Image homeImage;
    
    

    [Space(10)]
    public HomeData homeData;

    private void OnEnable()
    {
        MoneyManager.Instance.OnMoneyChanged += ButtonClickableControll;
    }
    private void OnDisable()
    {
        MoneyManager.Instance.OnMoneyChanged -= ButtonClickableControll;
    }
    private void Start()
    {
        //
        _updateButton.onClick.AddListener(UpdateHome);
        _autoCollectButton.onClick.AddListener(BuyAutoCollect);
        _x3EarnButton.onClick.AddListener(Buy3XEarn);

        _levelSliderBar.maxValue = 25;
        ButtonClickableControll(SaveManager.Instance.gameData.totalMoney);
    }
    public void GetBuildData(HomeData buildData,string blockName,string homeName)
    {
        homeData = buildData;
        
        _blockTitle_Text.text = blockName;
        _buildName_Text.text = homeName;

        _buildLevel_Text.text ="LEVEL:"+buildData.homeLevel;
        _earnMoneyAmount_Text.text = "Earn:$" + MoneyManager.Instance.FormatMoney((long)(buildData.firstEarnMoneyAmount/buildData.earnMoneyTimer)) + "/s";
        _earnTimer_Text.text = "Timer:" + buildData.earnMoneyTimer;

        //Get Update button value
        _updateButtonMoney_Text.text = "$" + MoneyManager.Instance.FormatMoney(buildData.updateMoneyAmount);

        //Get Auto Collect Button Value
        _autoButtonMoney_Text.text = "$" + MoneyManager.Instance.FormatMoney(buildData.autoCollectMoneyAmount);
        if (buildData.isAutoCollectBuying)
            _autoCollectButton.interactable = false;

        //Get x3 Earn button Value
        _x3ButtonMoney_Text.text = "$" + MoneyManager.Instance.FormatMoney(buildData.x3MoneyAmount);
        if(buildData.isx3Buying)
            _x3EarnButton.interactable = false;


        _levelSliderBar.value = buildData.barValue;
        if (homeData.barValue % 25 == 0)
        {
            _levelSliderBar.value = 0;
            homeData.barValue =1;
            homeData.homeIndex++;
            if (homeData.homeIndex >= 1)
                homeData.homeIndex = 1;

            SaveManager.Instance.OpenOrUpdateHome(homeData);
            SaveManager.Instance.Save();
        }

        homeImage.sprite = buildData.homeImage[homeData.homeIndex];
        
    }
    public void ButtonClickableControll(long totalMoney)
    {
        if (totalMoney >= homeData.updateMoneyAmount)
            _updateButtonImage.sprite = _greenButtonSprite;
        else
            _updateButtonImage.sprite = _greyButtonSprite;

        if (totalMoney >= homeData.x3MoneyAmount)
            _x3ButtonImage.sprite = _greenButtonSprite;
        else
            _x3ButtonImage.sprite = _greyButtonSprite;

        if (totalMoney >= homeData.autoCollectMoneyAmount)
            _autoButtonImage.sprite = _greenButtonSprite;
        else
            _autoButtonImage.sprite = _greyButtonSprite;
    }
    public void UpdateHome()
    {
        if(MoneyManager.Instance.SpendMoney((int)homeData.updateMoneyAmount) && homeData.homeIndex<2)
        {
            homeData.homeLevel++;
            homeData.barValue++;
            homeData.updateMoneyAmount +=(long)(homeData.updateMoneyAmount * 0.5f);
            homeData.firstEarnMoneyAmount = homeData.firstEarnMoneyAmount + (homeData.homeLevel * 2);
            SaveManager.Instance.OpenOrUpdateHome(homeData);
            SaveManager.Instance.Save();
            GetBuildData(homeData, _blockTitle_Text.text, _buildName_Text.text);
        }
    }
    public void Buy3XEarn()
    {

    }
    public void BuyAutoCollect()
    {

    }
}
