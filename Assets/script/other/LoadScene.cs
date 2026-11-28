using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static LoadScene;
[Serializable]
public class SceneData
{
    public int currScene;
    public bool isFinsihStart;
}
public class LoadScene : MonoBehaviour
{

    public static LoadScene instance;
    public Slider slider;
    public GameObject FinshTextObject;
    public GameObject CanvasObject;
    public GameObject loadingTextObject;
    [SerializeField] public SceneData sceneData;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        //锁帧
        Application.targetFrameRate = 80;
        //默认分辨率
        Screen.SetResolution(2560, 1600, true);

        if (sceneData == null)
        {
            sceneData = new SceneData();
        }

        PauseManager.saveButton += SaveScene;
    }
     void SaveScene()
    {
        sceneData.isFinsihStart = doorManager.instance.isFinishBeginner;
        SaveSystem.SaveData("sceneData", sceneData);
        Debug.Log("sceneData保存成功");
    }

    public void LoadScene1(int Index1)
    {
        AudioManager.instance.playPressButtonAudio();
        CanvasObject.SetActive(true);
        StartCoroutine(enumerator(Index1));
    }


    IEnumerator enumerator(int Index)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(Index);
        operation.allowSceneActivation = false;
        loadingTextObject.SetActive(true);
        while (!operation.isDone)
        {
            if (slider.value < operation.progress + 0.1f)
            {
                slider.value += Time.deltaTime;
            }
            else
            {
                loadingTextObject.SetActive(false);
                FinshTextObject.SetActive(true);
                if (Input.anyKeyDown)
                {
                    AudioManager.instance.playPressButtonAudio();
                    CanvasObject.SetActive(false);
                    sceneData.currScene = Index;
                    operation.allowSceneActivation = true;
                    slider.value = 0;
                }

            }
            yield return null;
        }
    }
}
