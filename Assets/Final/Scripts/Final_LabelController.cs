using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Final_LabelController : MonoBehaviour
{
    public Transform targetRoot;
    public bool labelsVisible;

    private readonly List<GameObject> labelObjects = new List<GameObject>();

    private void Awake()
    {
        CollectLabels();
        SetLabelsVisible(false);
        Debug.Log("[Final] Label controller ready: " + labelObjects.Count + " label objects");
    }

    private void Start()
    {
        CollectLabels();
        SetLabelsVisible(false);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        bool pressed = keyboard != null && keyboard.lKey.wasPressedThisFrame;
        pressed |= Input.GetKeyDown(KeyCode.L);
        if (pressed)
        {
            Debug.Log("[Final] L pressed; labels now " + (!labelsVisible ? "visible" : "hidden"));
            SetLabelsVisible(!labelsVisible);
        }
    }

    private void CollectLabels()
    {
        labelObjects.Clear();
        Final_LabelBillboard[] labels = Resources.FindObjectsOfTypeAll<Final_LabelBillboard>();
        foreach (Final_LabelBillboard label in labels)
        {
            if (label.gameObject.scene == gameObject.scene && !labelObjects.Contains(label.gameObject))
                labelObjects.Add(label.gameObject);
        }
    }

    public void SetLabelsVisible(bool visible)
    {
        labelsVisible = visible;
        for (int i = 0; i < labelObjects.Count; i++)
        {
            if (labelObjects[i] != null)
                labelObjects[i].SetActive(visible);
        }
    }
}
