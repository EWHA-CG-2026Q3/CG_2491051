using UnityEngine;
using UnityEngine.Events;
public class Trigger_OnClickSurface : MonoBehaviour
{
    [System.Serializable] public class PointEvent : UnityEvent<Vector3> { }
    public PointEvent OnClick = new PointEvent();
    Collider targetCollider;
    void Awake() { targetCollider = GetComponent<Collider>(); var actor = GetComponent<Actor_SpawnDecal>(); if (actor != null) OnClick.AddListener(actor.SpawnAt); }
    void Update()
    {
        if (!Input.GetMouseButtonDown(0) || targetCollider == null || Camera.main == null) return;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f) && hit.collider == targetCollider) OnClick.Invoke(hit.point);
    }
}
