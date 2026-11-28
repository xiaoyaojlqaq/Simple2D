using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseCanvace;
    public static event UnityAction saveButton = null;

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            pauseCanvace.SetActive(!pauseCanvace.activeInHierarchy);
            Pause();
        }
    }

    bool isPaused;
    public void Pause()
    {
        AudioManager.instance.playPressButtonAudio();
        isPaused =!isPaused;
        if (isPaused)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
    }
    public void Exit()
    {
        AudioManager.instance.playPressButtonAudio();
        Application.Quit();
    }

    public void ReturnToMeun()
    {
        AudioManager.instance.playPressButtonAudio();
        SaveGame();
        try
        {
            DontDestryObejct.instance.destryObjects();
        }
        catch
        {

        }
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
    }

    public void ReStart()
    {
        DontDestryObejct.instance.destryObjects();
        SaveSystem.DeleteData("playerData");
        SaveSystem.DeleteData("sceneData");
        SaveSystem.DeleteData("inventoryData");
        LoadScene.instance.LoadScene1(0);

    }

    public void SaveData()
    {
        SaveGame();
    }

    void SaveGame()
    {
        saveButton?.Invoke();
    }
}
