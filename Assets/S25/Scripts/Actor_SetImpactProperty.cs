using UnityEngine;
public class Actor_SetImpactProperty : MonoBehaviour
{
    public Renderer targetRenderer;
    public string positionProperty = "_ImpactPosition";
    public string timeProperty = "_ImpactTime";
    MaterialPropertyBlock block;
    void Awake()
    {
        if (targetRenderer == null) targetRenderer = GetComponent<Renderer>();
        block = new MaterialPropertyBlock();
        if (targetRenderer != null) { targetRenderer.GetPropertyBlock(block); block.SetFloat(timeProperty, -1000f); targetRenderer.SetPropertyBlock(block); }
        var trigger = GetComponent<Trigger_OnClickPoint>();
        if (trigger != null) trigger.OnClick.AddListener(Actor_SetImpact);
    }

    // Fallback for Game view clicks when the editor input polling path is not focused.
    void OnMouseDown()
    {
        if (Camera.main == null) return;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f) && hit.collider == GetComponent<Collider>())
            Actor_SetImpact(hit.point);
    }
    public void Actor_SetImpact(Vector3 worldPoint)
    {
        if (targetRenderer == null) return;
        if (block == null) block = new MaterialPropertyBlock();
        targetRenderer.GetPropertyBlock(block);
        block.SetVector(positionProperty, worldPoint);
        block.SetFloat(timeProperty, Shader.GetGlobalVector("_Time").y);
        targetRenderer.SetPropertyBlock(block);
    }
}
