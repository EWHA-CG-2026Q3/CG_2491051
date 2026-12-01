using System.Collections.Generic;
using UnityEngine;
public class Actor_SpawnDecal : MonoBehaviour
{
    public GameObject decalPrefab; public Transform parent; public int maxDecals = 48;
    readonly List<GameObject> spawned = new List<GameObject>();
    public void SpawnAt(Vector3 worldPoint)
    {
        if (decalPrefab == null) return;
        if (spawned.Count >= maxDecals) { if (spawned[0] != null) Destroy(spawned[0]); spawned.RemoveAt(0); }
        spawned.Add(Instantiate(decalPrefab, worldPoint + Vector3.up * 0.015f, decalPrefab.transform.rotation, parent));
    }
    public void EndPath() { }
}
