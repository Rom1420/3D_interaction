using UnityEngine;
public class EndingController : MonoBehaviour
{
    public bool endingActive = false;

    public GameObject endingContent;
    public Transform playerRigRoot;
    public Transform teleportPoint;

    // ===== MUSIC =====
    [Header("Music")]
    public AudioSource[] speakerSources;   // AudioSource des enceintes
    private bool _musicStarted = false;
    // =================

    private bool _lastEndingActive = false;
    private bool _hasTeleported = false;

    void Start()
    {
        _lastEndingActive = endingActive;
        if (endingContent != null) endingContent.SetActive(endingActive);
        Debug.Log("[EndingController] Start OK");
    }

    void Update()
    {
        if (endingActive && !_lastEndingActive)
        {
            Debug.Log("[EndingController] endingActive TRUE -> Activate");
            ActivateEnding();
        }

        _lastEndingActive = endingActive;
    }

    public void StartEnding()
    {
        if (!endingActive)
        {
            Debug.Log("[EndingController] StartEnding called");
            endingActive = true;
        }

        ActivateEnding();
        _lastEndingActive = true;
    }

    private void ActivateEnding()
    {
        if (endingContent != null) endingContent.SetActive(true);

        if (!_hasTeleported)
        {
            TeleportPlayer();
            _hasTeleported = true;
        }

        // ===== MUSIC =====
        StartMusic();
        // =================
    }

    private void StartMusic()
    {
        if (_musicStarted) return;
        _musicStarted = true;

        if (speakerSources == null || speakerSources.Length == 0)
        {
            Debug.LogWarning("[EndingController] Aucun speakerSources assigné !");
            return;
        }

        foreach (var s in speakerSources)
        {
            if (s == null) continue;
            if (!s.isPlaying)
                s.Play();
        }

        Debug.Log("[EndingController] Music started");
    }

    private void TeleportPlayer()
    {
        if (playerRigRoot == null || teleportPoint == null)
        {
            Debug.LogWarning("[EndingController] playerRigRoot ou teleportPoint manquant !");
            return;
        }

        var cc = playerRigRoot.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        playerRigRoot.position = teleportPoint.position;

        var rot = teleportPoint.rotation.eulerAngles;
        playerRigRoot.rotation = Quaternion.Euler(0f, rot.y, 0f);

        if (cc != null) cc.enabled = true;

        Debug.Log("[EndingController] Teleport done");
    }
}
