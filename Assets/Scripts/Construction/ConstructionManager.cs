
using UnityEngine;

public class ConstructionManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform character;
    [SerializeField] private GameObject buildingSitePrefab;
    [SerializeField] private Material hologramMaterial;
    [SerializeField] private Inventory playerInventory;

    public Inventory PlayerInventory => playerInventory;

    [Header("Placement")]
    [SerializeField] private float placementDistance = 4f;
    [SerializeField] private float groundRayHeight = 5f;
    [SerializeField] private float placementCheckHeight = 5f;

    [Header("Layers")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask obstacleLayer;

    [Header("Preview Colors")]
    [SerializeField] private Color validColor = Color.green;
    [SerializeField] private Color invalidColor = Color.red;

    private BuildingData selectedBuilding;
    private GameObject previewObject;
    private Renderer[] previewRenderers;

    private bool canPlace;
    private Vector3 placementPosition;
    private Quaternion placementRotation;

    private void Awake()
    {
        if (playerInventory == null)
            playerInventory = FindAnyObjectByType<Inventory>();
    }

    private void Update()
    {
        if (previewObject == null)
            return;

        UpdatePreview();

    }

    public bool CanAfford(BuildingData buildingData)
    {
        return buildingData != null && playerInventory != null &&
               playerInventory.HasItems(buildingData.requiredResources);
    }

    public bool SelectBuilding(BuildingData buildingData)
    {
        if (!CanAfford(buildingData))
            return false;

        CancelPlacement();
        selectedBuilding = buildingData;

        previewObject = Instantiate(
            selectedBuilding.prefab
        );

        // Disable colliders on the preview.
        foreach (Collider col in previewObject.GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }
        previewObject.GetComponent<Building>().enabled = false;
        previewRenderers = previewObject.GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in previewRenderers)
        {
            Material[] materials = new Material[renderer.sharedMaterials.Length];

            for (int i = 0; i < materials.Length; i++)
                materials[i] = hologramMaterial;

            renderer.sharedMaterials = materials;
        }

        return true;
    }

    private void UpdatePreview()
    {
        Vector3 forward = Vector3.ProjectOnPlane(
            character.forward,
            Vector3.up
        ).normalized;

        placementRotation = Quaternion.LookRotation(forward);

        Vector3 targetPosition =
            character.position + forward * placementDistance;

        Vector3 rayOrigin = targetPosition + Vector3.up * groundRayHeight;

        if (Physics.Raycast(
            rayOrigin,
            Vector3.down,
            out RaycastHit hit,
            groundRayHeight * 2f,
            groundLayer))
        {
            placementPosition = hit.point;

            previewObject.transform.SetPositionAndRotation(
                placementPosition,
                placementRotation
            );

            canPlace = CheckPlacement();

            UpdatePreviewColor();
        }
        else
        {
            canPlace = false;
            UpdatePreviewColor();
        }
    }

    private bool CheckPlacement()
    {
        Vector2 size = selectedBuilding.footprint.size;

        Vector3 halfExtents = new Vector3(
            size.x * 0.5f,
            placementCheckHeight * 0.5f,
            size.y * 0.5f
        );

        Vector3 checkCenter = placementPosition +
                              Vector3.up * (placementCheckHeight * 0.5f);

        Collider[] overlaps = Physics.OverlapBox(
            checkCenter,
            halfExtents,
            placementRotation,
            obstacleLayer
        );

        return overlaps.Length == 0;
    }

    private void UpdatePreviewColor()
    {
        Color color = canPlace ? validColor : invalidColor;

        foreach (Renderer renderer in previewRenderers)
        {
            foreach (Material material in renderer.sharedMaterials)
            {
                material.SetColor("_fresnel_color", color);
            }
        }
    }

    public bool ConfirmPlacement()
    {
        if (previewObject == null || selectedBuilding == null || !canPlace)
            return false;

        if (!CheckPlacement())
            return false;

        if (playerInventory == null || !playerInventory.TryRemoveItems(selectedBuilding.requiredResources))
            return false;

        GameObject constructionSideObj =Instantiate(
            buildingSitePrefab,
            placementPosition,
            placementRotation
        );
        constructionSideObj.GetComponent<ConstructionSite>().SetBuilding(selectedBuilding);
        CancelPlacement();
        return true;
    }

    public void CancelPlacement()
    {
        if (previewObject != null)
            Destroy(previewObject);

        previewObject = null;
        previewRenderers = null;
        selectedBuilding = null;
        canPlace = false;

    }
}
