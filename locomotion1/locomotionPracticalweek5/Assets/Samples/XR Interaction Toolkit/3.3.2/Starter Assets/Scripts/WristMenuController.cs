using UnityEngine;

public class WristMenuController : MonoBehaviour
{
    public GameObject menuCanvas;
    public Transform head;                       // leave empty = uses Main Camera
    [Range(0f, 1f)] public float showThreshold = 0.6f;
    [Range(0f, 1f)] public float hideThreshold = 0.4f;
    public bool alwaysShow = false;              // tick to test placement

    void Start()
    {
        if (head == null && Camera.main != null) head = Camera.main.transform;
        menuCanvas.SetActive(alwaysShow);
    }

    void Update()
    {
        if (alwaysShow) { menuCanvas.SetActive(true); return; }
        if (head == null) return;

        Transform menu = menuCanvas.transform;
        Vector3 toHead = (head.position - menu.position).normalized;

        // UI is readable from its -forward side; 1 = facing you, -1 = facing away
        float facing = Vector3.Dot(-menu.forward, toHead);

        bool visible = menuCanvas.activeSelf;
        if (!visible && facing > showThreshold) menuCanvas.SetActive(true);
        else if (visible && facing < hideThreshold) menuCanvas.SetActive(false);
    }
}