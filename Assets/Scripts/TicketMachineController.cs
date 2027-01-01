using System.Collections;
using TMPro;
using UnityEngine;

public class TicketMachineController : MonoBehaviour
{
    private enum MachineState
    {
        Ready,
        Printing,
        TicketAvailable,
        Completed
    }

    [Header("References")]
    [SerializeField] private BarrierController entranceBarrier;
    [SerializeField] private Transform parkingTicket;
    [SerializeField] private Transform ticketButton;
    [SerializeField] private TMP_Text displayText;
    [SerializeField] private TMP_Text ticketText;
    [SerializeField] private Renderer redIndicator;
    [SerializeField] private Renderer greenIndicator;

    [Header("Ticket Settings")]
    [SerializeField] private int floorNumber = 1;
    [SerializeField] private string parkingSpot = "A-01";
    [SerializeField] private float hiddenTicketZ = -0.14f;
    [SerializeField] private float visibleTicketZ = -0.28f;

    [Header("Animation Settings")]
    [SerializeField] private float printingDelay = 1.5f;
    [SerializeField] private float ticketMoveDuration = 1f;
    [SerializeField] private float buttonPressDepth = 0.012f;
    [SerializeField] private float buttonPressDuration = 0.12f;

    [Header("Interaction")]
    [SerializeField] private KeyCode interactionKey = KeyCode.E;

    [Header("Indicator Materials")]
    [SerializeField] private Material redMaterial;
    [SerializeField] private Material greenMaterial;
    [SerializeField] private Material inactiveMaterial;

    private MachineState currentState;
    private Vector3 initialButtonPosition;

    private void Start()
    {
        initialButtonPosition = ticketButton.localPosition;
        ResetMachine();
    }

    private void Update()
    {
        if (Input.GetKeyDown(interactionKey))
        {
            Interact();
        }
    }

    public void Interact()
    {
        switch (currentState)
        {
            case MachineState.Ready:
                StartCoroutine(PrintTicket());
                break;

            case MachineState.TicketAvailable:
                CollectTicket();
                break;
        }
    }

    private IEnumerator PrintTicket()
    {
        currentState = MachineState.Printing;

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

    private void CollectTicket()
    {
        currentState = MachineState.Completed;

        parkingTicket.gameObject.SetActive(false);

        displayText.text = "PLEASE\nENTER";

        SetIndicators(true);

        entranceBarrier.OpenBarrier();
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

    public void ResetMachine()
    {
        StopAllCoroutines();

        currentState = MachineState.Ready;

        ticketButton.localPosition = initialButtonPosition;

        Vector3 position = parkingTicket.localPosition;
        position.z = hiddenTicketZ;
        parkingTicket.localPosition = position;

        parkingTicket.gameObject.SetActive(false);

        displayText.text = "WELCOME\nPRESS E\nFOR TICKET";

        SetIndicators(false);
    }
}