using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    public enum CameraMode
    {
        Overview,
        Follow,
        Parking,
        TicketMachine
    }

    [Header("References")]
    [SerializeField] private Transform car;
    [SerializeField] private Transform ticketCameraPoint;

    [Header("General Settings")]
    [SerializeField] private CameraMode startingMode =
        CameraMode.Overview;

    [SerializeField] private bool enableTicketCameraTest = true;

    [Header("Overview Camera")]
    [SerializeField] private Vector3 overviewPosition =
        new Vector3(-9.83f, 30f, 0f);

    [SerializeField] private float overviewSize = 17f;

    [Header("Follow Camera")]
    [SerializeField] private Vector3 followOffset =
        new Vector3(0f, 3.5f, -6.5f);

    [SerializeField] private float followFieldOfView = 60f;
    [SerializeField] private float followSmoothness = 8f;
    [SerializeField] private float lookAhead = 2f;

    [Header("Parking Camera")]
    [SerializeField] private float parkingHeight = 15f;
    [SerializeField] private float parkingSize = 6f;
    [SerializeField] private float parkingSmoothness = 10f;

    [Header("Ticket Camera")]
    [SerializeField] private float ticketFieldOfView = 50f;

    private Camera mainCamera;
    private CameraMode currentMode;
    private CameraMode previousMode;

    private bool cameraLocked;

    public bool CameraLocked => cameraLocked;

    public void SetCameraLocked(bool locked)
    {
        cameraLocked = locked;
    }

    public CameraMode CurrentMode => currentMode;

    private void Awake()
    {
        mainCamera = GetComponent<Camera>();
    }

    private void Start()
    {
        if (car == null || ticketCameraPoint == null)
        {
            Debug.LogError(
                "CameraController references are missing."
            );

            enabled = false;
            return;
        }

        previousMode = CameraMode.Overview;

        SetCameraMode(startingMode);
    }

    private void Update()
    {
        if (cameraLocked)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                SetCameraMode(CameraMode.Overview);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                SetCameraMode(CameraMode.Follow);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                SetCameraMode(CameraMode.Parking);
            }
            else if (enableTicketCameraTest &&
                    Input.GetKeyDown(KeyCode.Alpha4))
            {
                if (currentMode == CameraMode.TicketMachine)
                {
                    RestorePreviousCamera();
                }
                else
                {
                    ShowTicketCamera();
                }
         }
    }

    private void LateUpdate()
    {
        UpdateCamera(false);
    }

    public void SetCameraMode(CameraMode mode)
    {
        currentMode = mode;

        switch (currentMode)
        {
            case CameraMode.Overview:
                mainCamera.orthographic = true;
                mainCamera.orthographicSize = overviewSize;
                break;

            case CameraMode.Follow:
                mainCamera.orthographic = false;
                mainCamera.fieldOfView = followFieldOfView;
                break;

            case CameraMode.Parking:
                mainCamera.orthographic = true;
                mainCamera.orthographicSize = parkingSize;
                break;

            case CameraMode.TicketMachine:
                mainCamera.orthographic = false;
                mainCamera.fieldOfView = ticketFieldOfView;
                break;
        }

        UpdateCamera(true);
    }

    private void UpdateCamera(bool immediate)
    {
        switch (currentMode)
        {
            case CameraMode.Overview:
                UpdateOverviewCamera();
                break;

            case CameraMode.Follow:
                UpdateFollowCamera(immediate);
                break;

            case CameraMode.Parking:
                UpdateParkingCamera(immediate);
                break;

            case CameraMode.TicketMachine:
                UpdateTicketCamera();
                break;
        }
    }

    private void UpdateOverviewCamera()
    {
        transform.position = overviewPosition;
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }

    private void UpdateFollowCamera(bool immediate)
    {
        Quaternion carRotation = Quaternion.Euler(
            0f,
            car.eulerAngles.y,
            0f
        );

        Vector3 targetPosition =
            car.position + carRotation * followOffset;

        float smoothing = immediate
            ? 1f
            : 1f - Mathf.Exp(-followSmoothness * Time.deltaTime);

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothing
        );

        Vector3 lookTarget =
            car.position +
            carRotation * Vector3.forward * lookAhead;

        Quaternion targetRotation = Quaternion.LookRotation(
            lookTarget - transform.position,
            Vector3.up
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            smoothing
        );
    }

    private void UpdateParkingCamera(bool immediate)
    {
        Vector3 targetPosition =
            car.position + Vector3.up * parkingHeight;

        float smoothing = immediate
            ? 1f
            : 1f - Mathf.Exp(-parkingSmoothness * Time.deltaTime);

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothing
        );

        transform.rotation = Quaternion.Euler(
            90f,
            0f,
            0f
        );
    }

    private void UpdateTicketCamera()
    {
        transform.SetPositionAndRotation(
            ticketCameraPoint.position,
            ticketCameraPoint.rotation
        );
    }

    public void ShowTicketCamera()
    {
        if (currentMode != CameraMode.TicketMachine)
        {
            previousMode = currentMode;
        }

        SetCameraMode(CameraMode.TicketMachine);
    }

    public void RestorePreviousCamera()
    {
        SetCameraMode(previousMode);
    }
}