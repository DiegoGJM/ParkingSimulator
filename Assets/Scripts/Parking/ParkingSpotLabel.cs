using UnityEngine;
using TMPro;

[ExecuteAlways]
[RequireComponent(typeof(TextMeshPro))]
public class ParkingSpotLabel : MonoBehaviour
{
    [Header("Label Settings")]
    [SerializeField] private float positionOffset = 1.65f;
    [SerializeField] private float heightOffset = -1.07f;

    private ParkingSpot parkingSpot;
    private TextMeshPro label;

    private void OnEnable()
    {
        RefreshLabel();
    }

    private void Start()
    {
        RefreshLabel();
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (!Application.isPlaying)
        {
            RefreshLabel();
        }
    }
#endif

    public void RefreshLabel()
    {
        if (parkingSpot == null)
            parkingSpot = GetComponentInParent<ParkingSpot>();

        if (label == null)
            label = GetComponent<TextMeshPro>();

        if (parkingSpot == null || label == null)
            return;

        if (label.text != parkingSpot.SpotID)
            label.text = parkingSpot.SpotID;

        bool isRowA = parkingSpot.Row == "A";

        float positionZ = isRowA
            ? positionOffset
            : -positionOffset;

        float rotationY = isRowA ? 180f : 0f;

        Vector3 targetPosition = new Vector3(
            0f,
            heightOffset,
            positionZ
        );

        Quaternion targetRotation = Quaternion.Euler(
            90f,
            rotationY,
            0f
        );

        if (transform.localPosition != targetPosition)
            transform.localPosition = targetPosition;

        if (transform.localRotation != targetRotation)
            transform.localRotation = targetRotation;
    }
}