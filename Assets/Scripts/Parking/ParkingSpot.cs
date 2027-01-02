using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ParkingSpot : MonoBehaviour
{
    public enum SpotState
    {
        Available,
        Reserved,
        Occupied
    }

    [Header("Parking Information")]
    [SerializeField] private int floorNumber = 1;
    [SerializeField] private string row = "A";
    [SerializeField] private int spotNumber = 1;

    [Header("Current State")]
    [SerializeField] private SpotState currentState = SpotState.Available;

    public int FloorNumber => floorNumber;
    public string Row => row;
    public int SpotNumber => spotNumber;

    public string SpotID => $"{row}-{spotNumber:00}";

    public SpotState CurrentState => currentState;

    public bool IsAvailable => currentState == SpotState.Available;
    public bool IsReserved => currentState == SpotState.Reserved;
    public bool IsOccupied => currentState == SpotState.Occupied;

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    public void Configure(int floor, string rowName, int number)
    {
        floorNumber = floor;
        row = rowName;
        spotNumber = number;
    }

    public bool Reserve()
    {
        if (!IsAvailable)
            return false;

        currentState = SpotState.Reserved;
        return true;
    }

    public void Occupy()
    {
        currentState = SpotState.Occupied;
    }

    public void Release()
    {
        currentState = SpotState.Available;
    }

    private void OnDrawGizmosSelected()
    {
        BoxCollider box = GetComponent<BoxCollider>();

        if (box == null)
            return;

        switch (currentState)
        {
            case SpotState.Available:
                Gizmos.color = new Color(0f, 1f, 0f, 0.25f);
                break;

            case SpotState.Reserved:
                Gizmos.color = new Color(1f, 0.75f, 0f, 0.35f);
                break;

            case SpotState.Occupied:
                Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
                break;
        }

        Matrix4x4 previousMatrix = Gizmos.matrix;

        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(box.center, box.size);

        Gizmos.matrix = previousMatrix;
    }
}