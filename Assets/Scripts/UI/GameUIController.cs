using TMPro;
using UnityEngine;

public class GameUIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Car car;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private TicketMachineController ticketMachine;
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
            floorText == null)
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
        UpdateMissionPanel();
        UpdateInteractionPanel();
        UpdateTicketPanel();
    }

    private void LateUpdate()
    {
        UpdatePanelVisibility();
        UpdateSpeedometer();
        UpdateCameraPanel();
        UpdateMissionPanel();
        UpdateInteractionPanel();
        UpdateTicketPanel();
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
    }
}