using System.Collections.Generic;
using UnityEngine;

public class ResetTower : MonoBehaviour
{
    [Header("Tower Parent")]
    public Transform towerParent;

    Vector3 parentStartPos;
    Quaternion parentStartRot;

    struct ChildPose
    {
        public Transform t;
        public Vector3 localPos;
        public Quaternion localRot;
    }

    List<ChildPose> childPoses = new List<ChildPose>();
    Rigidbody[] childRigidbodies;

    void Awake()
    {
        if (towerParent == null) towerParent = transform;

        parentStartPos = towerParent.position;
        parentStartRot = towerParent.rotation;

        // Sauvegarde la pose locale de tous les enfants
        childPoses.Clear();
        foreach (Transform t in towerParent.GetComponentsInChildren<Transform>(true))
        {
            if (t == towerParent) continue;
            childPoses.Add(new ChildPose
            {
                t = t,
                localPos = t.localPosition,
                localRot = t.localRotation
            });
        }

        childRigidbodies = towerParent.GetComponentsInChildren<Rigidbody>(true);
    }

    public void DoReset()
    {
        // 1) Stop physics
        foreach (var rb in childRigidbodies)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;   // bloque la physique le temps du repositionnement
        }

        // 2) Reset parent
        towerParent.position = parentStartPos;
        towerParent.rotation = parentStartRot;

        // 3) Reset enfants
        foreach (var p in childPoses)
        {
            if (p.t == null) continue;
            p.t.localPosition = p.localPos;
            p.t.localRotation = p.localRot;
        }

        // 4) Relance la physique
        foreach (var rb in childRigidbodies)
        {
            rb.isKinematic = false;
            rb.Sleep();
        }
    }
}