using UnityEngine;

public class Final_LabelBillboard : MonoBehaviour
{
    public Transform target;

    private void LateUpdate()
    {
        if (target == null && Camera.main != null) target = Camera.main.transform;
        if (target == null) return;

        Vector3 direction = target.position - transform.position;
        if (direction.sqrMagnitude > 0.001f)
            // TextMesh front faces -Z, so look the back of the object toward the camera.
            transform.rotation = Quaternion.LookRotation(-direction.normalized, Vector3.up);
    }
}
