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
        try
        {
            if (SaveSystem.ReadData<SceneData>("sceneData") != null && 
                SaveSystem.ReadData<SceneData>("sceneData").currScene != default(int))
            {
                startText.text = "继续";
                doorManager.instance.isFinishBeginner=SaveSystem.ReadData<SceneData>("sceneData").isFinsihStart;
            }
            else
            {
                startText.text = "开始";
            }
        }
        catch
        {
            startText.text = "开始";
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
        if (!doorManager.instance.isFinishBeginner)
        {
            LoadScene.instance.LoadScene1(1);
        }
        else
        {
            if (SaveSystem.ReadData<SceneData>("sceneData") != null &&
                SaveSystem.ReadData<SceneData>("sceneData").currScene != default(int))
            {
                LoadScene.instance.LoadScene1(SaveSystem.ReadData<SceneData>("sceneData").currScene);
                return;
            }
            LoadScene.instance.LoadScene1(2);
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
