using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

[RequireComponent(typeof(ARRaycastManager), typeof(SpawnedObjectManager))]
[DisallowMultipleComponent]
public class ARRaycaster : MonoBehaviour
{
    ARRaycastManager m_RaycastManager;

    SpawnedObjectManager m_SpawnedManager;


    List<ARRaycastHit> m_hits = new();

    void Awake()
    {
        m_RaycastManager = GetComponent<ARRaycastManager>();
        m_SpawnedManager = GetComponent<SpawnedObjectManager>();
    }

    bool TryGetTouchPos(out Vector2 touchPos)
    {
        if (Input.touchCount > 0)
        {
            touchPos = Input.GetTouch(0).position;
            return true;
        }
        touchPos = Vector2.zero;
        return false;
    }


    void Update()
    {
        if (!m_SpawnedManager.CanSpawn) return;
        if (!TryGetTouchPos(out var touchPos))
            return;

        if (!m_RaycastManager.Raycast(touchPos, m_hits, UnityEngine.XR.ARSubsystems.TrackableType.PlaneWithinPolygon))
            return;

        var hit = m_hits[0].pose;
        m_SpawnedManager.Spawn(hit);
    }
}
