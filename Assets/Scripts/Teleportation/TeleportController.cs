using System.Collections;
using UnityEngine;

public class TeleportController : MonoBehaviour
{
    [Header("Teleport points (positions pré-définies)")]
    public Transform[] points;

    [Header("FX (optionnel) - prefab d'effet (particules / cercle / etc.)")]
    public GameObject fxPrefab;

    [Header("Timing minimal")]
    public float fxDuration = 0.35f;

    bool isTeleporting;

    // Appel par index (points[index])
    public void TeleportTo(int index)
    {
        if (isTeleporting) return;
        if (points == null || points.Length == 0) return;
        if (index < 0 || index >= points.Length) return;

        StartCoroutine(TeleportRoutine(points[index].position, points[index].rotation));
    }

    // Appel direct à une position (utile si tu veux un point custom)
    public void TeleportTo(Vector3 position, Quaternion rotation)
    {
        if (isTeleporting) return;
        StartCoroutine(TeleportRoutine(position, rotation));
    }

    IEnumerator TeleportRoutine(Vector3 targetPos, Quaternion targetRot)
    {
        isTeleporting = true;

        GameObject fx1 = SpawnFx();
        yield return new WaitForSeconds(fxDuration);

        // Téléportation
        transform.SetPositionAndRotation(targetPos, targetRot);

        GameObject fx2 = SpawnFx();
        yield return new WaitForSeconds(fxDuration);

        // Nettoyage
        if (fx1) Destroy(fx1);
        if (fx2) Destroy(fx2);

        isTeleporting = false;
    }

    GameObject SpawnFx()
    {
        if (!fxPrefab) return null;
        // FX centré sur le joueur, parenté au joueur pour suivre (animation “autour de lui”)
        return Instantiate(fxPrefab, transform.position, Quaternion.identity, transform);
    }
}
