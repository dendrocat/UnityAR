using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

[RequireComponent(typeof(ARTrackedImageManager))]
public class ARTrackedImageManagerListener : MonoBehaviour
{
    [SerializeField, Range(0.01f, 1f)]
    float m_SpawnedObjectScale = 0.1f;


    [SerializeField] TextMeshProUGUI text;

    [SerializeField] TextMeshProUGUI textListener;

    ARTrackedImageManager m_ARTracked;
    void Awake()
    {
        m_ARTracked = GetComponent<ARTrackedImageManager>();
        m_ARTracked.enabled = true;
        text.text = m_ARTracked == null ? "Not found" : "Found";
        text.text += '\n';
        text.text += m_ARTracked.referenceLibrary == null ? "Library is null" : "Library is not null";
        text.text += '\n';
        text.text += $"Library count : {m_ARTracked.referenceLibrary.count}";
    }


    void OnEnable()
    {
        m_ARTracked.trackablesChanged.AddListener(Listen);
        text.text += "\nAdded Listener";
    }

    void OnDisable()
    {
        m_ARTracked.trackablesChanged.RemoveListener(Listen);
        text.text += "\nRemoved Listener";
    }
    void Listen(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        textListener.text = "\nListener Activated\n";
        foreach (var image in eventArgs.added)
            image.transform.localScale = Vector3.one * m_SpawnedObjectScale;

        if (eventArgs.updated.Count > 0)
        {
            textListener.text += eventArgs.updated[0].referenceImage.name + "\n";
            textListener.text += eventArgs.updated[0].trackingState + "\n";
            textListener.text += eventArgs.updated[0].transform.position + "\n";
        }
    }
}
