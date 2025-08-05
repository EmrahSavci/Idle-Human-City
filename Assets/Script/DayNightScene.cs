using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using System;

public class DayNightScene : MonoBehaviour
{
    public static DayNightScene instance;

    public Light directionalLight;
    public Volume postProcessVolume;

    [Header("Lighting Colors")]
    public Color dayLightColor = Color.white;
    public Color nightLightColor = new Color(0.2f, 0.3f, 0.6f);
    public float dayLightIntensity = 1f;
    public float nightLightIntensity = 0.1f;

    [Header("Ambient Lighting")]
    public Color dayAmbientColor = new Color(1f, 1f, 1f);
    public Color nightAmbientColor = new Color(0.05f, 0.05f, 0.1f);

    [Header("Post Processing")]
    public float dayExposure = 0f;
    public float nightExposure = -2f;
    public Color dayColorFilter = Color.white;
    public Color nightColorFilter = new Color(0.4f, 0.4f, 0.6f);
    public float dayBloom = 0f;
    public float nightBloom = 2f;
    public float minClamp = 0f;
    public float maxClamp = 10f;
    [Header("Cycle Settings")]
    public float transitionDuration = 3f; // Lerp süresi
    public float dayDuration = 60f;
    public float nightDuration = 60f;

    private float timer;
    private bool isNight;
    private float transitionProgress;

    public Action<bool> isNightAction;
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        timer = 0f;
        transitionProgress = 1f;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (!isNight && timer >= dayDuration)
        {
            timer = 0f;
            isNight = true;
            transitionProgress = 0f;
           
        }
        else if (isNight && timer >= nightDuration)
        {
            timer = 0f;
            isNight = false;
            transitionProgress = 0f;
            
        }
       
        if (transitionProgress < 1f)
        {
            transitionProgress += Time.deltaTime / transitionDuration;
            UpdateLighting(transitionProgress);
        }
    }

    private void UpdateLighting(float t)
    {
        // Directional Light
       // directionalLight.color = Color.Lerp(isNight ? dayLightColor : nightLightColor, isNight ? nightLightColor : dayLightColor, t);
       // directionalLight.intensity = Mathf.Lerp(isNight ? dayLightIntensity : nightLightIntensity, isNight ? nightLightIntensity : dayLightIntensity, t);

        // Ambient Light
        //RenderSettings.ambientLight = Color.Lerp(isNight ? dayAmbientColor : nightAmbientColor, isNight ? nightAmbientColor : dayAmbientColor, t);

        //// Post-processing
        if (postProcessVolume.profile.TryGet<ColorAdjustments>(out var colorAdjust))
        {
            colorAdjust.postExposure.value = Mathf.Lerp(isNight ? dayExposure : nightExposure, isNight ? nightExposure : dayExposure, t);
            //colorAdjust.colorFilter.value = Color.Lerp(isNight ? dayColorFilter : nightColorFilter, isNight ? nightColorFilter : dayColorFilter, t);
        }

        if (postProcessVolume.profile.TryGet<Bloom>(out var bloom) && colorAdjust.postExposure.value<=-2)
        {
            bloom.intensity.value = Mathf.Lerp(isNight ? dayBloom : nightBloom, isNight ? nightBloom : dayBloom, t*2);
            bloom.clamp.value = Mathf.Lerp(isNight ? minClamp : maxClamp, isNight ? maxClamp : minClamp, t);
            isNightAction?.Invoke(true);
        }
        else
            isNightAction?.Invoke(false);
    }
}
