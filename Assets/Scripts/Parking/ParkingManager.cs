using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ParkingManager : MonoBehaviour
{
    [Header("Parking Spots")]
    [SerializeField] private List<ParkingSpot> parkingSpots = new();

    [Header("Parking Statistics")]
    [SerializeField] private int totalSpots;
    [SerializeField] private int availableSpots;
    [SerializeField] private int reservedSpots;
    [SerializeField] private int occupiedSpots;

    [Header("Current Assignment")]
    [SerializeField] private ParkingSpot assignedSpot;

    public int TotalSpots => parkingSpots.Count;

    public int AvailableSpots =>
        parkingSpots.Count(spot => spot.IsAvailable);

    public int ReservedSpots =>
        parkingSpots.Count(spot => spot.IsReserved);

    public int OccupiedSpots =>
        parkingSpots.Count(spot => spot.IsOccupied);

    public ParkingSpot AssignedSpot => assignedSpot;

    public bool HasAvailableSpots => AvailableSpots > 0;

    public bool HasAssignedSpot => assignedSpot != null;

    private void Awake()
    {
        FindParkingSpots();
    }

    [ContextMenu("Find Parking Spots")]
    public void FindParkingSpots()
    {
        parkingSpots = GetComponentsInChildren<ParkingSpot>(true)
            .OrderBy(spot => spot.FloorNumber)
            .ThenBy(spot => spot.Row)
            .ThenBy(spot => spot.SpotNumber)
            .ToList();

        UpdateStatistics();

        Debug.Log($"Found {totalSpots} parking spots.");
    }

    public ParkingSpot AssignRandomSpot()
    {
        if (assignedSpot != null)
            return assignedSpot;

        List<ParkingSpot> available = parkingSpots
            .Where(spot => spot.IsAvailable)
            .ToList();

        if (available.Count == 0)
        {
            Debug.LogWarning("Parking is full.");
            return null;
        }

        int randomIndex = Random.Range(0, available.Count);

        ParkingSpot selectedSpot = available[randomIndex];

        if (!selectedSpot.Reserve())
            return null;

        assignedSpot = selectedSpot;

        UpdateStatistics();

        Debug.Log(
            $"Parking spot assigned: {assignedSpot.SpotID}, " +
            $"Floor {assignedSpot.FloorNumber}"
        );

        return assignedSpot;
    }

    public void OccupyAssignedSpot()
    {
        if (assignedSpot == null)
            return;

        assignedSpot.Occupy();

        UpdateStatistics();

        Debug.Log(
            $"Parking spot occupied: {assignedSpot.SpotID}"
        );
    }

    public void ReleaseAssignedSpot()
    {
        if (assignedSpot == null)
            return;

        Debug.Log(
            $"Parking spot released: {assignedSpot.SpotID}"
        );

        assignedSpot.Release();
        assignedSpot = null;

        UpdateStatistics();
    }

    public void UpdateStatistics()
    {
        totalSpots = TotalSpots;
        availableSpots = AvailableSpots;
        reservedSpots = ReservedSpots;
        occupiedSpots = OccupiedSpots;
    }

    [ContextMenu("Test - Assign Random Spot")]
    private void TestAssignRandomSpot()
    {
        if (Application.isPlaying)
            AssignRandomSpot();
    }

    [ContextMenu("Test - Occupy Assigned Spot")]
    private void TestOccupyAssignedSpot()
    {
        if (Application.isPlaying)
            OccupyAssignedSpot();
    }

    [ContextMenu("Test - Release Assigned Spot")]
    private void TestReleaseAssignedSpot()
    {
        if (Application.isPlaying)
            ReleaseAssignedSpot();
    }
}