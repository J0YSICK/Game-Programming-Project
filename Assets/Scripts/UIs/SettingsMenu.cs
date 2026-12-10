using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.Cinemachine;

public class SettingsMenu : MonoBehaviour
{
    public static float Sensitivity { get; private set; } = 1f;

    [Header("Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Slider brightnessSlider;

    [Header("Scene objects (found automatically by name/type)")]
    [SerializeField] private string musicObjectName = "MusicPlayer";

    private const string MusicKey = "settings_music";
    private const string VolumeKey = "settings_volume";
    private const string SensitivityKey = "settings_sensitivity";
    private const string BrightnessKey = "settings_brightness";

    private AudioSource music;
    private float musicBaseVolume = 1f;

    private CinemachineInputAxisController lookInput;
    private readonly List<float> baseGains = new List<float>();
    private readonly List<float> baseLegacyGains = new List<float>();

    private Color baseAmbientLight;
    private float baseAmbientIntensity;

    private void Awake()
    {
        FindSceneObjects();

        Setup(musicSlider, 0f, 1f, MusicKey, 1f, ApplyMusic);
        Setup(volumeSlider, 0f, 1f, VolumeKey, 1f, ApplyVolume);
        Setup(sensitivitySlider, 0.25f, 2f, SensitivityKey, 1f, ApplySensitivity);
        Setup(brightnessSlider, -1f, 1.5f, BrightnessKey, 0f, ApplyBrightness);
    }


    private void Setup(Slider slider, float min, float max, string key, float defaultValue,
                       System.Action<float> apply)
    {
        float saved = PlayerPrefs.GetFloat(key, defaultValue);
        apply(saved);

        if (slider == null) return;
        slider.minValue = min;
        slider.maxValue = max;
        slider.SetValueWithoutNotify(saved);
        slider.onValueChanged.AddListener(value =>
        {
            apply(value);
            PlayerPrefs.SetFloat(key, value);
        });
    }

    private void FindSceneObjects()
    {
        GameObject musicObject = GameObject.Find(musicObjectName);
        if (musicObject != null)
        {
            music = musicObject.GetComponent<AudioSource>();
            if (music != null) musicBaseVolume = music.volume;
        }

        lookInput = FindFirstObjectByType<CinemachineInputAxisController>();
        if (lookInput != null)
        {
            foreach (var controller in lookInput.Controllers)
            {
                baseGains.Add(controller.Input.Gain);
                baseLegacyGains.Add(controller.Input.LegacyGain);
            }
        }

        baseAmbientLight = RenderSettings.ambientLight;
        baseAmbientIntensity = RenderSettings.ambientIntensity;
    }

    private void ApplyMusic(float value)
    {
        if (music != null) music.volume = musicBaseVolume * value;
    }

    private void ApplyVolume(float value)
    {
        AudioListener.volume = value;   // music, sound effects, footsteps
    }

    private void ApplySensitivity(float value)
    {
        Sensitivity = value;
        if (lookInput == null) return;

        for (int i = 0; i < lookInput.Controllers.Count && i < baseGains.Count; i++)
        {
            lookInput.Controllers[i].Input.Gain = baseGains[i] * value;
            lookInput.Controllers[i].Input.LegacyGain = baseLegacyGains[i] * value;
        }
    }

    private void ApplyBrightness(float value)
    {
        RenderSettings.ambientLight = baseAmbientLight * (1f + value);
        RenderSettings.ambientIntensity = baseAmbientIntensity * (1f + value);
        DynamicGI.UpdateEnvironment();   // update the lighting in the scene
    }
}