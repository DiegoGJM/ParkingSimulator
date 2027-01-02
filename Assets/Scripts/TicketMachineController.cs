using System.Collections;
using TMPro;
using UnityEngine;

public class TicketMachineController : MonoBehaviour
{
    public enum MachineState
    {
        Ready,
        Printing,
        TicketAvailable,
        OpeningBarrier,
        Completed
    }

    [Header("References")]
    [SerializeField] private Car car;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private BarrierController entranceBarrier;
    [SerializeField] private TicketInteractionZone interactionZone;
    [SerializeField] private ParkingManager parkingManager;
    [SerializeField] private Transform parkingTicket;
    [SerializeField] private Transform ticketButton;
    [SerializeField] private TMP_Text displayText;
    [SerializeField] private TMP_Text ticketText;
    [SerializeField] private Renderer redIndicator;
    [SerializeField] private Renderer greenIndicator;

    [Header("Ticket Settings")]
    private int floorNumber;
    private string parkingSpot = string.Empty;
    [SerializeField] private float hiddenTicketZ = -0.14f;
    [SerializeField] private float visibleTicketZ = -0.28f;

    [Header("Animation Settings")]
    [SerializeField] private float printingDelay = 1.5f;
    [SerializeField] private float ticketMoveDuration = 1f;
    [SerializeField] private float buttonPressDepth = 0.012f;
    [SerializeField] private float buttonPressDuration = 0.12f;
    [SerializeField] private float cameraDelay = 0.5f;
    [SerializeField] private float confirmationDelay = 1f;

    [Header("Interaction")]
    [SerializeField] private KeyCode interactionKey = KeyCode.E;

    [Header("Indicator Materials")]
    [SerializeField] private Material redMaterial;
    [SerializeField] private Material greenMaterial;
    [SerializeField] private Material inactiveMaterial;

    private MachineState currentState;
    private Vector3 initialButtonPosition;

    private bool interactionActive;
    private bool ticketCameraActive;

    public bool HasTicket { get; private set; }
    public MachineState CurrentState => currentState;
    public int FloorNumber => floorNumber;
    public string ParkingSpot => parkingSpot;

    private void Start()
    {
        if (car == null ||
            cameraController == null ||
            entranceBarrier == null ||
            interactionZone == null ||
            parkingManager == null ||
            parkingTicket == null ||
            ticketButton == null ||
            displayText == null ||
            ticketText == null ||
            redIndicator == null ||
            greenIndicator == null ||
            redMaterial == null ||
            greenMaterial == null ||
            inactiveMaterial == null)
        {
            Debug.LogError(
                "TicketMachineController references are missing."
            );

            enabled = false;
            return;
        }

        initialButtonPosition = ticketButton.localPosition;

        ResetMachine();
    }

    private void Update()
    {
        if (currentState == MachineState.Ready)
        {
            UpdateDisplay();
        }

        if (Input.GetKeyDown(interactionKey))
        {
            Interact();
        }
    }

    private void UpdateDisplay()
    {
        if (!parkingManager.HasAvailableSpots &&
            !parkingManager.HasAssignedSpot)
        {
            displayText.text = "PARKING\nFULL";
            SetIndicators(false);
            return;
        }

        if (!interactionZone.IsCarInside)
        {
            displayText.text = "WELCOME";
        }
        else if (!interactionZone.IsCarCentered)
        {
            displayText.text = "MOVE\nCLOSER";
        }
        else if (!interactionZone.CanInteract)
        {
            displayText.text = "STOP\nVEHICLE";
        }
        else
        {
            displayText.text = "PRESS E\nFOR TICKET";
        }
    }

    public void Interact()
    {
        switch (currentState)
        {
            case MachineState.Ready:

                if (!interactionZone.CanInteract || HasTicket)
                    return;

                var assignedSpot = parkingManager.AssignRandomSpot();

                if (assignedSpot == null)
                {
                    displayText.text = "PARKING\nFULL";
                    SetIndicators(false);
                    return;
                }

                floorNumber = assignedSpot.FloorNumber;
                parkingSpot = assignedSpot.SpotID;

                StartCoroutine(PrintTicket());

                break;

            case MachineState.TicketAvailable:

                StartCoroutine(CollectTicket());

                break;
        }
    }

    private IEnumerator PrintTicket()
    {
        currentState = MachineState.Printing;

        interactionActive = true;
        ticketCameraActive = true;

        car.SetControlsLocked(true);

        cameraController.SetCameraLocked(true);
        cameraController.ShowTicketCamera();

        yield return new WaitForSeconds(cameraDelay);

        displayText.text = "PRINTING...";

        SetIndicators(false);

        ticketText.text =
            $"PARKING\nFLOOR {floorNumber}\n{parkingSpot}";

        yield return StartCoroutine(PressButton());

        yield return new WaitForSeconds(printingDelay);

        parkingTicket.gameObject.SetActive(true);

        Vector3 startPosition = parkingTicket.localPosition;
        Vector3 targetPosition = startPosition;

        targetPosition.z = visibleTicketZ;

        float elapsed = 0f;

        while (elapsed < ticketMoveDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / ticketMoveDuration
            );

            parkingTicket.localPosition = Vector3.Lerp(
                startPosition,
                targetPosition,
                progress
            );

            yield return null;
        }

        parkingTicket.localPosition = targetPosition;

        currentState = MachineState.TicketAvailable;

        displayText.text = "TAKE TICKET\nPRESS E";

        SetIndicators(true);
    }

    private IEnumerator PressButton()
    {
        Vector3 pressedPosition = initialButtonPosition;

        pressedPosition.z += buttonPressDepth;

        float elapsed = 0f;

        while (elapsed < buttonPressDuration)
        {
            elapsed += Time.deltaTime;

            ticketButton.localPosition = Vector3.Lerp(
                initialButtonPosition,
                pressedPosition,
                elapsed / buttonPressDuration
            );

            yield return null;
        }

        elapsed = 0f;

        while (elapsed < buttonPressDuration)
        {
            elapsed += Time.deltaTime;

            ticketButton.localPosition = Vector3.Lerp(
                pressedPosition,
                initialButtonPosition,
                elapsed / buttonPressDuration
            );

            yield return null;
        }

        ticketButton.localPosition = initialButtonPosition;
    }

    private IEnumerator CollectTicket()
    {
        currentState = MachineState.OpeningBarrier;

        HasTicket = true;

        parkingTicket.gameObject.SetActive(false);

        displayText.text = "PLEASE\nENTER";

        SetIndicators(true);

        yield return new WaitForSeconds(confirmationDelay);

        cameraController.RestorePreviousCamera();

        ticketCameraActive = false;

        cameraController.SetCameraLocked(false);

        entranceBarrier.OpenBarrier();

        yield return new WaitUntil(
            () => entranceBarrier.IsOpen
        );

        car.SetControlsLocked(false);

        interactionActive = false;

        currentState = MachineState.Completed;
    }

    private void SetIndicators(bool green)
    {
        redIndicator.sharedMaterial = green
            ? inactiveMaterial
            : redMaterial;

        greenIndicator.sharedMaterial = green
            ? greenMaterial
            : inactiveMaterial;
    }

    private void ReleaseInteraction()
    {
        if (!interactionActive)
        {
            return;
        }

        if (cameraController != null)
        {
            if (ticketCameraActive)
            {
                cameraController.RestorePreviousCamera();
            }

            cameraController.SetCameraLocked(false);
        }

        if (car != null)
        {
            car.SetControlsLocked(false);
        }

        interactionActive = false;
        ticketCameraActive = false;
    }

    public void ResetMachine()
    {
        StopAllCoroutines();

        ReleaseInteraction();

        currentState = MachineState.Ready;

        HasTicket = false;

        floorNumber = 0;
        
        parkingSpot = string.Empty;

        ticketButton.localPosition = initialButtonPosition;

        Vector3 position = parkingTicket.localPosition;

        position.z = hiddenTicketZ;

        parkingTicket.localPosition = position;

        parkingTicket.gameObject.SetActive(false);

        displayText.text = "WELCOME";

        SetIndicators(false);
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        ReleaseInteraction();
    }
}