using UnityEngine;

public class ResetButtonOnGrab : MonoBehaviour
{
    [Header("Logic")]
    public ResetTower resetTower;

    [Header("Visual")]
    public Renderer targetRenderer;
    public Material idleMaterial;
    public Material grabbedMaterial;

    bool locked;

    void Awake()
    {
        if (targetRenderer != null && idleMaterial != null)
            targetRenderer.material = idleMaterial;
    }

    public void OnGrab()
    {
        if (locked) return;
        locked = true;

        if (targetRenderer != null && grabbedMaterial != null)
            targetRenderer.material = grabbedMaterial;

        if (resetTower != null)
            resetTower.DoReset();
    }

    public void OnRelease()
    {
        locked = false;

        if (targetRenderer != null && idleMaterial != null)
            targetRenderer.material = idleMaterial;
    }
}
