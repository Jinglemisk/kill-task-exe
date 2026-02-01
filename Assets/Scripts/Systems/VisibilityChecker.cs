using UnityEngine;

[DisallowMultipleComponent]
public class VisibilityChecker : MonoBehaviour
{
    [SerializeField] Camera _camera;

    Plane[] _planes;
    int _lastPlaneFrame = -1;

    void Awake()
    {
        if (_camera == null)
            _camera = GetComponent<Camera>();
    }

    public bool IsPointVisible(Vector3 point, LayerMask occluders, float heightOffset = 1.2f, float boundsSize = 0.2f)
    {
        Camera cam = GetCamera();
        if (cam == null)
            return false;

        EnsurePlanes(cam);

        Vector3 checkPoint = point + Vector3.up * heightOffset;
        Bounds bounds = new Bounds(checkPoint, Vector3.one * boundsSize);
        if (!GeometryUtility.TestPlanesAABB(_planes, bounds))
            return false;

        Vector3 origin = cam.transform.position;
        Vector3 toPoint = checkPoint - origin;
        float distance = toPoint.magnitude;
        if (distance <= 0.01f)
            return true;

        if (Physics.Raycast(origin, toPoint.normalized, out RaycastHit hit, distance, occluders, QueryTriggerInteraction.Ignore))
            return false;

        return true;
    }

    public bool IsPointHidden(Vector3 point, LayerMask occluders, float heightOffset = 1.2f, float boundsSize = 0.2f)
    {
        return !IsPointVisible(point, occluders, heightOffset, boundsSize);
    }

    Camera GetCamera()
    {
        if (_camera != null)
            return _camera;

        _camera = Camera.main;
        return _camera;
    }

    void EnsurePlanes(Camera cam)
    {
        if (_lastPlaneFrame == Time.frameCount && _planes != null)
            return;

        _planes = GeometryUtility.CalculateFrustumPlanes(cam);
        _lastPlaneFrame = Time.frameCount;
    }
}
