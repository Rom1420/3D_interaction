using System;
using System.Collections.Generic;
using UnityEngine;

public class CanetteManager : MonoBehaviour
{
    [Header("Canettes")]
    [Tooltip("Parent contenant les canettes (ex: TourDeCanettes). Si vide, auto-find par enfant du manager.")]
    [SerializeField] private Transform canettesRoot;

    [Tooltip("Si true, on auto-récupère toutes les canettes (Rigidbodies/Colliders) sous canettesRoot au Awake.")]
    [SerializeField] private bool autoCollectOnAwake = true;

    [Header("Règle de chute")]
    [SerializeField] private float yThreshold = 0f;
    [SerializeField] private bool useLocalYRelativeToRoot = true;

    [Header("Score")]
    [SerializeField] private bool clampToCanCount = true; // si tu veux max = nb canettes
    [SerializeField] private bool enableDebugLogs = false;

    // Score courant (NE DOIT PAS être reset par ton reset de position)
    public int Score { get; private set; }

    public int TotalCanettes => _canettes.Count;

    public bool AllFallen => Score >= _canettes.Count && _canettes.Count > 0;

    public event Action<int, int> OnScoreChanged; // (score, total)

    private readonly List<Transform> _canettes = new();
    private readonly HashSet<int> _countedInstanceIds = new(); // quelles canettes ont déjà compté
    private bool _loggedNoCanettes;
    private float _lastDebugTick;

    void Awake()
    {
        if (canettesRoot == null)
        {
            // si ton GO "CanetteManager" a un enfant "TourDeCanettes", ça marche direct
            var child = transform.Find("TourDeCanettes");
            if (child != null) canettesRoot = child;
        }

        if (autoCollectOnAwake)
            CollectCanettes();
    }

    void Update()
    {
        if (_canettes.Count == 0)
        {
            if (enableDebugLogs && !_loggedNoCanettes)
            {
                _loggedNoCanettes = true;
                Debug.LogWarning("[CanetteManager] Aucune canette collectée. Assigne canettesRoot ou appelle CollectCanettes().", this);
            }
            return;
        }

        // Check simple chaque frame (10 canettes => ultra léger)
        for (int i = 0; i < _canettes.Count; i++)
        {
            var t = _canettes[i];
            if (!t) continue;

            int id = t.GetInstanceID();
            if (_countedInstanceIds.Contains(id)) continue;

            float y = GetCanetteY(t);
            if (y < yThreshold)
            {
                _countedInstanceIds.Add(id);
                AddPoint(1);

                if (enableDebugLogs)
                    Debug.Log($"[CanetteManager] {t.name} est tombée (yLocal={y:F2}, yWorld={t.position.y:F2}) => Score={Score}/{_canettes.Count}", t);
            }
        }

        if (enableDebugLogs && Time.time - _lastDebugTick > 1f)
        {
            _lastDebugTick = Time.time;
            float minY = float.PositiveInfinity;
            float minWorldY = float.PositiveInfinity;
            int alive = 0;
            for (int i = 0; i < _canettes.Count; i++)
            {
                var t = _canettes[i];
                if (!t) continue;
                alive++;
                float y = GetCanetteY(t);
                if (y < minY) minY = y;
                if (t.position.y < minWorldY) minWorldY = t.position.y;
            }

            Debug.Log($"[CanetteManager] Debug => canettes={alive}/{_canettes.Count} minY={minY:F2} minWorldY={minWorldY:F2} threshold={yThreshold:F2} score={Score}", this);
        }
    }

    [ContextMenu("Collect Canettes")]
    public void CollectCanettes()
    {
        _canettes.Clear();
        _countedInstanceIds.Clear(); // important: nouveau set de canettes => recount propre
        _loggedNoCanettes = false;

        if (canettesRoot == null)
        {
            Debug.LogWarning("[CanetteManager] canettesRoot est null. Assigne TourDeCanettes.", this);
            return;
        }

        // Prend tous les rigidbodies sous le root (même en profondeur)
        var bodies = canettesRoot.GetComponentsInChildren<Rigidbody>(true);
        if (bodies != null && bodies.Length > 0)
        {
            var seen = new HashSet<Transform>();
            for (int i = 0; i < bodies.Length; i++)
            {
                var tr = bodies[i] != null ? bodies[i].transform : null;
                if (tr != null && seen.Add(tr))
                    _canettes.Add(tr);
            }
        }
        else
        {
            // Fallback: tous les colliders si pas de rigidbodies
            var cols = canettesRoot.GetComponentsInChildren<Collider>(true);
            if (cols != null && cols.Length > 0)
            {
                var seen = new HashSet<Transform>();
                for (int i = 0; i < cols.Length; i++)
                {
                    var tr = cols[i] != null ? cols[i].transform : null;
                    if (tr != null && seen.Add(tr))
                        _canettes.Add(tr);
                }
            }
        }

        if (enableDebugLogs)
            Debug.Log($"[CanetteManager] CollectCanettes => {_canettes.Count} canettes trouvées sous {canettesRoot.name}", this);

        // Notifie UI
        OnScoreChanged?.Invoke(Score, _canettes.Count);
    }

    private void AddPoint(int amount)
    {
        Score += amount;

        if (clampToCanCount && _canettes.Count > 0)
            Score = Mathf.Clamp(Score, 0, _canettes.Count);

        OnScoreChanged?.Invoke(Score, _canettes.Count);
    }

    /// <summary>
    /// Appelle ceci depuis ton script de reset de position juste après avoir replacé les canettes.
    /// IMPORTANT: ça ne reset PAS Score.
    /// Ça permet juste de "recompter" pour la manche suivante.
    /// </summary>
    public void OnTowerResetPositions()
    {
        _countedInstanceIds.Clear();

        // Optionnel : si tu rebuild la tour (destroy/recreate), rappelle CollectCanettes()
        // CollectCanettes();

        if (enableDebugLogs)
            Debug.Log("[CanetteManager] OnTowerResetPositions => compteur de canettes retombées remis à zéro (score conservé).", this);
    }

    /// <summary>
    /// Reset uniquement le score (manuel).
    /// </summary>
    [ContextMenu("Reset Score")]
    public void ResetScore()
    {
        Score = 0;
        OnScoreChanged?.Invoke(Score, _canettes.Count);

        if (enableDebugLogs)
            Debug.Log("[CanetteManager] ResetScore => Score = 0", this);
    }

    /// <summary>
    /// Reset score + statut tombées (si tu veux un hard reset).
    /// </summary>
    [ContextMenu("Hard Reset (Score + Fallen)")]
    public void HardReset()
    {
        Score = 0;
        _countedInstanceIds.Clear();
        OnScoreChanged?.Invoke(Score, _canettes.Count);

        if (enableDebugLogs)
            Debug.Log("[CanetteManager] HardReset => Score=0 + cleared fallen flags", this);
    }

    private float GetCanetteY(Transform t)
    {
        if (!useLocalYRelativeToRoot || canettesRoot == null)
        {
            return t.position.y;
        }

        return canettesRoot.InverseTransformPoint(t.position).y;
    }
}
