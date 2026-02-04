using UnityEngine;

public class KeyHeightClamp : MonoBehaviour
{
    [Header("Clamp Settings")]
    [SerializeField] private float minY = 0f;
    [SerializeField] private float resetY = 0.2f;
    [SerializeField] private bool zeroVerticalVelocity = true;

    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void LateUpdate()
    {
        Vector3 pos = transform.position;
        if (pos.y >= minY) return;

        pos.y = resetY;
        transform.position = pos;

        if (zeroVerticalVelocity && _rb != null)
        {
            Vector3 v = _rb.linearVelocity;
            if (v.y < 0f)
            {
                v.y = 0f;
                _rb.linearVelocity = v;
            }
        }
    }
}
