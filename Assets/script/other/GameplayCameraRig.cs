using Cinemachine;
using UnityEngine;

[DefaultExecutionOrder(1000)]
public class GameplayCameraRig : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera virtualCamera;
    [SerializeField] private CinemachineConfiner confiner;

    private void Awake()
    {
        ResolveComponents();
        ConfigureOrthographicCamera();
    }

    private void Start()
    {
        ConfigureOrthographicCamera();
        ResolveTarget();
        ResolveBoundary();
    }

    private void LateUpdate()
    {
        if (virtualCamera != null &&
            (virtualCamera.Follow == null || !virtualCamera.Follow.gameObject.activeInHierarchy))
        {
            ResolveTarget();
        }

        if (confiner != null && confiner.m_BoundingShape2D == null)
        {
            ResolveBoundary();
        }
    }

    private void ResolveComponents()
    {
        if (virtualCamera == null)
        {
            virtualCamera = GetComponentInChildren<CinemachineVirtualCamera>(true);
        }

        if (confiner == null && virtualCamera != null)
        {
            confiner = virtualCamera.GetComponent<CinemachineConfiner>();
        }
    }

    private void ConfigureOrthographicCamera()
    {
        if (virtualCamera == null)
        {
            return;
        }

        LensSettings lens = virtualCamera.m_Lens;
        lens.ModeOverride = LensSettings.OverrideModes.Orthographic;
        if (lens.OrthographicSize <= 0f)
        {
            lens.OrthographicSize = 11.78f;
        }
        virtualCamera.m_Lens = lens;
        virtualCamera.LookAt = null;
        virtualCamera.transform.rotation = Quaternion.identity;

        Camera outputCamera = GetComponentInChildren<Camera>(true);
        if (outputCamera != null)
        {
            outputCamera.orthographic = true;
            outputCamera.orthographicSize = lens.OrthographicSize;
        }
    }

    private void ResolveTarget()
    {
        if (virtualCamera == null)
        {
            ResolveComponents();
            if (virtualCamera == null)
            {
                return;
            }
        }

        Transform target = player.playerTrans;
        if (target == null)
        {
            player scenePlayer = FindObjectOfType<player>();
            if (scenePlayer != null)
            {
                target = scenePlayer.transform;
                player.playerTrans = target;
            }
        }

        virtualCamera.Follow = target;
        virtualCamera.LookAt = null;
        virtualCamera.transform.rotation = Quaternion.identity;
    }

    private void ResolveBoundary()
    {
        if (confiner == null)
        {
            return;
        }

        GameObject boundaryObject = GameObject.Find("camerRange");
        if (boundaryObject != null)
        {
            confiner.m_BoundingShape2D = boundaryObject.GetComponent<PolygonCollider2D>();
            return;
        }

        PolygonCollider2D[] colliders = FindObjectsOfType<PolygonCollider2D>();
        foreach (PolygonCollider2D collider in colliders)
        {
            if (collider.name.ToLowerInvariant().Contains("camera"))
            {
                confiner.m_BoundingShape2D = collider;
                return;
            }
        }
    }
}
