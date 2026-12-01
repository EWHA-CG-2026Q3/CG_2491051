using UnityEngine;
using UnityEngine.Events;
public class Trigger_OnDragSurface : MonoBehaviour
{
    [System.Serializable] public class PointEvent : UnityEvent<Vector3> { }
    public PointEvent OnDrag = new PointEvent();
    public UnityEvent OnDragEnd = new UnityEvent();
    public float spacing = 0.15f;
    Collider targetCollider; Vector3 lastPoint; bool dragging;
    void Awake()
    {
        targetCollider = GetComponent<Collider>(); var actor = GetComponent<Actor_SpawnDecal>();
        if (actor != null) { OnDrag.AddListener(actor.SpawnAt); OnDragEnd.AddListener(actor.EndPath); }
    }
    void Update()
    {
        if (Camera.main == null || targetCollider == null) return;
        if (Input.GetMouseButtonDown(0) && TryPoint(out Vector3 p)) { dragging = true; lastPoint = p; OnDrag.Invoke(p); }
        if (dragging && Input.GetMouseButton(0) && TryPoint(out Vector3 current) && Vector3.Distance(current, lastPoint) >= spacing) { lastPoint = current; OnDrag.Invoke(current); }
        if (dragging && Input.GetMouseButtonUp(0)) { dragging = false; OnDragEnd.Invoke(); }
    }
    bool TryPoint(out Vector3 point)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f) && hit.collider == targetCollider) { point = hit.point; return true; }
        point = default; return false;
    }
}
