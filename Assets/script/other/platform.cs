using System.Collections;
using UnityEngine;

public class platform : MonoBehaviour
{
    public BoxCollider2D boxCollider;
    public PlatformEffector2D platformEffector;
    public float verticalTolerance = 0.25f;
    public float inputBufferTime = 0.15f;
    public float clearancePadding = 0.08f;

    Coroutine dropRoutine;
    Collider2D[] playerColliders;
    float dropRequestTimer;

    private void Awake()
    {
        if (boxCollider == null)
        {
            boxCollider = transform.parent != null
                ? transform.parent.GetComponent<BoxCollider2D>()
                : GetComponent<BoxCollider2D>();
        }

        if (platformEffector == null)
        {
            platformEffector = transform.parent != null
                ? transform.parent.GetComponent<PlatformEffector2D>()
                : GetComponent<PlatformEffector2D>();
        }

        if (boxCollider != null)
        {
            boxCollider.usedByEffector = true;
        }

        if (platformEffector != null)
        {
            platformEffector.useOneWay = true;
            platformEffector.rotationalOffset = 0f;
        }

        if (boxCollider != null)
        {
            boxCollider.enabled = true;
        }
    }

    private void Update()
    {
        if (Time.timeScale > 0f && Input.GetKeyDown(KeyCode.S))
        {
            dropRequestTimer = inputBufferTime;
        }
        else
        {
            dropRequestTimer -= Time.deltaTime;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (dropRoutine != null || boxCollider == null ||
            platformEffector == null ||
            !collision.CompareTag("player") || dropRequestTimer <= 0f)
        {
            return;
        }

        bool isStandingAbove = collision.bounds.min.y >=
            boxCollider.bounds.max.y - verticalTolerance;
        if (!isStandingAbove)
        {
            return;
        }

        dropRequestTimer = 0f;
        player targetPlayer = collision.GetComponentInParent<player>();
        if (targetPlayer == null || targetPlayer.rigidbody == null)
        {
            return;
        }

        playerColliders = targetPlayer.GetComponentsInChildren<Collider2D>(true);
        targetPlayer.isCanJump = false;
        targetPlayer.rigidbody.drag = 0f;
        SetPlayerCollisionIgnored(true);
        targetPlayer.rigidbody.WakeUp();
        targetPlayer.rigidbody.velocity = new Vector2(
            targetPlayer.rigidbody.velocity.x,
            Mathf.Min(0f, targetPlayer.rigidbody.velocity.y));
        dropRoutine = StartCoroutine(WaitUntilPlayerClearsPlatform());
    }

    IEnumerator WaitUntilPlayerClearsPlatform()
    {
        yield return new WaitForFixedUpdate();

        while (IsPlayerInsidePlatform())
        {
            yield return null;
        }

        SetPlayerCollisionIgnored(false);
        playerColliders = null;
        dropRoutine = null;
    }

    bool IsPlayerInsidePlatform()
    {
        if (boxCollider == null || playerColliders == null)
        {
            return false;
        }

        Bounds platformBounds = boxCollider.bounds;
        Vector3 padding = Vector3.one * clearancePadding;
        platformBounds.min -= padding;
        platformBounds.max += padding;

        foreach (Collider2D playerCollider in playerColliders)
        {
            if (playerCollider != null && playerCollider.enabled &&
                playerCollider.gameObject.activeInHierarchy &&
                !playerCollider.isTrigger &&
                OverlapsOnXY(playerCollider.bounds, platformBounds))
            {
                return true;
            }
        }

        return false;
    }

    bool OverlapsOnXY(Bounds playerBounds, Bounds platformBounds)
    {
        bool overlapsX = playerBounds.max.x >= platformBounds.min.x &&
                         playerBounds.min.x <= platformBounds.max.x;
        bool overlapsY = playerBounds.max.y >= platformBounds.min.y &&
                         playerBounds.min.y <= platformBounds.max.y;
        return overlapsX && overlapsY;
    }

    void SetPlayerCollisionIgnored(bool ignored)
    {
        if (boxCollider == null || playerColliders == null)
        {
            return;
        }

        foreach (Collider2D playerCollider in playerColliders)
        {
            if (playerCollider != null)
            {
                Physics2D.IgnoreCollision(playerCollider, boxCollider, ignored);
            }
        }
    }

    private void OnDisable()
    {
        SetPlayerCollisionIgnored(false);
        playerColliders = null;
        dropRoutine = null;
        dropRequestTimer = 0f;
    }
}
