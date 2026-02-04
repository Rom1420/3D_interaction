using UnityEngine;

public class TeleportManager : MonoBehaviour
{
    [Header("Player Rig")]
    [SerializeField] private Transform playerRig;

    [Header("Teleport Targets")]
    [SerializeField] private Transform tpLancePierre;
    [SerializeField] private Transform tpAK;
    [SerializeField] private Transform tpStandDeDance;

    [Header("Hotkeys")]
    [SerializeField] private bool enableHotkeys = true;
    [SerializeField] private KeyCode keyLancePierre = KeyCode.F3;
    [SerializeField] private KeyCode keyAK = KeyCode.F4;
    [SerializeField] private KeyCode keyStandDeDance = KeyCode.F5;

    [Header("Debug")]
    [SerializeField] private bool enableDebugLogs = false;

    private const string PlayerRigName = "[BuildingBlock] Camera Rig";
    private const string TpLancePierreName = "TP_LancePierre";
    private const string TpAKName = "TP_AK";
    private const string TpStandName = "TP_StandDeDance";

    void Awake()
    {
        ResolveReferences();
    }

    void Update()
    {
        if (!enableHotkeys) return;

        if (Input.GetKeyDown(keyLancePierre))
        {
            TeleportTo(tpLancePierre, TpLancePierreName, "F3");
        }
        else if (Input.GetKeyDown(keyAK))
        {
            TeleportTo(tpAK, TpAKName, "F4");
        }
        else if (Input.GetKeyDown(keyStandDeDance))
        {
            TeleportTo(tpStandDeDance, TpStandName, "F5");
        }
    }

    public bool TeleportToStandDeDance()
    {
        return TeleportTo(tpStandDeDance, TpStandName, keyStandDeDance.ToString());
    }

    private void ResolveReferences()
    {
        if (playerRig == null)
        {
            GameObject rigObject = GameObject.Find(PlayerRigName);
            if (rigObject != null)
            {
                playerRig = rigObject.transform;
            }
        }

        if (tpLancePierre == null)
        {
            GameObject target = GameObject.Find(TpLancePierreName);
            if (target != null) tpLancePierre = target.transform;
        }

        if (tpAK == null)
        {
            GameObject target = GameObject.Find(TpAKName);
            if (target != null) tpAK = target.transform;
        }

        if (tpStandDeDance == null)
        {
            GameObject target = GameObject.Find(TpStandName);
            if (target != null) tpStandDeDance = target.transform;
        }
    }

    private bool TeleportTo(Transform target, string targetName, string sourceKey)
    {
        if (playerRig == null)
        {
            ResolveReferences();
        }

        if (playerRig == null)
        {
            Debug.LogWarning("[TeleportManager] playerRig not found.", this);
            return false;
        }

        if (target == null)
        {
            ResolveReferences();
        }

        if (target == null)
        {
            Debug.LogWarning($"[TeleportManager] Target '{targetName}' not found.", this);
            return false;
        }

        Vector3 targetPosition = target.position;
        Quaternion targetRotation = target.rotation;

        CharacterController controller = playerRig.GetComponent<CharacterController>();
        bool controllerWasEnabled = false;
        if (controller != null)
        {
            controllerWasEnabled = controller.enabled;
            controller.enabled = false;
        }

        Rigidbody rigBody = playerRig.GetComponent<Rigidbody>();
        if (rigBody != null)
        {
            rigBody.linearVelocity = Vector3.zero;
            rigBody.angularVelocity = Vector3.zero;

            if (!rigBody.isKinematic)
            {
                rigBody.MovePosition(targetPosition);
                rigBody.MoveRotation(targetRotation);
            }
            else
            {
                playerRig.SetPositionAndRotation(targetPosition, targetRotation);
            }

            rigBody.linearVelocity = Vector3.zero;
            rigBody.angularVelocity = Vector3.zero;
        }
        else
        {
            playerRig.SetPositionAndRotation(targetPosition, targetRotation);
        }

        if (controller != null && controllerWasEnabled)
        {
            controller.enabled = true;
        }

        if (enableDebugLogs)
        {
            Debug.Log($"[TeleportManager] {sourceKey} => Teleport to {targetName}", this);
        }

        return true;
    }
}
