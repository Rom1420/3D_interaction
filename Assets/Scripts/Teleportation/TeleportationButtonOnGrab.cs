using System.Collections;
using UnityEngine;

public class TeleportButtonOnGrab : MonoBehaviour
{
    [Header("Teleport")]
    [Tooltip("Où téléporter le joueur")]
    public Transform teleportDestination;

    [Tooltip("Le transform du joueur (CameraRig)")]
    public Transform playerRoot;

    [Tooltip("Si vrai, on aligne aussi la rotation du joueur sur la destination (optionnel)")]
    public bool matchRotation = true;

    [Header("FX (optionnel) - prefab d'effet (particules / cercle / etc.)")]
    public GameObject fxPrefab;

    [Header("Durée pour les FX")]
    public float fxDuration = 0.35f;

    private bool locked;
    private bool isTeleporting;

    public void OnGrab()
    {
        if (locked) return;
        locked = true;

        if (isTeleporting) return;

        if (playerRoot == null || teleportDestination == null)
        {
            Debug.LogWarning($"{name}: playerRoot ou teleportDestination n'est pas assigné.");
            return;
        }

        StartCoroutine(TeleportRoutine());
    }

    public void OnRelease()
    {
        locked = false;
    }

    private IEnumerator TeleportRoutine()
    {
        isTeleporting = true;

        GameObject fx1 = SpawnFx();
        yield return new WaitForSeconds(fxDuration);

        // Téléportation
        var targetPos = teleportDestination.position;
        var targetRot = teleportDestination.rotation;

        playerRoot.position = targetPos;
        if (matchRotation)
            playerRoot.rotation = targetRot;

        GameObject fx2 = SpawnFx();
        yield return new WaitForSeconds(fxDuration);

        // Nettoyage
        if (fx1) Destroy(fx1);
        if (fx2) Destroy(fx2);

        isTeleporting = false;
    }

    private GameObject SpawnFx()
    {
        if (!fxPrefab || playerRoot == null) return null;

        // FX centré sur le joueur, parenté au joueur pour suivre (animation “autour de lui”)
        return Instantiate(fxPrefab, playerRoot.position, Quaternion.identity, playerRoot);
    }
}