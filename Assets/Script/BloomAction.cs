using UnityEngine;

public class BloomAction : MonoBehaviour
{
    [SerializeField] GameObject bloomEffectObject;
    DayNightScene nightScene;

    private void Awake()
    {
        nightScene=GameObject.FindAnyObjectByType<DayNightScene>();
    }
    public void BloomEffectActive(bool bloom)
    {
        bloomEffectObject.SetActive(bloom);
    }
    private void OnEnable()
    {
        nightScene.isNightAction += BloomEffectActive;
    }
    private void OnDisable()
    {
        nightScene.isNightAction -= BloomEffectActive;
    }
}
