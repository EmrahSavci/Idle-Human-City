using UnityEngine;

[CreateAssetMenu(fileName ="Build",menuName ="Scriptable Object/New Build")]
public class BuildValuesSO : ScriptableObject
{
    public string blockName = "A Block";
    public string homeName = "Build_1";
    public string _homeID;
    public long homeOpenMoneyAmount = 10;
    public long x3MoneyAmount = 500;
    public long autoCollectMoneyAmount = 600;
    public bool isOpen = false;
    public int totalHumanCount = 5;
    public int currentHumanCount = 0;
    public int homeIndex = 0;
    public int homeLevel = 1;
    public int barValue = 1;
    public long updateMoneyAmount = 100;
    public float earnTimer = 3f;
    public Sprite[] homeImage;
}
