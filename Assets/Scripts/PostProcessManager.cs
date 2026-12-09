using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class PostProcessManager : MonoBehaviour
{
    [SerializeField] private Volume _postProcessVolume;
    [SerializeField] private Slider _contrastSlider, _brightnessSlider;
    private ColorAdjustments _colorAdjustments;
    private const string _contrast = "Contrast", _brightness = "Brightness";

    private void Awake()
    {
        Init();
    }

    private void Init()
    {
        if (_postProcessVolume.profile.TryGet(out _colorAdjustments))
        {
            //set override state on color adjustments and post exposure instance for user interaction
            _colorAdjustments.contrast.overrideState = true;
            _colorAdjustments.postExposure.overrideState = true;

            //load data from Player Prefs
            _colorAdjustments.contrast.value = PlayerPrefs.GetFloat(_contrast);
            _colorAdjustments.postExposure.value = PlayerPrefs.GetFloat(_brightness);
        }
        else
            Debug.LogWarning("You Probably need to assign the Post Process Volume in the Inspector.");
    }

    public void Contrast(float value)
    {
        if (_colorAdjustments != null)
            _colorAdjustments.contrast.value = value;
    }

    public void Brightness(float value)
    {
        if (_colorAdjustments != null)
            _colorAdjustments.postExposure.value = value;
    }

    public void ResetPostProcessing()
    {
        _colorAdjustments.contrast.value = 0f;
        _colorAdjustments.postExposure.value = 0f;
        _brightnessSlider.value = 0f;
        _contrastSlider.value = 0f;
    }
}
