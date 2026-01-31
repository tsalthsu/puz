using UnityEngine;
using UnityEngine.UI; // Required for Text
using System.Linq;    // Required for array comparison

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Rules")]
    // Target count of filled slots for Rows (index 0 is bottom, 4 is top)
    public int[] targetRowSums = new int[5];
    // Target count of filled slots for Columns (index 0 is left, 4 is right)
    public int[] targetColSums = new int[5];

    [Header("UI References")]
    [Tooltip("Assign 5 Text objects for Row sums")]
    public Text[] rowTexts;
    [Tooltip("Assign 5 Text objects for Column sums")]
    public Text[] colTexts;

    [Header("Visual Settings")]
    public Color normalColor = Color.white;
    public Color correctColor = Color.green;

    // Current state storage
    private int[] _currentRowSums = new int[5];
    private int[] _currentColSums = new int[5];

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Initialize UI with 0 values
        UpdateUI();
    }

    /// <summary>
    /// Called by GridManager whenever the grid state changes.
    /// </summary>
    public void UpdateGameState(int[] rowSums, int[] colSums)
    {
        _currentRowSums = rowSums;
        _currentColSums = colSums;

        UpdateUI();
        CheckWinCondition();
    }

    private void UpdateUI()
    {
        // Update Row UI
        for (int i = 0; i < 5; i++)
        {
            if (i < rowTexts.Length && rowTexts[i] != null)
            {
                rowTexts[i].text = $"{_currentRowSums[i]} / {targetRowSums[i]}";
                rowTexts[i].color = (_currentRowSums[i] == targetRowSums[i]) ? correctColor : normalColor;
            }
        }

        // Update Column UI
        for (int i = 0; i < 5; i++)
        {
            if (i < colTexts.Length && colTexts[i] != null)
            {
                colTexts[i].text = $"{_currentColSums[i]} / {targetColSums[i]}";
                colTexts[i].color = (_currentColSums[i] == targetColSums[i]) ? correctColor : normalColor;
            }
        }
    }

    private void CheckWinCondition()
    {
        bool rowsMatch = _currentRowSums.SequenceEqual(targetRowSums);
        bool colsMatch = _currentColSums.SequenceEqual(targetColSums);

        if (rowsMatch && colsMatch)
        {
            OnGameClear();
        }
    }

    private void OnGameClear()
    {
        Debug.Log("SYSTEM: Circuit Connected! Game Clear.");
        // Add your Win UI or Scene transition logic here
    }
}