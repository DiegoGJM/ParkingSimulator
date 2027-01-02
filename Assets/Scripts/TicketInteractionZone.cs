using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class TicketInteractionZone : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Car car;

    [Header("Interaction Settings")]
    [SerializeField] private float requiredStopTime = 0.5f;

    private BoxCollider interactionZone;
    private BoxCollider carCollider;

    private float stoppedTime;

    public bool IsCarInside { get; private set; }

    public bool IsCarCentered { get; private set; }

    public bool CanInteract =>
        IsCarInside &&
        IsCarCentered &&
        car.IsStopped &&
        stoppedTime >= requiredStopTime;

    private void Awake()
    {
        interactionZone = GetComponent<BoxCollider>();
        interactionZone.isTrigger = true;

        if (car == null)
        {
            Debug.LogError("Car reference is missing.");
            enabled = false;
            return;
        }

        carCollider = car.GetComponent<BoxCollider>();

        if (carCollider == null)
        {
            Debug.LogError("Car BoxCollider is missing.");
            enabled = false;
        }
    }

    private void FixedUpdate()
    {
        IsCarCentered =
            IsCarInside &&
            interactionZone.bounds.Contains(
                carCollider.bounds.center
            );

        if (IsCarCentered && car.IsStopped)
        {
            stoppedTime += Time.fixedDeltaTime;
        }
        else
        {
            stoppedTime = 0f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other != carCollider)
        {
            return;
        }

        IsCarInside = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other != carCollider)
        {
            return;
        }

        IsCarInside = false;
        IsCarCentered = false;
        stoppedTime = 0f;
    }
}