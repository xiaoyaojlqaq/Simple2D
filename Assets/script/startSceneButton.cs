using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static LoadScene;

public class startSceneButton : MonoBehaviour
{
    public Toggle FullScreenButton;
    public Dropdown ResolutionDropdown;
    public GameObject settingPanel;
    public Text startText;

    private void Start()
    {
        if (TryGetSavedSceneIndex(out _))
        {
            SetStartText("继续");
            SceneData savedScene = SaveSystem.ReadData<SceneData>("sceneData");
            if (doorManager.instance != null)
            {
                doorManager.instance.isFinishBeginner = savedScene.isFinsihStart;
            }
        }
        else
        {
            SetStartText("开始");
        }
    }

    public void ExitGame()
    {
        Application.Quit();
        AudioManager.instance.playPressButtonAudio();
    }

    public void OpenFullScreen()
    {
        AudioManager.instance.playPressButtonAudio();
        Screen.fullScreen = FullScreenButton.isOn;

    }
    public void OpenSetting()
    {
        AudioManager.instance.playPressButtonAudio();
        settingPanel.SetActive(true);
    }
    public void StartButton()
    {
        if (TryGetSavedSceneIndex(out int savedSceneIndex))
        {
            LoadScene.instance.LoadScene1(savedSceneIndex);
            return;
        }

        LoadScene.instance.LoadScene1(
            doorManager.instance.isFinishBeginner ? 2 : 1);
    }

    bool TryGetSavedSceneIndex(out int sceneIndex)
    {
        sceneIndex = 0;
        SceneData savedScene = SaveSystem.ReadData<SceneData>("sceneData");
        if (savedScene == null || savedScene.currScene <= 0 ||
            savedScene.currScene >= SceneManager.sceneCountInBuildSettings)
        {
            return false;
        }

        sceneIndex = savedScene.currScene;
        return true;
    }

    void SetStartText(string text)
    {
        if (startText != null)
        {
            startText.text = text;
        }
    }

    public void SetResolution()
    {
        switch (ResolutionDropdown.value)
        {
            case 0:
                Screen.SetResolution(2560, 1600, FullScreenButton.isOn);
                break;
            case 1:
                Screen.SetResolution(800, 600, FullScreenButton.isOn);
                break;
            case 2:
                Screen.SetResolution(900, 500, FullScreenButton.isOn);
                break;
        }
    }

}
