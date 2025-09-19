using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;

/// <summary>
/// 设置面板控制器，负责处理游戏设置
/// </summary>
public class SettingsPanel : MonoBehaviour
{
    [Header("音频设置")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Toggle muteToggle;
    [SerializeField] private AudioMixer audioMixer;

    [Header("显示设置")]
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private TMP_Dropdown textSpeedDropdown;

    [Header("其他设置")]
    [SerializeField] private Toggle autoSaveToggle;
    [SerializeField] private TMP_Dropdown languageDropdown;

    // 分辨率选项
    private Resolution[] resolutions;

    private void Start()
    {
        // 初始化设置
        InitializeSettings();
    }

    /// <summary>
    /// 初始化所有设置
    /// </summary>
    private void InitializeSettings()
    {
        // 初始化音量设置
        InitializeAudioSettings();

        // 初始化显示设置
        InitializeDisplaySettings();

        // 初始化其他设置
        InitializeOtherSettings();
    }

    #region 音频设置

    /// <summary>
    /// 初始化音频设置
    /// </summary>
    private void InitializeAudioSettings()
    {
        // 从PlayerPrefs加载音量设置
        float masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        bool isMuted = PlayerPrefs.GetInt("Muted", 0) == 1;

        // 设置滑块值
        if (masterVolumeSlider) masterVolumeSlider.value = masterVolume;
        if (musicVolumeSlider) musicVolumeSlider.value = musicVolume;
        if (sfxVolumeSlider) sfxVolumeSlider.value = sfxVolume;
        if (muteToggle) muteToggle.isOn = isMuted;

        // 应用音量设置
        SetMasterVolume(masterVolume);
        SetMusicVolume(musicVolume);
        SetSFXVolume(sfxVolume);
        SetMute(isMuted);

        // 添加监听器
        if (masterVolumeSlider) masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        if (musicVolumeSlider) musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        if (sfxVolumeSlider) sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        if (muteToggle) muteToggle.onValueChanged.AddListener(SetMute);
    }

    /// <summary>
    /// 设置主音量
    /// </summary>
    public void SetMasterVolume(float volume)
    {
        if (audioMixer != null)
        {
            // 将线性音量转换为对数音量（dB）
            audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
        }
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    /// <summary>
    /// 设置音乐音量
    /// </summary>
    public void SetMusicVolume(float volume)
    {
        if (audioMixer != null)
        {
            audioMixer.SetFloat("MusicVolume", Mathf.Log10(volume) * 20);
        }
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    /// <summary>
    /// 设置音效音量
    /// </summary>
    public void SetSFXVolume(float volume)
    {
        if (audioMixer != null)
        {
            audioMixer.SetFloat("SFXVolume", Mathf.Log10(volume) * 20);
        }
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    /// <summary>
    /// 设置静音
    /// </summary>
    public void SetMute(bool isMuted)
    {
        if (audioMixer != null)
        {
            audioMixer.SetFloat("MasterVolume", isMuted ? -80f : Mathf.Log10(masterVolumeSlider.value) * 20);
        }
        PlayerPrefs.SetInt("Muted", isMuted ? 1 : 0);
    }

    #endregion

    #region 显示设置

    /// <summary>
    /// 初始化显示设置
    /// </summary>
    private void InitializeDisplaySettings()
    {
        // 初始化分辨率下拉菜单
        InitializeResolutionDropdown();

        // 加载全屏设置
        bool isFullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        if (fullscreenToggle) fullscreenToggle.isOn = isFullscreen;

        // 加载文本速度设置
        int textSpeed = PlayerPrefs.GetInt("TextSpeed", 1);
        if (textSpeedDropdown) textSpeedDropdown.value = textSpeed;

        // 添加监听器
        if (fullscreenToggle) fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
        if (textSpeedDropdown) textSpeedDropdown.onValueChanged.AddListener(SetTextSpeed);
    }

    /// <summary>
    /// 初始化分辨率下拉菜单
    /// </summary>
    private void InitializeResolutionDropdown()
    {
        if (resolutionDropdown == null) return;

        // 获取所有可用分辨率
        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();

        // 创建分辨率选项
        System.Collections.Generic.List<string> options = new System.Collections.Generic.List<string>();
        int currentResolutionIndex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = $"{resolutions[i].width} x {resolutions[i].height} @{resolutions[i].refreshRate}Hz";
            options.Add(option);

            // 检查是否为当前分辨率
            if (resolutions[i].width == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height &&
                resolutions[i].refreshRate == Screen.currentResolution.refreshRate)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();

        // 添加监听器
        resolutionDropdown.onValueChanged.AddListener(SetResolution);
    }

    /// <summary>
    /// 设置分辨率
    /// </summary>
    public void SetResolution(int resolutionIndex)
    {
        if (resolutionIndex < 0 || resolutionIndex >= resolutions.Length) return;

        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen, resolution.refreshRate);
        PlayerPrefs.SetInt("ResolutionIndex", resolutionIndex);
    }

    /// <summary>
    /// 设置全屏模式
    /// </summary>
    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
    }

    /// <summary>
    /// 设置文本显示速度
    /// </summary>
    public void SetTextSpeed(int speedIndex)
    {
        // 0=慢, 1=中, 2=快
        PlayerPrefs.SetInt("TextSpeed", speedIndex);
        
        // 这里可以设置实际的文本速度值
        float textSpeed = 0;
        switch (speedIndex)
        {
            case 0: textSpeed = 0.05f; break; // 慢
            case 1: textSpeed = 0.03f; break; // 中
            case 2: textSpeed = 0.01f; break; // 快
        }
        
        PlayerPrefs.SetFloat("TextSpeedValue", textSpeed);
    }

    #endregion

    #region 其他设置

    /// <summary>
    /// 初始化其他设置
    /// </summary>
    private void InitializeOtherSettings()
    {
        // 加载自动保存设置
        bool autoSave = PlayerPrefs.GetInt("AutoSave", 1) == 1;
        if (autoSaveToggle) autoSaveToggle.isOn = autoSave;

        // 加载语言设置
        int language = PlayerPrefs.GetInt("Language", 0);
        if (languageDropdown) languageDropdown.value = language;

        // 添加监听器
        if (autoSaveToggle) autoSaveToggle.onValueChanged.AddListener(SetAutoSave);
        if (languageDropdown) languageDropdown.onValueChanged.AddListener(SetLanguage);
    }

    /// <summary>
    /// 设置自动保存
    /// </summary>
    public void SetAutoSave(bool autoSave)
    {
        PlayerPrefs.SetInt("AutoSave", autoSave ? 1 : 0);
    }

    /// <summary>
    /// 设置语言
    /// </summary>
    public void SetLanguage(int languageIndex)
    {
        PlayerPrefs.SetInt("Language", languageIndex);
        // 这里可以调用语言管理器来切换语言
        // LanguageManager.Instance.SetLanguage(languageIndex);
    }

    #endregion

    /// <summary>
    /// 保存所有设置
    /// </summary>
    public void SaveSettings()
    {
        PlayerPrefs.Save();
        Debug.Log("设置已保存");
    }

    /// <summary>
    /// 重置所有设置为默认值
    /// </summary>
    public void ResetToDefaults()
    {
        // 重置音频设置
        if (masterVolumeSlider) masterVolumeSlider.value = 1f;
        if (musicVolumeSlider) musicVolumeSlider.value = 1f;
        if (sfxVolumeSlider) sfxVolumeSlider.value = 1f;
        if (muteToggle) muteToggle.isOn = false;

        // 重置显示设置
        if (fullscreenToggle) fullscreenToggle.isOn = true;
        if (textSpeedDropdown) textSpeedDropdown.value = 1;

        // 重置其他设置
        if (autoSaveToggle) autoSaveToggle.isOn = true;
        if (languageDropdown) languageDropdown.value = 0;

        // 保存默认设置
        SaveSettings();
    }
}