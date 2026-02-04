using UnityEngine;
using System.Collections;

public class HitMaterialSwapV2 : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private int materialIndex = 0;

    [Header("Materials")]
    [SerializeField] private Material hitMaterial;
    [Tooltip("Si vide, on restaure le material d'origine du slot.")]
    [SerializeField] private Material normalMaterial;

    [Header("Hit detection")]
    [SerializeField] private string ammoTag = "Ammo";
    [SerializeField] private Collider hitZoneCollider;
    [SerializeField] private TargetHitCounter hitCounter;

    [Header("Timing")]
    [SerializeField] private float revertDelay = 2f;

    [Header("Blink / Emission")]
    [SerializeField] private bool blinkEmission = true;
    [SerializeField] private float blinkHz = 8f;
    [SerializeField] private Color emissionColor = Color.white;
    [SerializeField] private float emissionIntensity = 2.5f;

    [Header("3D Sound")]
    [SerializeField] private AudioSource audioSource;   // AudioSource 3D sur la cible
    [SerializeField] private AudioClip hitClip;
    [SerializeField, Range(0f, 1f)] private float hitVolume = 1f;
    [SerializeField] private float soundCooldown = 0.05f;

    private float nextSoundTime;

    private Coroutine revertRoutine;
    private Coroutine blinkRoutine;

    private Material originalSlotMaterial;
    private MaterialPropertyBlock mpb;

    private static readonly int EmissionColorID = Shader.PropertyToID("_EmissionColor");

    void Reset()
    {
        targetRenderer = GetComponentInChildren<Renderer>();
        hitZoneCollider = GetComponent<Collider>();
        audioSource = GetComponentInChildren<AudioSource>();
        hitCounter = GetComponent<TargetHitCounter>();
    }

    void Awake()
    {
        if (targetRenderer == null) targetRenderer = GetComponentInChildren<Renderer>();
        if (audioSource == null) audioSource = GetComponentInChildren<AudioSource>();
        if (hitCounter == null) hitCounter = GetComponent<TargetHitCounter>();

        mpb = new MaterialPropertyBlock();
        CacheOriginalSlotMaterial();
    }

    void CacheOriginalSlotMaterial()
    {
        if (targetRenderer == null) return;

        var mats = targetRenderer.sharedMaterials;
        if (materialIndex < 0 || materialIndex >= mats.Length) return;

        originalSlotMaterial = mats[materialIndex];
        if (normalMaterial == null) normalMaterial = originalSlotMaterial;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.CompareTag(ammoTag)) return;

        if (hitZoneCollider != null)
        {
            if (collision.contactCount == 0) return;
            if (collision.contacts[0].thisCollider != hitZoneCollider) return;
        }

        if (hitCounter != null) hitCounter.NotifyHit();
        ApplyHitMaterial();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(ammoTag)) return;
        if (hitZoneCollider != null && !hitZoneCollider.isTrigger) return;

        if (hitCounter != null) hitCounter.NotifyHit();
        ApplyHitMaterial();
    }

    void ApplyHitMaterial()
    {
        if (targetRenderer == null || hitMaterial == null) return;

        var mats = targetRenderer.sharedMaterials;
        if (materialIndex < 0 || materialIndex >= mats.Length) return;

        // Swap material
        mats[materialIndex] = hitMaterial;
        targetRenderer.sharedMaterials = mats;

        // Play sound 3D
        PlayHitSound();

        // Stop anciennes coroutines
        if (revertRoutine != null) StopCoroutine(revertRoutine);
        if (blinkRoutine != null) StopCoroutine(blinkRoutine);

        // Blink emission
        if (blinkEmission)
            blinkRoutine = StartCoroutine(BlinkEmissionRoutine(revertDelay));

        // Restore après délai
        revertRoutine = StartCoroutine(RevertAfterDelay());
    }

    void PlayHitSound()
    {
        if (audioSource == null)
        {
            Debug.LogWarning("[HitMaterialSwapV2] audioSource NULL", this);
            return;
        }
        if (hitClip == null)
        {
            Debug.LogWarning("[HitMaterialSwapV2] hitClip NULL", this);
            return;
        }
        if (Time.time < nextSoundTime) return;

        nextSoundTime = Time.time + soundCooldown;

        Debug.Log($"[HitMaterialSwapV2] PlayOneShot -> {hitClip.name} sur {audioSource.gameObject.name}", this);
        audioSource.PlayOneShot(hitClip, hitVolume);
    }


    IEnumerator BlinkEmissionRoutine(float duration)
    {
        float t = 0f;
        float halfPeriod = 0.5f / Mathf.Max(0.01f, blinkHz);
        bool on = false;

        while (t < duration)
        {
            on = !on;

            targetRenderer.GetPropertyBlock(mpb, materialIndex);

            if (on)
                mpb.SetColor(EmissionColorID, emissionColor * emissionIntensity);
            else
                mpb.SetColor(EmissionColorID, Color.black);

            targetRenderer.SetPropertyBlock(mpb, materialIndex);

            yield return new WaitForSeconds(halfPeriod);
            t += halfPeriod;
        }

        targetRenderer.SetPropertyBlock(null, materialIndex);
        blinkRoutine = null;
    }

    IEnumerator RevertAfterDelay()
    {
        yield return new WaitForSeconds(revertDelay);

        if (targetRenderer != null)
        {
            if (blinkRoutine != null) StopCoroutine(blinkRoutine);
            targetRenderer.SetPropertyBlock(null, materialIndex);

            var mats = targetRenderer.sharedMaterials;
            if (materialIndex >= 0 && materialIndex < mats.Length)
            {
                mats[materialIndex] = normalMaterial != null ? normalMaterial : originalSlotMaterial;
                targetRenderer.sharedMaterials = mats;
            }
        }

        revertRoutine = null;
    }
}
