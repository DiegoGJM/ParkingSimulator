using UnityEngine;

[RequireComponent(typeof(ParkingSpot))]
public class ParkingSpotHighlight : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject highlightRoot;

    [Header("Highlight Materials")]
    [SerializeField] private Material yellowMaterial;
    [SerializeField] private Material greenMaterial;
    [SerializeField] private Material redMaterial;

    [Header("Pulse Settings")]
    [SerializeField] private float pulseSpeed = 3f;

    [Range(0f, 1f)]
    [SerializeField] private float minBrightness = 0.4f;

    private ParkingSpot parkingSpot;
    private ParkingManager parkingManager;

    private Renderer[] lineRenderers;
    private MaterialPropertyBlock propertyBlock;

    private Material currentMaterial;
    private bool incorrectParking;

    private static readonly int BaseColor =
        Shader.PropertyToID("_BaseColor");

    private void Awake()
    {
        parkingSpot = GetComponent<ParkingSpot>();

        parkingManager =
            GetComponentInParent<ParkingManager>();

        if (highlightRoot == null ||
            parkingManager == null ||
            yellowMaterial == null ||
            greenMaterial == null ||
            redMaterial == null)
        {
            Debug.LogError(
                $"Missing highlight references on {gameObject.name}"
            );

            enabled = false;
            return;
        }

        lineRenderers =
            highlightRoot.GetComponentsInChildren<Renderer>(true);

        propertyBlock = new MaterialPropertyBlock();

        highlightRoot.SetActive(false);
    }

    private void Update()
    {
        if (parkingManager.AssignedSpot != parkingSpot ||
            parkingSpot.IsAvailable)
        {
            HideHighlight();
            return;
        }

        if (!highlightRoot.activeSelf)
            highlightRoot.SetActive(true);

        if (parkingSpot.IsOccupied)
        {
            ApplyMaterial(greenMaterial);
        }
        else if (incorrectParking)
        {
            ApplyMaterial(redMaterial);
        }
        else if (parkingSpot.IsReserved)
        {
            ApplyMaterial(yellowMaterial);
            UpdatePulse();
        }
    }

    private void ApplyMaterial(Material material)
    {
        if (currentMaterial == material)
            return;

        currentMaterial = material;

        foreach (Renderer line in lineRenderers)
        {
            line.sharedMaterial = material;
            line.SetPropertyBlock(null);
        }
    }

    private void UpdatePulse()
    {
        float pulse =
            (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;

        float brightness =
            Mathf.Lerp(minBrightness, 1f, pulse);

        Color color =
            yellowMaterial.GetColor(BaseColor) * brightness;

        color.a = 1f;

        propertyBlock.SetColor(BaseColor, color);

        foreach (Renderer line in lineRenderers)
        {
            line.SetPropertyBlock(propertyBlock);
        }
    }

    private void HideHighlight()
    {
        if (highlightRoot.activeSelf)
            highlightRoot.SetActive(false);

        incorrectParking = false;
        currentMaterial = null;
    }

    public void SetIncorrectParking(bool incorrect)
    {
        incorrectParking = incorrect;
    }
}