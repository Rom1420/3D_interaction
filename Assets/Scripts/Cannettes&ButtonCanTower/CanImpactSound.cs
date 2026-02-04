using UnityEngine;

public class CanImpactSound : MonoBehaviour
{
    public AudioSource audioSource;
    public float minImpactSpeed = 0.5f;
    public float maxImpactSpeed = 5f;

    void OnCollisionEnter(Collision collision)
    {
        // Estime la “force” du choc
        float impactSpeed = collision.relativeVelocity.magnitude;
        if (impactSpeed < minImpactSpeed) return;

        float t = Mathf.InverseLerp(minImpactSpeed, maxImpactSpeed, impactSpeed);

        audioSource.volume = Mathf.Lerp(0.2f, 1f, t);
        audioSource.pitch  = Mathf.Lerp(0.9f, 1.3f, t);

        audioSource.Play();
    }
}
