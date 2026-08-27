using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cineCameraRange : MonoBehaviour
{
    CinemachineConfiner confiner;
    // Start is called before the first frame update
    void Start()
    {
        confiner=GetComponent<CinemachineConfiner>();
    }

}
