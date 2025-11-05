using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARDebug : MonoBehaviour
{
    private ARTrackedImageManager _manager;

    void Awake()
    {
        _manager = FindObjectOfType<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        _manager.trackedImagesChanged += OnChanged;
    }

    void OnDisable()
    {
        _manager.trackedImagesChanged -= OnChanged;
    }

    void OnChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var img in args.added)
            Debug.Log("✅ Image detected: " + img.referenceImage.name);
    }
}
