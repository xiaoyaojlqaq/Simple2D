using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class doorManager : MonoBehaviour
{
    public static doorManager instance;
    public int enterDoor;
    public bool isFinishBeginner;
    private void Awake()
    {
        if(instance == null)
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
        SceneData savedScene = SaveSystem.ReadData<SceneData>("sceneData");
        if (savedScene != null)
        {
            isFinishBeginner = savedScene.isFinsihStart;
        }
    }
}
