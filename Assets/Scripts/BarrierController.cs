using UnityEngine;

public class BarrierController : MonoBehaviour
{
    [SerializeField] private float openAngle = -90f;
    [SerializeField] private float rotationSpeed = 60f;
    [SerializeField] private KeyCode testKey = KeyCode.E;
    [SerializeField] private bool enableTestInput = true;

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private Quaternion targetRotation;

    private bool isOpen;

    public bool IsOpen => isOpen;

    private void Awake()
    {
        closedRotation = transform.localRotation;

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

        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    public void OpenBarrier()
    {
        isOpen = true;
        targetRotation = openRotation;
    }

    public void CloseBarrier()
    {
        isOpen = false;
        targetRotation = closedRotation;
    }

    public void ToggleBarrier()
    {
        if (isOpen)
        {
            CloseBarrier();
        }
        else
        {
            OpenBarrier();
        }
    }
}