using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Car car;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private TicketMachineController ticketMachine;
    [SerializeField] private ParkingValidator parkingValidator;
    [SerializeField] private ParkingManager parkingManager;

    [Header("Availability Panel")]
    [SerializeField] private GameObject availabilityPanel;
    [SerializeField] private TMP_Text availabilityCountText;

    [Header("Availability Settings")]
    [SerializeField] private int lowAvailabilityThreshold = 5;

    [SerializeField] private Color availableColor =
        new Color32(34, 197, 94, 255);

    [SerializeField] private Color lowAvailabilityColor =
        new Color32(251, 191, 36, 255);

    [SerializeField] private Color fullColor =
        new Color32(239, 68, 68, 255);

    [Header("Parking Feedback")]
    [SerializeField] private GameObject parkingProgressBackground;
    [SerializeField] private Image parkingProgressFill;
    [SerializeField] private TicketInteractionZone interactionZone;

    [Header("Speedometer")]
    [SerializeField] private GameObject speedometerPanel;
    [SerializeField] private TMP_Text speedText;

    [Header("Camera Panel")]
    [SerializeField] private GameObject cameraPanel;
    [SerializeField] private TMP_Text cameraText;

    [Header("Mission Panel")]
    [SerializeField] private TMP_Text missionText;

    [Header("Interaction Panel")]
    [SerializeField] private GameObject interactionPanel;
    [SerializeField] private TMP_Text interactionText;
    [SerializeField] private TMP_Text keyText;

    [Header("Ticket Panel")]
    [SerializeField] private GameObject ticketPanel;
    [SerializeField] private TMP_Text parkingSpotText;
    [SerializeField] private TMP_Text floorText;

    private string displayedParkingSpot;
    private int displayedFloor = -1;

    private int previousSpeed = -1;
    private int previousAvailableSpots = -1;
    private int previousTotalSpots = -1;
    private bool parkingFull;

    private CameraController.CameraMode? previousCameraMode;

    private TicketMachineController.MachineState? previousMachineState;

    private bool previousInside;
    private bool previousCentered;
    private bool previousCanInteract;
    private int previousFloor;
    private string previousSpot;

    private void Start()
    {
        if (car == null ||
            cameraController == null ||
            ticketMachine == null ||
            interactionZone == null ||
            speedometerPanel == null ||
            speedText == null ||
            cameraPanel == null ||
            cameraText == null ||
            missionText == null ||
            interactionPanel == null ||
            interactionText == null ||
            keyText == null ||
            ticketPanel == null ||
            parkingSpotText == null ||
            floorText == null ||
            parkingValidator == null ||
            parkingProgressBackground == null ||
            parkingProgressFill == null ||
            parkingManager == null ||
            availabilityPanel == null ||
            availabilityCountText == null)
        {
            Debug.LogError(
                "GameUIController references are missing."
            );

            enabled = false;
            return;
        }

        UpdatePanelVisibility();
        UpdateSpeedometer();
        UpdateCameraPanel();
        UpdateAvailabilityPanel();
        UpdateMissionPanel();
        UpdateInteractionPanel();
        UpdateTicketPanel();
        UpdateParkingProgress();
    }

    private void LateUpdate()
    {
        UpdatePanelVisibility();
        UpdateSpeedometer();
        UpdateCameraPanel();
        UpdateAvailabilityPanel();
        UpdateMissionPanel();
        UpdateInteractionPanel();
        UpdateTicketPanel();
        UpdateParkingProgress();
    }

    private void UpdateSpeedometer()
    {
        int currentSpeed = Mathf.RoundToInt(
            car.CurrentSpeedKmh
        );

        if (currentSpeed == previousSpeed)
        {
            return;
        }

        speedText.text = currentSpeed.ToString();

        previousSpeed = currentSpeed;
    }

    private void UpdateCameraPanel()
    {
        CameraController.CameraMode currentMode =
            cameraController.CurrentMode;

        if (previousCameraMode == currentMode)
        {
            return;
        }

        previousCameraMode = currentMode;

        switch (currentMode)
        {
            case CameraController.CameraMode.Overview:

                cameraText.text =
                    "<color=#FBBF24>CAMERA 1</color> · OVERVIEW";

                break;

            case CameraController.CameraMode.Follow:

                cameraText.text =
                    "<color=#FBBF24>CAMERA 2</color> · FOLLOW";

                break;

            case CameraController.CameraMode.Parking:

                cameraText.text =
                    "<color=#FBBF24>CAMERA 3</color> · PARKING";

                break;

            case CameraController.CameraMode.TicketMachine:

                cameraText.text =
                    "<color=#FBBF24>TICKET MACHINE</color>";

                break;
        }
    }

    private void UpdateMissionPanel()
    {
        TicketMachineController.MachineState state =
            ticketMachine.CurrentState;

        bool inside = interactionZone.IsCarInside;
        bool centered = interactionZone.IsCarCentered;
        bool canInteract = interactionZone.CanInteract;

        int floor = ticketMachine.FloorNumber;
        string spot = ticketMachine.ParkingSpot;

        if (state == TicketMachineController.MachineState.Completed &&
            (parkingValidator.IsInsideSpot ||
            parkingValidator.ParkingCompleted))
        {
            previousMachineState = null;

            UpdateParkingFeedback();

            return;
        }

        if (previousMachineState == state &&
            previousInside == inside &&
            previousCentered == centered &&
            previousCanInteract == canInteract &&
            previousFloor == floor &&
            previousSpot == spot)
        {
            return;
        }

        previousMachineState = state;
        previousInside = inside;
        previousCentered = centered;
        previousCanInteract = canInteract;
        previousFloor = floor;
        previousSpot = spot;

        switch (state)
        {
            case TicketMachineController.MachineState.Ready:

                if (parkingFull)
                {
                    missionText.text =
                        "<color=#EF4444>Parking full</color> · No spaces available";

                    break;
                }

                if (!inside)
                {
                    missionText.text =
                        "Drive to the <color=#FBBF24>ticket machine</color>";
                }
                else if (!centered)
                {
                    missionText.text =
                        "Move closer to the <color=#FBBF24>ticket machine</color>";
                }
                else if (!canInteract)
                {
                    missionText.text =
                        "<color=#FBBF24>Stop</color> next to the ticket machine";
                }
                else
                {
                    missionText.text =
                        "Request a <color=#FBBF24>parking ticket</color>";
                }

                break;

            case TicketMachineController.MachineState.Printing:

                missionText.text =
                    "Printing your <color=#FBBF24>ticket...</color>";

                break;

            case TicketMachineController.MachineState.TicketAvailable:

                missionText.text =
                    "Collect your <color=#22C55E>parking ticket</color>";

                break;

            case TicketMachineController.MachineState.OpeningBarrier:

                missionText.text =
                    "Wait for the <color=#FBBF24>barrier</color> to open";

                break;

            case TicketMachineController.MachineState.Completed:

                missionText.text =
                    $"Park in space <color=#FBBF24>{spot}</color> " +
                    $"on floor <color=#FBBF24>{floor}</color>";

                break;
        }
    }

    private void UpdateInteractionPanel()
    {
        switch (ticketMachine.CurrentState)
        {
            case TicketMachineController.MachineState.Ready:

                if (parkingFull)
                {
                    HideInteraction();
                    break;
                }

                if (!interactionZone.IsCarInside)
                {
                    HideInteraction();
                }
                else if (interactionZone.CanInteract)
                {
                    ShowInteraction("E", "Get ticket");
                }
                else if (!car.IsStopped)
                {
                    ShowInteraction("SPACE", "Brake");
                }
                else
                {
                    HideInteraction();
                }

                break;

            case TicketMachineController.MachineState.TicketAvailable:

                ShowInteraction("E", "Collect ticket");

                break;

            default:

                HideInteraction();

                break;
        }
    }

    private void ShowInteraction(string key, string action)
    {
        if (!interactionPanel.activeSelf)
        {
            interactionPanel.SetActive(true);
        }

        if (keyText.text != key)
        {
            keyText.text = key;
        }

        if (interactionText.text != action)
        {
            interactionText.text = action;
        }
    }

    private void HideInteraction()
    {
        if (interactionPanel.activeSelf)
        {
            interactionPanel.SetActive(false);
        }
    }

    private void UpdateTicketPanel()
    {
        bool shouldShow =
            ticketMachine.HasTicket &&
            cameraController.CurrentMode !=
            CameraController.CameraMode.TicketMachine;

        if (ticketPanel.activeSelf != shouldShow)
        {
            ticketPanel.SetActive(shouldShow);
        }

        if (!shouldShow)
        {
            return;
        }

        if (displayedParkingSpot != ticketMachine.ParkingSpot)
        {
            displayedParkingSpot = ticketMachine.ParkingSpot;

            parkingSpotText.text = displayedParkingSpot;
        }

        if (displayedFloor != ticketMachine.FloorNumber)
        {
            displayedFloor = ticketMachine.FloorNumber;

            floorText.text = $"FLOOR {displayedFloor}";
        }
    }

    private void UpdatePanelVisibility()
    {
        bool isTicketCamera =
            cameraController.CurrentMode ==
            CameraController.CameraMode.TicketMachine;

        bool showDrivingPanels = !isTicketCamera;

        if (speedometerPanel.activeSelf != showDrivingPanels)
        {
            speedometerPanel.SetActive(showDrivingPanels);
        }

        if (cameraPanel.activeSelf != showDrivingPanels)
        {
            cameraPanel.SetActive(showDrivingPanels);
        }

        if (availabilityPanel.activeSelf != showDrivingPanels)
        {
            availabilityPanel.SetActive(showDrivingPanels);
        }
    }

    private void UpdateParkingProgress()
    {
        bool showProgress =
            ticketMachine.HasTicket &&
            parkingValidator.IsInsideSpot &&
            parkingValidator.IsFullyInside &&
            parkingValidator.IsAngleCorrect &&
            parkingValidator.IsVehicleStopped &&
            !parkingValidator.ParkingCompleted;

        if (parkingProgressBackground.activeSelf != showProgress)
        {
            parkingProgressBackground.SetActive(showProgress);
        }

        parkingProgressFill.fillAmount =
            showProgress ? parkingValidator.ParkingProgress : 0f;
    }

    private void UpdateParkingFeedback()
    {
        if (parkingValidator.ParkingCompleted)
        {
            missionText.text =
                "<color=#22C55E>Parking successful!</color>";

            return;
        }

        if (!parkingValidator.IsAngleCorrect)
        {
            missionText.text =
                "<color=#FBBF24>Align</color> your vehicle";

            return;
        }

        if (!parkingValidator.IsFullyInside)
        {
            missionText.text =
                "Move fully inside the " +
                "<color=#FBBF24>parking space</color>";

            return;
        }

        if (!parkingValidator.IsVehicleStopped)
        {
            missionText.text =
                "<color=#FBBF24>Stop</color> the vehicle";

            return;
        }

        missionText.text =
            "<color=#22C55E>Hold still</color> to complete parking";
    }

    private void UpdateAvailabilityPanel()
    {
        int available = parkingManager.AvailableSpots;
        int total = parkingManager.TotalSpots;

        bool isFull =
            available == 0 &&
            !parkingManager.HasAssignedSpot;

        if (parkingFull != isFull)
        {
            parkingFull = isFull;
            previousMachineState = null;
        }

        if (previousAvailableSpots == available &&
            previousTotalSpots == total)
        {
            return;
        }

        previousAvailableSpots = available;
        previousTotalSpots = total;

        if (available == 0)
        {
            availabilityCountText.text = "FULL";
            availabilityCountText.color = fullColor;
        }
        else
        {
            availabilityCountText.text =
                $"{available} / {total}";

            availabilityCountText.color =
                available <= lowAvailabilityThreshold
                ? lowAvailabilityColor
                : availableColor;
        }
    }
}