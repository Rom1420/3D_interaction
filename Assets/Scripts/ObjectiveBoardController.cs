using System;
using TMPro;
using UnityEngine;

public class ObjectiveBoardController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text task1Text;
    [SerializeField] private TMP_Text task2Text;

    [Header("Colors")]
    [SerializeField] private Color completedColor = new Color(0.2f, 0.9f, 0.2f, 1f);

    private const string Task1Label = "Trouver la cle";
    private const string Task2Label = "Deverrouiller la piece";
    private const string UncheckedSymbol = "X";
    private const string CheckedSymbol = "O";

    private bool _hasKey;
    private bool _unlocked;
    private Color _task1DefaultColor = Color.white;
    private Color _task2DefaultColor = Color.white;


    private void Awake()
    {
        AutoAssignReferences();
        CacheDefaultColors();
        UpdateUI();
    }

    private void OnValidate()
    {
        if (!Application.isPlaying)
        {
            AutoAssignReferences();
            UpdateUI();
        }
    }

    public void SetHasKey(bool value)
    {
        _hasKey = value;
        UpdateUI();
    }

    public void SetUnlocked(bool value)
    {
        _unlocked = value;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (task1Text != null)
        {
            task1Text.text = FormatObjective(_hasKey, Task1Label);
            task1Text.color = _hasKey ? completedColor : _task1DefaultColor;
        }

        if (task2Text != null)
        {
            task2Text.text = FormatObjective(_unlocked, Task2Label);
            task2Text.color = _unlocked ? completedColor : _task2DefaultColor;
        }
    }

    private static string FormatObjective(bool isDone, string label)
    {
        return string.Concat(isDone ? CheckedSymbol : UncheckedSymbol, " ", label);
    }

    private void AutoAssignReferences()
    {
        if (task1Text != null && task2Text != null)
        {
            return;
        }

        TMP_Text[] texts = GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text tmp in texts)
        {
            if (task1Text == null && IsNamed(tmp, "Tache 1"))
            {
                task1Text = tmp;
                continue;
            }

            if (task2Text == null && IsNamed(tmp, "Tache 2"))
            {
                task2Text = tmp;
            }
        }
    }

    private void CacheDefaultColors()
    {
        if (task1Text != null) _task1DefaultColor = task1Text.color;
        if (task2Text != null) _task2DefaultColor = task2Text.color;
    }

    private static bool IsNamed(Component component, string expectedName)
    {
        return string.Equals(component.gameObject.name, expectedName, StringComparison.OrdinalIgnoreCase);
    }
}
