using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class ParkingRowGenerator : EditorWindow
{
    private ParkingSpot firstSpot;
    private int totalSpots = 14;
    private float spacing = 2.35f;

    [MenuItem("Tools/Parking Simulator/Generate Parking Row")]
    public static void ShowWindow()
    {
        GetWindow<ParkingRowGenerator>("Parking Generator");
    }

    private void OnGUI()
    {
        GUILayout.Label(
            "Parking Row Generator",
            EditorStyles.boldLabel
        );

        EditorGUILayout.Space();

        firstSpot = (ParkingSpot)EditorGUILayout.ObjectField(
            "First Parking Spot",
            firstSpot,
            typeof(ParkingSpot),
            true
        );

        totalSpots = EditorGUILayout.IntField(
            "Total Spots",
            totalSpots
        );

        spacing = EditorGUILayout.FloatField(
            "Spacing",
            spacing
        );

        EditorGUILayout.Space();

        if (firstSpot != null)
        {
            EditorGUILayout.LabelField(
                "Floor",
                firstSpot.FloorNumber.ToString()
            );

            EditorGUILayout.LabelField(
                "Row",
                firstSpot.Row
            );

            EditorGUILayout.LabelField(
                "First Spot",
                firstSpot.SpotID
            );

            Vector3 lastPosition =
                firstSpot.transform.localPosition +
                Vector3.right * spacing * (totalSpots - 1);

            EditorGUILayout.LabelField(
                "Last Position X",
                lastPosition.x.ToString("F2")
            );
        }

        EditorGUILayout.Space();

        using (new EditorGUI.DisabledScope(
            firstSpot == null ||
            totalSpots < 2 ||
            totalSpots > 100 ||
            spacing <= 0f ||
            EditorApplication.isPlaying
        ))
        {
            if (GUILayout.Button(
                "Generate Parking Spots",
                GUILayout.Height(35)
            ))
            {
                GenerateRow();
            }
        }
    }

    private void GenerateRow()
    {
        Transform parent = firstSpot.transform.parent;

        if (parent == null || EditorUtility.IsPersistent(firstSpot))
        {
            Debug.LogError(
                "Select the first parking spot from the scene."
            );

            return;
        }

        GameObject prefab =
            PrefabUtility.GetCorrespondingObjectFromSource(
                firstSpot.gameObject
            );

        if (prefab == null ||
            prefab.GetComponent<ParkingSpot>() == null)
        {
            Debug.LogError(
                "The first parking spot must be a ParkingSpot prefab instance."
            );

            return;
        }

        Undo.IncrementCurrentGroup();

        int undoGroup = Undo.GetCurrentGroup();

        Undo.SetCurrentGroupName("Generate Parking Row");

        int createdCount = 0;

        for (int i = 1; i < totalSpots; i++)
        {
            int number = firstSpot.SpotNumber + i;

            string spotName =
                $"ParkingSpot_{firstSpot.Row}{number:00}";

            if (parent.Find(spotName) != null)
                continue;

            GameObject newSpot =
                (GameObject)PrefabUtility.InstantiatePrefab(
                    prefab,
                    parent
                );

            Undo.RegisterCreatedObjectUndo(
                newSpot,
                "Create Parking Spot"
            );

            newSpot.name = spotName;

            newSpot.transform.localPosition =
                firstSpot.transform.localPosition +
                Vector3.right * spacing * i;

            newSpot.transform.localRotation =
                firstSpot.transform.localRotation;

            newSpot.transform.localScale =
                firstSpot.transform.localScale;

            ParkingSpot parkingSpot =
                newSpot.GetComponent<ParkingSpot>();

            parkingSpot.Configure(
                firstSpot.FloorNumber,
                firstSpot.Row,
                number
            );

            parkingSpot.Release();

            PrefabUtility.RecordPrefabInstancePropertyModifications(
                parkingSpot
            );

            PrefabUtility.RecordPrefabInstancePropertyModifications(
                newSpot.transform
            );

            PrefabUtility.RecordPrefabInstancePropertyModifications(
                newSpot
            );

            createdCount++;
        }

        Undo.CollapseUndoOperations(undoGroup);

        EditorSceneManager.MarkSceneDirty(
            firstSpot.gameObject.scene
        );

        Debug.Log(
            $"Generated {createdCount} parking spots in Row {firstSpot.Row}."
        );
    }
}