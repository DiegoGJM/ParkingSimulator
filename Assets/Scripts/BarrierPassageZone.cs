using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class BarrierPassageZone : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BarrierController barrier;
    [SerializeField] private BoxCollider carBody;

    [Header("Settings")]
    [SerializeField] private float closeDelay = 1f;
    [SerializeField] private bool exitLane = false;

    private BoxCollider passageZone;

    private bool passageStarted;
    private bool closing;
    private float closeTimer;

    private void Awake()
    {
        passageZone = GetComponent<BoxCollider>();
        passageZone.isTrigger = true;
    }

    private void FixedUpdate()
    {
        if (barrier == null || carBody == null)
            return;

        if (barrier.IsClosed)
        {
            ResetPassage();
            return;
        }

        Bounds zoneBounds = passageZone.bounds;
        Bounds carBounds = carBody.bounds;

        bool carInside = zoneBounds.Intersects(carBounds);

        if (carInside)
        {
            if (barrier.IsOpen || passageStarted)
            {
                passageStarted = true;
                closing = false;
                closeTimer = 0f;

                barrier.OpenBarrier();
            }

            return;
        }

        if (!passageStarted || closing)
            return;

        bool fullyPassed = exitLane
            ? carBounds.max.x < zoneBounds.min.x
            : carBounds.min.x > zoneBounds.max.x;

        if (!fullyPassed)
        {
            closeTimer = 0f;
            return;
        }

        closeTimer += Time.fixedDeltaTime;

        if (closeTimer >= closeDelay)
        {
            closing = true;
            barrier.CloseBarrier();
        }
    }

    private void ResetPassage()
    {
        passageStarted = false;
        closing = false;
        closeTimer = 0f;
    }
}