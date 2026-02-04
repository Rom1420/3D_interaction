using System.Collections;
using Oculus.Interaction;
using UnityEngine;

public class EscapeTrigger : MonoBehaviour
{
    [Header("Références")]
    public GameObject wallToDisable;
    public GameObject PortalToSpawn;
    public GameObject successCanvas;

    [Header("Clé")]
    public GameObject looseKey;
    public GameObject insertedKeyVisual;
    public Transform insertPoint;

    [Header("Snap Settings")]
    public float snapDuration = 0.35f;

    [Header("Objective Board")]
    [SerializeField] private ObjectiveBoardController objectiveBoard;
    [SerializeField] private bool markTask1OnGrab = true;
    [SerializeField] private bool markTask1OnInsertIfNotGrabbed = true;
    [SerializeField] private bool markTask2OnUnlock = true;

    public string keyTag = "KeyCube";
    private bool solved = false;
    private bool task1Set = false;
    private Grabbable keyGrabbable;

    private void Awake()
    {
        AutoFindObjectiveBoard();
        RegisterKeyGrabEvents();
    }

    private void OnDestroy()
    {
        if (keyGrabbable != null)
        {
            keyGrabbable.WhenPointerEventRaised -= HandleKeyPointerEvent;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (solved) return;
        if (!other.CompareTag(keyTag)) return;

        if (markTask1OnInsertIfNotGrabbed && !task1Set)
        {
            MarkTask1Complete();
        }

        solved = true;
        StartCoroutine(SnapKey());
    }

    IEnumerator SnapKey()
    {
        Rigidbody rb = looseKey.GetComponent<Rigidbody>();
        rb.isKinematic = true;

        Transform keyTransform = looseKey.transform;

        Vector3 startPos = keyTransform.position;
        Quaternion startRot = keyTransform.rotation;

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / snapDuration;

            keyTransform.position = Vector3.Lerp(startPos, insertPoint.position, t);
            keyTransform.rotation = Quaternion.Slerp(startRot, insertPoint.rotation, t);

            yield return null;
        }

        looseKey.SetActive(false);
        insertedKeyVisual.SetActive(true);

        if (PortalToSpawn) PortalToSpawn.SetActive(true);
        if (wallToDisable) wallToDisable.SetActive(false);
        if (successCanvas) successCanvas.SetActive(true);
        if (markTask2OnUnlock && objectiveBoard != null)
        {
            objectiveBoard.SetUnlocked(true);
        }
    }

    private void AutoFindObjectiveBoard()
    {
        if (objectiveBoard != null) return;
        objectiveBoard = FindObjectOfType<ObjectiveBoardController>(true);
    }

    private void RegisterKeyGrabEvents()
    {
        if (!markTask1OnGrab || looseKey == null) return;

        keyGrabbable = looseKey.GetComponent<Grabbable>();
        if (keyGrabbable != null)
        {
            keyGrabbable.WhenPointerEventRaised += HandleKeyPointerEvent;
        }
    }

    private void HandleKeyPointerEvent(PointerEvent evt)
    {
        if (evt.Type == PointerEventType.Select)
        {
            MarkTask1Complete();
        }
    }

    public void NotifyKeyGrabbed()
    {
        MarkTask1Complete();
    }

    private void MarkTask1Complete()
    {
        if (task1Set) return;
        task1Set = true;

        if (objectiveBoard != null)
        {
            objectiveBoard.SetHasKey(true);
        }
    }
}
