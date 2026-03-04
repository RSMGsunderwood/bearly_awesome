using MoreMountains.TopDownEngine;
using UnityEngine;

public class ShadowCaster : MonoBehaviour
{
    [SerializeField]
    private GameObject shadowObject;

    [SerializeField]
    private Transform raycastOrigin;

    [SerializeField]
    private float maxShadowDistance = 3.0f;

    [SerializeField]
    private float shadowHeightModifier = 0.5f;

    [SerializeField]
    private LayerMask groundLayer;  // The layer mask for the "Ground" layer

    private TopDownController3D characterController;

    private void Start()
    {
        characterController = GetComponent<TopDownController3D>();
        Vector3 shadowPosition = new Vector3(transform.position.x, transform.position.y + shadowHeightModifier, transform.position.z);
        shadowObject.transform.position = shadowPosition;
    }

    private void Update()
    {
        CastShadowRaycast();
    }

    private void CastShadowRaycast()
    {
        RaycastHit hit;
        Vector3 rayOrigin = raycastOrigin.position;
        Vector3 rayDirection = Vector3.down;

        // Perform the raycast only on the specified ground layer
        if (Physics.Raycast(rayOrigin, rayDirection, out hit, maxShadowDistance, groundLayer))
        {
            SetShadowPosition(hit.point, hit.distance);
        }
        else
        {
            SetShadowPosition(rayOrigin + rayDirection * maxShadowDistance, maxShadowDistance);
        }
    }

    private void SetShadowPosition(Vector3 hitPoint, float hitDistance)
    {
        if (shadowObject)
        {
            if(characterController.Grounded)
            {
                Vector3 shadowPosition = new Vector3(transform.position.x, transform.position.y + shadowHeightModifier, transform.position.z);
                shadowObject.transform.position = shadowPosition;
            }
            else
            {
                Vector3 shadowPosition = new Vector3(transform.position.x, transform.position.y - maxShadowDistance, transform.position.z);

                if (hitDistance < maxShadowDistance)
                {
                    shadowPosition = new Vector3(transform.position.x, hitPoint.y + shadowHeightModifier, transform.position.z);
                }

                shadowObject.transform.position = shadowPosition;
            }
        }
    }
}