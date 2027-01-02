using UnityEngine;

[RequireComponent(typeof(ParkingManager))]
public class ParkingValidator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Car car;
    [SerializeField] private BoxCollider carBody;
    [SerializeField] private TicketMachineController ticketMachine;

    [Header("Validation Settings")]
    [SerializeField] private float requiredStopTime = 2f;
    [SerializeField] private float maxAngleDifference = 10f;
    [SerializeField] private float widthTolerance = 0.1f;
    [SerializeField] private float lengthTolerance = 0.2f;

    [Header("Validation Status")]
    [SerializeField] private bool isInsideSpot;
    [SerializeField] private bool isFullyInside;
    [SerializeField] private bool isAngleCorrect;
    [SerializeField] private bool isVehicleStopped;
    [SerializeField] private float angleDifference;
    [SerializeField] private float stoppedTime;
    [SerializeField] private bool parkingCompleted;

    private ParkingManager parkingManager;
    private ParkingSpot currentSpot;
    private BoxCollider spotCollider;
    private ParkingSpotHighlight spotHighlight;

    public bool IsInsideSpot => isInsideSpot;
    public bool IsFullyInside => isFullyInside;
    public bool IsAngleCorrect => isAngleCorrect;
    public bool IsVehicleStopped => isVehicleStopped;
    public bool ParkingCompleted => parkingCompleted;

    public float AngleDifference => angleDifference;

    public float ParkingProgress =>
        Mathf.Clamp01(stoppedTime / Mathf.Max(requiredStopTime, 0.01f));

    private void Awake()
    {
        parkingManager = GetComponent<ParkingManager>();

        if (car == null ||
            carBody == null ||
            ticketMachine == null)
        {
            Debug.LogError(
                "ParkingValidator references are missing."
            );

            enabled = false;
        }
    }

    private void FixedUpdate()
    {
        ParkingSpot assignedSpot = parkingManager.AssignedSpot;

        if (assignedSpot != currentSpot)
        {
            SetCurrentSpot(assignedSpot);
        }

        if (currentSpot == null ||
            !ticketMachine.HasTicket ||
            parkingCompleted)
        {
            return;
        }

        ValidateParking();
    }

    private void SetCurrentSpot(ParkingSpot spot)
    {
        if (spotHighlight != null)
            spotHighlight.SetIncorrectParking(false);

        currentSpot = spot;

        ResetValidation();

        if (currentSpot == null)
        {
            spotCollider = null;
            spotHighlight = null;
            return;
        }

        spotCollider = currentSpot.GetComponent<BoxCollider>();

        spotHighlight =
            currentSpot.GetComponent<ParkingSpotHighlight>();
    }

    private void ValidateParking()
    {
        Vector3 carCenter =
            carBody.transform.TransformPoint(carBody.center);

        Vector3 localCenter =
            spotCollider.transform.InverseTransformPoint(carCenter)
            - spotCollider.center;

        Vector3 halfSize = spotCollider.size * 0.5f;

        isInsideSpot =
            Mathf.Abs(localCenter.x) <= halfSize.x &&
            Mathf.Abs(localCenter.y) <= halfSize.y &&
            Mathf.Abs(localCenter.z) <= halfSize.z;

        isVehicleStopped = car.IsStopped;

        if (!isInsideSpot)
        {
            stoppedTime = 0f;
            isFullyInside = false;
            isAngleCorrect = false;
            angleDifference = 0f;

            if (spotHighlight != null)
                spotHighlight.SetIncorrectParking(false);

            return;
        }

        isFullyInside = CheckVehicleCorners();

        angleDifference = CalculateAngleDifference();

        isAngleCorrect =
            angleDifference <= maxAngleDifference;

        bool correctPosition =
            isFullyInside && isAngleCorrect;

        if (spotHighlight != null)
        {
            spotHighlight.SetIncorrectParking(
                isVehicleStopped && !correctPosition
            );
        }

        if (correctPosition && isVehicleStopped)
        {
            stoppedTime += Time.fixedDeltaTime;

            if (stoppedTime >= requiredStopTime)
                CompleteParking();
        }
        else
        {
            stoppedTime = 0f;
        }
    }

    private bool CheckVehicleCorners()
    {
        Vector3 carHalfSize = carBody.size * 0.5f;
        Vector3 spotHalfSize = spotCollider.size * 0.5f;

        for (int x = -1; x <= 1; x += 2)
        {
            for (int z = -1; z <= 1; z += 2)
            {
                Vector3 localCorner = carBody.center +
                    new Vector3(
                        carHalfSize.x * x,
                        0f,
                        carHalfSize.z * z
                    );

                Vector3 worldCorner =
                    carBody.transform.TransformPoint(localCorner);

                Vector3 spotLocalCorner =
                    spotCollider.transform
                        .InverseTransformPoint(worldCorner)
                    - spotCollider.center;

                if (Mathf.Abs(spotLocalCorner.x) >
                    spotHalfSize.x + widthTolerance)
                {
                    return false;
                }

                if (Mathf.Abs(spotLocalCorner.z) >
                    spotHalfSize.z + lengthTolerance)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private float CalculateAngleDifference()
    {
        Vector3 carDirection = Vector3.ProjectOnPlane(
            car.transform.forward,
            Vector3.up
        );

        Vector3 spotDirection = Vector3.ProjectOnPlane(
            currentSpot.transform.forward,
            Vector3.up
        );

        float angle = Vector3.Angle(
            carDirection,
            spotDirection
        );

        return Mathf.Min(angle, 180f - angle);
    }

    private void CompleteParking()
    {
        parkingCompleted = true;
        stoppedTime = requiredStopTime;

        if (spotHighlight != null)
            spotHighlight.SetIncorrectParking(false);

        parkingManager.OccupyAssignedSpot();

        Debug.Log(
            $"Parking completed successfully in {currentSpot.SpotID}."
        );
    }

    private void ResetValidation()
    {
        isInsideSpot = false;
        isFullyInside = false;
        isAngleCorrect = false;
        isVehicleStopped = false;

        angleDifference = 0f;
        stoppedTime = 0f;
        parkingCompleted = false;
    }
}