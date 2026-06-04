using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARTrackingImageSpawner : MonoBehaviour
{
    [SerializeField] private GameObject planePrefab;
    [SerializeField] private float planeScale = 0.1f;

    private GameObject spawnedPlane;
    private ARTrackedImageManager trackedImageManager;

    private void OnEnable()
    {
        trackedImageManager = GetComponent<ARTrackedImageManager>();
        if (trackedImageManager == null)
        {
            trackedImageManager = FindFirstObjectByType<ARTrackedImageManager>();
        }

        if (trackedImageManager != null)
        {
            trackedImageManager.trackablesChanged.AddListener(OnImageChanged);
            Debug.Log("AR Image Tracking Started Successfully.");
        }
        else
        {
            Debug.LogError("ARTrackedImageManager component is missing in the scene!");
        }
    }

    private void OnDisable()
    {
        if (trackedImageManager != null)
        {
            trackedImageManager.trackablesChanged.RemoveListener(OnImageChanged);
        }
    }

    private void OnImageChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        // Handle newly detected images
        foreach (var trackedImage in eventArgs.added)
        {
            UpdateImage(trackedImage);
        }

        // Handle updated images (crucial for tracking state transitions)
        foreach (var trackedImage in eventArgs.updated)
        {
            UpdateImage(trackedImage);
        }
    }

    private void UpdateImage(ARTrackedImage trackedImage)
    {
        // Only spawn/position the plane if the target image is actively and fully tracked
        if (trackedImage.trackingState == TrackingState.Tracking)
        {
            if (spawnedPlane == null)
            {
                // Instantiate as a root object (no parent) to:
                // 1. Prevent the plane from inheriting non-uniform physical scale of the image trackable (which warps/stretches it).
                // 2. Allow Rigidbody physics and PlaneController velocity to move the plane smoothly without parent-child conflict.
                spawnedPlane = Instantiate(planePrefab, trackedImage.transform.position, trackedImage.transform.rotation);
                
                // Apply a clean, uniform local scale
                spawnedPlane.transform.localScale = Vector3.one * planeScale;

                Debug.Log($"Plane Spawned successfully at {trackedImage.transform.position} with scale {planeScale}");
            }
            else
            {
                // If already spawned but hidden or disabled, reactivate and place it
                if (!spawnedPlane.activeSelf)
                {
                    spawnedPlane.transform.position = trackedImage.transform.position;
                    spawnedPlane.transform.rotation = trackedImage.transform.rotation;
                    spawnedPlane.SetActive(true);
                    Debug.Log("Plane Reactivated.");
                }
            }
        }
        else if (trackedImage.trackingState == TrackingState.None)
        {
            // Optional: Hide the plane if the image is completely lost.
            // For a joystick controlled game, you might want to keep the plane active so the player can keep flying,
            // or hide it to enforce strict AR presence. We'll leave it active for more fun gameplay unless fully lost.
            if (spawnedPlane != null)
            {
                // spawnedPlane.SetActive(false);
            }
        }
    }
}

