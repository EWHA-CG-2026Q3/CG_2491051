using UnityEngine;

public class Final_CameraPath : MonoBehaviour
{
    public Transform target;
    public bool playOnStart = false;
    public float duration = 18f;
    public Vector3[] controlPoints =
    {
        new Vector3(0.25f, 2.40f, 2.70f),
        new Vector3(-0.70f, 2.45f, 2.35f),
        new Vector3(-0.55f, 2.55f, 1.35f),
        new Vector3(0.25f, 2.35f, 1.05f)
    };

    private float elapsed;
    private Vector3 initialPosition;
    private Quaternion initialRotation;

    private void Start()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        if (playOnStart) elapsed = 0f;
    }

    private void Update()
    {
        if (!playOnStart || controlPoints == null || controlPoints.Length < 4)
            return;

        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / Mathf.Max(0.1f, duration));
        Vector3 position = Bezier(controlPoints[0], controlPoints[1], controlPoints[2], controlPoints[3], t);
        transform.position = position;
        if (target != null)
        {
            Vector3 look = target.position - transform.position;
            if (look.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look.normalized, Vector3.up), Time.deltaTime * 4f);
        }
        if (t >= 1f) elapsed = 0f;
    }

    private static Vector3 Bezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1f - t;
        return u * u * u * p0 + 3f * u * u * t * p1 + 3f * u * t * t * p2 + t * t * t * p3;
    }

    private void OnDrawGizmos()
    {
        if (controlPoints == null || controlPoints.Length < 4) return;
        Gizmos.color = new Color(0.25f, 0.8f, 1f, 0.85f);
        Vector3 previous = controlPoints[0];
        for (int i = 1; i <= 32; i++)
        {
            Vector3 current = Bezier(controlPoints[0], controlPoints[1], controlPoints[2], controlPoints[3], i / 32f);
            Gizmos.DrawLine(previous, current);
            previous = current;
        }
        Gizmos.DrawSphere(controlPoints[0], 0.035f);
        Gizmos.DrawSphere(controlPoints[3], 0.035f);
    }
}
