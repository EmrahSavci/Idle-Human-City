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

    public GameObject _peopleCountPanel;
    [SerializeField] private TextMeshProUGUI _peopleCountText;

    [SerializeField] private GameObject _moneyPrefab;
    public RectTransform moneyMovePoint;


    void Start()
    {
        LeanTween.moveLocalZ(_moneyPanel, 0.6f, 0.3f).setLoopPingPong();
        InvokeRepeating(nameof(SpawnMoneyPrefab), 1, 2);
    }

   void SpawnMoneyPrefab()
    {
      GameObject _money= Instantiate(_moneyPrefab,Vector3.zero, Quaternion.identity,transform.GetChild(0).transform);

        LeanTween.move(_money, moneyMovePoint, 2);

    }
    public void UpdateHumanCountAtHome(int currentCount, int maxCount)
    {
        _peopleCountText.text = currentCount.ToString()+"/"+maxCount.ToString();
    }
}
