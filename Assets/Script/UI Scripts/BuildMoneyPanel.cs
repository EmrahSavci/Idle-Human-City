using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildMoneyPanel : MonoBehaviour
{

    [Header("UI Referances")]
    [SerializeField] private GameObject _moneyPanel;
    [SerializeField] private TextMeshProUGUI _buildEarnMoneyCountText;
    [SerializeField] private Button _buildTakeMoneyButton;

    [SerializeField] private GameObject _circleBarPanel;
    [SerializeField] private Image _fillBar1;
    [SerializeField] private Image _fillBar2;
    public float _barFillAmountTimer;
    public GameObject _peopleCountPanel;
    [SerializeField] private TextMeshProUGUI _peopleCountText;

    [SerializeField] private GameObject moneyPrefab;         // Para prefabı (Image içeren)
    [SerializeField] private RectTransform moneyIconTarget;  // Ana canvas üzerindeki para ikonu (RectTransform)
    [SerializeField] private Canvas mainCanvas;               // Ana canvas (Screen Space)
    [SerializeField] private Canvas worldCanvas;

    public HomeData homeData;
    void Start()
    {
        _buildTakeMoneyButton.onClick.AddListener(() => CircleBarFill(homeData.earnMoneyTimer));
        _buildTakeMoneyButton.onClick.AddListener(TakeMoney);
        LeanTween.moveLocalZ(_moneyPanel, 0.6f, 0.3f).setLoopPingPong();
        InvokeRepeating(nameof(SpawnMoneyPrefab), 1, 2);
    }

    void SpawnMoneyPrefab()
    {
       
       

        // 2️⃣ Hedefin ekran pozisyonunu hesapla
        Vector3 targetScreenPos = Camera.main.WorldToScreenPoint(worldCanvas.transform.position);
        GameObject money = Instantiate(moneyPrefab,targetScreenPos,Quaternion.identity, mainCanvas.transform);
        // 3️⃣ Hedefin world canvas içindeki pozisyonunu bul


        // 4️⃣ LeanTween ile hareket ettir
        LeanTween.move(money, moneyIconTarget.position, 1.5f)
            .setEaseInOutBack()
            .setOnComplete(() =>
            {
                Destroy(money);
                LeanTween.scale(moneyIconTarget, Vector3.one * 1.2f, 0.4f).setEaseOutBack().setOnComplete(()=>

                {
                    LeanTween.scale(moneyIconTarget, Vector3.one, 0.4f);
                });// Hedefe vardığında sil
            });

    }
    public void UpdateHumanCountAtHome(int currentCount, int maxCount)
    {
        _peopleCountText.text = currentCount.ToString() + "/" + maxCount.ToString();
    }
    public void CircleBarFill(float timer)
    {
        _moneyPanel.SetActive(false);
        _circleBarPanel.SetActive(true);
        LeanTween.cancel(_fillBar1.gameObject);
        LeanTween.cancel(_fillBar2.gameObject);
        LeanTween.value(0, 1, timer).setOnUpdate((float value) => _fillBar1.fillAmount = value);
        LeanTween.value(0, 1, timer).setOnUpdate((float value) => _fillBar2.fillAmount = value).setOnComplete(() =>
        {
            _circleBarPanel.SetActive(false);
            _moneyPanel.SetActive(true);
            _buildEarnMoneyCountText.text = "$" + MoneyManager.Instance.FormatMoney(homeData.firstEarnMoneyAmount);
        });
    }
    public void TakeMoney()
    {
        _moneyPanel.SetActive(false);
        _circleBarPanel.SetActive(true);
        SpawnMoneyPrefab();
        MoneyManager.Instance.AddMoney(homeData.firstEarnMoneyAmount);
    }
}
