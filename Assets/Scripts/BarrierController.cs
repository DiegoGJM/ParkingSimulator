using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BarrierController : MonoBehaviour
{
    [SerializeField] private float openAngle = -90f;
    [SerializeField] private float rotationSpeed = 60f;
    [SerializeField] private KeyCode testKey = KeyCode.E;
    [SerializeField] private bool enableTestInput = true;

    private Rigidbody rb;

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private Quaternion targetRotation;

    private bool openingRequested;

    public bool IsOpen =>
        Quaternion.Angle(rb.rotation, openRotation) < 0.1f;

    public bool IsClosed =>
        Quaternion.Angle(rb.rotation, closedRotation) < 0.1f;

    public bool IsMoving =>
        !IsOpen && !IsClosed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;

        closedRotation = transform.rotation;

        openRotation = closedRotation *
            Quaternion.Euler(openAngle, 0f, 0f);

        targetRotation = closedRotation;
    }

    private void Update()
    {
        if (enableTestInput && Input.GetKeyDown(testKey))
        {
            ToggleBarrier();
        }
    }

    private void FixedUpdate()
    {
        Quaternion nextRotation = Quaternion.RotateTowards(
            rb.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(nextRotation);
    }

    public void OpenBarrier()
    {
        openingRequested = true;
        targetRotation = openRotation;
    }

    public void CloseBarrier()
    {
        openingRequested = false;
        targetRotation = closedRotation;
    }

    public void ToggleBarrier()
    {
        if (openingRequested)
        {
            CloseBarrier();
        }
        else
        {
            OpenBarrier();
        }
    }
}